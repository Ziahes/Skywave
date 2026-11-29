using System.Collections.Concurrent;
using System.Text.Json;

namespace Skywave.Services;

/// <summary>Direct links to one song on the music platforms. Null where the song wasn't found.</summary>
public sealed record SongLinks(string? Spotify, string? YouTube, string? YouTubeMusic, string? AppleMusic);

/// <summary>
/// Finds a song on Spotify, YouTube, YouTube Music and Apple Music with the free song.link (Odesli) API,
/// starting from the Apple Music id that Shazam gives. No account needed.
/// </summary>
public static class SongLinkClient
{
    private static readonly HttpClient Http = CreateClient();
    private static readonly ConcurrentDictionary<string, Task<SongLinks?>> Cache = new();

    /// <summary>Links for a song. Asking again for the same song reuses the first answer.</summary>
    public static Task<SongLinks?> GetAsync(string appleId)
    {
        if (Cache.Count > 200)
            Cache.Clear();

        return Cache.GetOrAdd(appleId, LoadAsync);
    }

    private static async Task<SongLinks?> LoadAsync(string appleId)
    {
        try
        {
            var url = "https://api.song.link/v1-alpha.1/links?platform=appleMusic&type=song&id="
                      + Uri.EscapeDataString(appleId);
            using var response = await Http.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return Forget(appleId);

            await using var stream = await response.Content.ReadAsStreamAsync();
            using var json = await JsonDocument.ParseAsync(stream);
            if (!json.RootElement.TryGetProperty("linksByPlatform", out var platforms))
                return Forget(appleId);

            return new SongLinks(
                Link(platforms, "spotify"),
                Link(platforms, "youtube"),
                Link(platforms, "youtubeMusic"),
                Link(platforms, "appleMusic"));
        }
        catch
        {
            return Forget(appleId);
        }
    }

    /// <summary>A failed lookup is not kept, so the next click tries again.</summary>
    private static SongLinks? Forget(string appleId)
    {
        _ = Task.Run(() => Cache.TryRemove(appleId, out _));
        return null;
    }

    private static string? Link(JsonElement platforms, string name) =>
        platforms.TryGetProperty(name, out var platform)
        && platform.TryGetProperty("url", out var url)
        && Uri.TryCreate(url.GetString(), UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttps
            ? uri.AbsoluteUri
            : null;

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        var version = typeof(SongLinkClient).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"Skywave/{version}");
        return client;
    }
}
