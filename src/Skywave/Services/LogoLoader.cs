using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Skywave.Models;

namespace Skywave.Services;

/// <summary>
/// Finds the best logo for each station and keeps it in memory and on disk.
/// The Radio Browser favicon is often missing, broken or tiny, so when it is not good enough
/// the station's website is checked for a bigger icon, with Google's icon service as a last resort.
/// </summary>
public static partial class LogoLoader
{
    private const int MaxImageBytes = 3 * 1024 * 1024;
    private const int MaxPageBytes = 768 * 1024;
    private const int MaxDecodeWidth = 512;
    // An image at least this big is sharp enough everywhere, so the search stops there.
    private const int GoodSize = 128;
    private const int MaxPageCandidates = 4;

    private static readonly TimeSpan CacheLifetime = TimeSpan.FromDays(30);
    private static readonly TimeSpan MissLifetime = TimeSpan.FromDays(3);

    private static readonly HttpClient Http = CreateClient();
    private static readonly SemaphoreSlim Gate = new(8);
    private static readonly ConcurrentDictionary<string, Task<Bitmap?>> Cache = new();

    private static readonly string CacheFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Skywave", "Logos");

    private sealed record Candidate(string Url, int DeclaredSize, bool MustBeSquare = false);

    private sealed record Found(byte[] Bytes, int Width, int Height)
    {
        public int Size => Math.Min(Width, Height);
    }

    public static void LoadFor(IEnumerable<Station> stations)
    {
        foreach (var station in stations)
        {
            if (station.Logo is not null)
                continue;

            var favicon = WebUrl(station.Favicon);
            var homepage = WebUrl(station.Homepage);
            if (favicon is null && homepage is null)
                continue;

            _ = LoadAsync(station, favicon, homepage);
        }
    }

    private static async Task LoadAsync(Station station, Uri? favicon, Uri? homepage)
    {
        var key = $"{favicon?.AbsoluteUri}|{homepage?.GetLeftPart(UriPartial.Authority)}";
        var logo = await Cache.GetOrAdd(key, _ => ResolveAsync(key, favicon, homepage));
        if (logo is not null)
            Dispatcher.UIThread.Post(() => station.Logo = logo);
    }

    private static readonly ConcurrentDictionary<string, Task<Bitmap?>> Covers = new();

    /// <summary>The icon a website shows for itself (as browsers do), cached like station logos.</summary>
    public static Task<Bitmap?> LoadSiteIconAsync(string site)
    {
        if (WebUrl(site) is not { } homepage)
            return Task.FromResult<Bitmap?>(null);

        var key = "site|" + homepage.GetLeftPart(UriPartial.Authority);
        return Cache.GetOrAdd(key, _ => ResolveAsync(key, null, homepage));
    }

    /// <summary>Downloads an album cover. Recent covers stay in memory, so a repeated song shows at once.</summary>
    public static Task<Bitmap?> LoadCoverAsync(string url)
    {
        if (Covers.Count > 40)
            Covers.Clear();

        return Covers.GetOrAdd(url, async u =>
        {
            var found = await FetchImageAsync(new Candidate(u, 0));
            return found is null ? null : TryDecode(found.Bytes);
        });
    }

    private static async Task<Bitmap?> ResolveAsync(string key, Uri? favicon, Uri? homepage)
    {
        var file = Path.Combine(CacheFolder, Hash(key));
        try
        {
            if (FreshFile(file + ".img", CacheLifetime) && TryDecode(await File.ReadAllBytesAsync(file + ".img")) is { } cached)
                return cached;
            if (FreshFile(file + ".none", MissLifetime))
                return null;
        }
        catch
        {
            // A damaged cache file: look the logo up again.
        }

        await Gate.WaitAsync();
        try
        {
            var best = await FindBestAsync(favicon, homepage);
            if (best is null)
            {
                Save(file + ".none", []);
                return null;
            }

            Save(file + ".img", best.Bytes);
            return TryDecode(best.Bytes);
        }
        catch
        {
            return null;
        }
        finally
        {
            Gate.Release();
        }
    }

