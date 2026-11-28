using System.Collections.Concurrent;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Skywave.Models;

namespace Skywave.Services;

/// <summary>
/// Downloads station logos in the background, a few at a time, and keeps them in memory.
/// </summary>
public static class LogoLoader
{
    private const int MaxLogoBytes = 2 * 1024 * 1024;
    private const int LogoWidth = 96;

    private static readonly HttpClient Http = CreateClient();
    private static readonly SemaphoreSlim Gate = new(6);
    private static readonly ConcurrentDictionary<string, Task<Bitmap?>> Cache = new();

    public static void LoadFor(IEnumerable<Station> stations)
    {
        foreach (var station in stations)
        {
            if (station.Logo is null && Uri.TryCreate(station.Favicon?.Trim(), UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                _ = LoadAsync(station, uri.AbsoluteUri);
            }
        }
    }

    private static async Task LoadAsync(Station station, string url)
    {
        var logo = await Cache.GetOrAdd(url, DownloadAsync);
        if (logo is not null)
            Dispatcher.UIThread.Post(() => station.Logo = logo);
    }

    private static async Task<Bitmap?> DownloadAsync(string url)
    {
        await Gate.WaitAsync();
        try
        {
            using var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            if (!response.IsSuccessStatusCode || response.Content.Headers.ContentLength > MaxLogoBytes)
                return null;

            var bytes = await response.Content.ReadAsByteArrayAsync();
            if (bytes.Length == 0 || bytes.Length > MaxLogoBytes)
                return null;

            using var stream = new MemoryStream(bytes);
            return Bitmap.DecodeToWidth(stream, LogoWidth);
        }
        catch
        {
            // Broken links and unsupported formats (such as SVG) just keep the initial.
            return null;
        }
        finally
        {
            Gate.Release();
        }
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        var version = typeof(LogoLoader).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"Skywave/{version}");
        return client;
    }
}