    private static async Task<Found?> FindBestAsync(Uri? favicon, Uri? homepage)
    {
        Found? best = null;

        void Consider(Found? found)
        {
            if (found is not null && (best is null || found.Size > best.Size))
                best = found;
        }

        // 1. The favicon listed in Radio Browser.
        if (favicon is not null && !IsSvg(favicon))
        {
            Consider(await FetchImageAsync(new Candidate(favicon.AbsoluteUri, 0)));
            if (best?.Size >= GoodSize)
                return best;
        }

        // 2. Bigger icons declared by the station's website.
        if (homepage is not null)
        {
            foreach (var candidate in (await PageCandidatesAsync(homepage)).Take(MaxPageCandidates))
            {
                if (best is not null && candidate.DeclaredSize > 0 && candidate.DeclaredSize <= best.Size)
                    continue;

                Consider(await FetchImageAsync(candidate));
                if (best?.Size >= GoodSize)
                    return best;
            }
        }

        // 3. Google's icon service for the website.
        var site = homepage ?? favicon;
        if (site is not null)
        {
            var google = "https://t3.gstatic.com/faviconV2?client=SOCIAL&type=FAVICON&fallback_opts=TYPE,SIZE,URL&size=256&url="
                         + Uri.EscapeDataString(site.GetLeftPart(UriPartial.Authority));
            Consider(await FetchImageAsync(new Candidate(google, 0)));
        }

        return best;
    }

    /// <summary>Icons the page declares, the most promising first.</summary>
    private static async Task<List<Candidate>> PageCandidatesAsync(Uri homepage)
    {
        var candidates = new List<Candidate>();
        try
        {
            using var response = await Http.GetAsync(homepage, HttpCompletionOption.ResponseHeadersRead);
            if (!response.IsSuccessStatusCode
                || response.Content.Headers.ContentType?.MediaType?.Contains("html", StringComparison.OrdinalIgnoreCase) != true)
                return candidates;

            var baseUri = response.RequestMessage?.RequestUri ?? homepage;
            var html = await ReadTextAsync(response, MaxPageBytes);

            void Add(string href, int size, bool mustBeSquare = false)
            {
                href = WebUtility.HtmlDecode(href.Trim());
                if (!Uri.TryCreate(baseUri, href, out var uri) || WebUrl(uri.AbsoluteUri) is null || IsSvg(uri))
                    return;
                if (candidates.All(c => c.Url != uri.AbsoluteUri))
                    candidates.Add(new Candidate(uri.AbsoluteUri, size, mustBeSquare));
            }

            foreach (Match tag in TagRegex().Matches(html))
            {
                var attributes = ParseAttributes(tag.Value);
                if (tag.Groups[1].Value.Equals("link", StringComparison.OrdinalIgnoreCase))
                {
                    var rel = attributes.GetValueOrDefault("rel")?.ToLowerInvariant() ?? "";
                    var href = attributes.GetValueOrDefault("href");
                    if (href is null || !(rel.Contains("icon") || rel.Contains("apple-touch")))
                        continue;

                    var size = LargestSize(attributes.GetValueOrDefault("sizes"));
                    if (size == 0)
                        size = rel.Contains("apple-touch") ? 180 : 32;
                    Add(href, size);
                }
                else
                {
                    var property = attributes.GetValueOrDefault("property") ?? attributes.GetValueOrDefault("name") ?? "";
                    if (property.Equals("og:image", StringComparison.OrdinalIgnoreCase)
                        && attributes.GetValueOrDefault("content") is { } content)
                        Add(content, 1, mustBeSquare: true);
                }
            }

            // Many sites have one at the root without declaring it.
            Add("/apple-touch-icon.png", 180);
        }
        catch
        {
            // Unreachable website: no candidates from it.
        }

        // Real icons by size first; the social image (often a banner) last.
        return candidates
            .OrderBy(c => c.MustBeSquare)
            .ThenByDescending(c => c.DeclaredSize)
            .ToList();
    }

    private static async Task<Found?> FetchImageAsync(Candidate candidate)
    {
        try
        {
            using var response = await Http.GetAsync(candidate.Url, HttpCompletionOption.ResponseHeadersRead);
            if (!response.IsSuccessStatusCode || response.Content.Headers.ContentLength > MaxImageBytes)
                return null;

            var type = response.Content.Headers.ContentType?.MediaType ?? "";
            if (type.Contains("svg", StringComparison.OrdinalIgnoreCase) || type.Contains("html", StringComparison.OrdinalIgnoreCase))
                return null;

            var bytes = await response.Content.ReadAsByteArrayAsync();
            if (bytes.Length == 0 || bytes.Length > MaxImageBytes)
                return null;

            int width, height;
            using (var stream = new MemoryStream(bytes))
            using (var bitmap = new Bitmap(stream))
                (width, height) = (bitmap.PixelSize.Width, bitmap.PixelSize.Height);

            if (width < 8 || height < 8)
                return null;

            if (candidate.MustBeSquare)
            {
                var ratio = (double)width / height;
                if (ratio is < 0.8 or > 1.25)
                    return null;
            }

            return new Found(bytes, width, height);
        }
        catch
        {
            // Broken links and formats Avalonia can't read.
            return null;
        }
    }

    private static Bitmap? TryDecode(byte[] bytes)
    {
        try
        {
            using var stream = new MemoryStream(bytes);
            var bitmap = new Bitmap(stream);
            if (bitmap.PixelSize.Width <= MaxDecodeWidth)
                return bitmap;

            bitmap.Dispose();
            stream.Position = 0;
            return Bitmap.DecodeToWidth(stream, MaxDecodeWidth, BitmapInterpolationMode.HighQuality);
        }
        catch
        {
            return null;
        }
    }

    private static async Task<string> ReadTextAsync(HttpResponseMessage response, int limit)
    {
        await using var stream = await response.Content.ReadAsStreamAsync();
        var buffer = new byte[limit];
        var total = 0;
        int read;
        while (total < limit && (read = await stream.ReadAsync(buffer.AsMemory(total, limit - total))) > 0)
            total += read;

        return Encoding.UTF8.GetString(buffer, 0, total);
    }

    private static Dictionary<string, string> ParseAttributes(string tag)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (Match m in AttributeRegex().Matches(tag))
        {
            var value = m.Groups[3].Success ? m.Groups[3].Value
                : m.Groups[4].Success ? m.Groups[4].Value
                : m.Groups[5].Value;
            result.TryAdd(m.Groups[1].Value, value);
        }

        return result;
    }

    /// <summary>The biggest side in a "sizes" attribute such as "32x32 192x192".</summary>
    private static int LargestSize(string? sizes)
    {
        if (string.IsNullOrWhiteSpace(sizes))
            return 0;
        if (sizes.Contains("any", StringComparison.OrdinalIgnoreCase))
            return 512;

        var largest = 0;
        foreach (var part in sizes.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var side = part.Split('x', 'X')[0];
            if (int.TryParse(side, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                largest = Math.Max(largest, value);
        }

        return largest;
    }

    private static Uri? WebUrl(string? text) =>
        Uri.TryCreate(text?.Trim(), UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri
            : null;

    private static bool IsSvg(Uri uri) => uri.AbsolutePath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase);

    private static bool FreshFile(string path, TimeSpan lifetime) =>
        File.Exists(path) && DateTime.UtcNow - File.GetLastWriteTimeUtc(path) < lifetime;

    private static void Save(string path, byte[] bytes)
    {
        try
        {
            Directory.CreateDirectory(CacheFolder);
            File.WriteAllBytes(path, bytes);
        }
        catch
        {
            // The cache is only a speed-up.
        }
    }

    private static string Hash(string text) =>
        Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(text)))[..20].ToLowerInvariant();

    private static HttpClient CreateClient()
    {
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.All,
        };
        var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(8) };
        // Some station websites refuse requests that don't look like a browser.
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0 Safari/537.36");
        return client;
    }

    [GeneratedRegex(@"<(link|meta)\b[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex TagRegex();

    [GeneratedRegex(@"([\w:-]+)\s*=\s*(""([^""]*)""|'([^']*)'|([^\s""'>]+))")]
    private static partial Regex AttributeRegex();
}
