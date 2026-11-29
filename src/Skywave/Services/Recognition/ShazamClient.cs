// Recognition request modelled on ShazamIO (https://github.com/shazamio/ShazamIO),
// MIT License, Copyright (c) 2021 dotX12. See THIRD-PARTY-NOTICES.md in the repository root.
// This talks to Shazam's unofficial endpoint, which can change or stop answering at any time.

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Skywave.Services.Recognition;

/// <summary>A song identified from the audio.</summary>
/// <param name="Offset">Where in the song the analyzed audio starts.</param>
/// <param name="AppleId">Apple Music track id, used to look up the song's length.</param>
public sealed record RecognizedSong(
    string Title,
    string Artist,
    string? CoverUrl = null,
    TimeSpan? Offset = null,
    string? AppleId = null)
{
    public string Display => string.IsNullOrWhiteSpace(Artist) ? Title : $"{Artist} - {Title}";
}

/// <summary>
/// Sends an audio signature to Shazam and reads back the matching song, if any.
/// </summary>
public sealed class ShazamClient : IDisposable
{
    private const string Endpoint =
        "https://amp.shazam.com/discovery/v5/en-US/GB/iphone/-/tag/{0}/{1}" +
        "?sync=true&webv3=true&sampling=true&connected=&shazamapiversion=v3" +
        "&sharehub=true&hubv5minorversion=v5.1&hidelb=true&video=v3";

    private const string UserAgent = "Dalvik/2.1.0 (Linux; U; Android 5.0.2; VS980 4G Build/LRX22G)";

    private readonly HttpClient _http;
    private readonly Dictionary<string, TimeSpan?> _durations = new();

    public ShazamClient()
    {
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
        };

        _http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };
        _http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", UserAgent);
        _http.DefaultRequestHeaders.TryAddWithoutValidation("X-Shazam-Platform", "IPHONE");
        _http.DefaultRequestHeaders.TryAddWithoutValidation("X-Shazam-AppVersion", "14.1.0");
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "*/*");
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Accept-Language", "en-US");
    }

    /// <summary>
    /// Identifies the song in a few seconds of 16 kHz mono audio. Returns null when nothing matched.
    /// Throws on network or service errors.
    /// </summary>
    public async Task<RecognizedSong?> RecognizeAsync(short[] samples, CancellationToken cancellationToken)
    {
        // The fingerprint takes a moment to compute; keep it off the UI thread.
        var (uri, durationMs) = await Task.Run(() => ShazamSignature.Create(samples), cancellationToken);

        var body = new JsonObject
        {
            ["timezone"] = "Europe/Paris",
            ["signature"] = new JsonObject { ["uri"] = uri, ["samplems"] = durationMs },
            ["timestamp"] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            ["context"] = new JsonObject(),
            ["geolocation"] = new JsonObject(),
        };

        var url = string.Format(Endpoint, Guid.NewGuid().ToString().ToUpperInvariant(), Guid.NewGuid().ToString().ToUpperInvariant());
        using var content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        using var response = await _http.PostAsync(url, content, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        if (!json.RootElement.TryGetProperty("track", out var track) || track.ValueKind != JsonValueKind.Object)
            return null;

        var title = track.TryGetProperty("title", out var t) ? t.GetString() : null;
        var artist = track.TryGetProperty("subtitle", out var a) ? a.GetString() : null;

        if (string.IsNullOrWhiteSpace(title))
            return null;

        return new RecognizedSong(title.Trim(), artist?.Trim() ?? "", CoverUrl(track),
            MatchOffset(json.RootElement), AppleId(track));
    }

    /// <summary>
    /// The length of a song, from Apple's public catalog. Null when it is not known.
    /// </summary>
    public async Task<TimeSpan?> GetDurationAsync(string appleId, CancellationToken cancellationToken)
    {
        if (_durations.TryGetValue(appleId, out var known))
            return known;

        TimeSpan? duration = null;
        try
        {
            using var response = await _http.GetAsync(
                "https://itunes.apple.com/lookup?id=" + Uri.EscapeDataString(appleId), cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                if (json.RootElement.TryGetProperty("results", out var results) && results.ValueKind == JsonValueKind.Array)
                {
                    foreach (var result in results.EnumerateArray())
                    {
                        if (result.TryGetProperty("trackTimeMillis", out var ms) && ms.TryGetInt64(out var millis) && millis > 0)
                        {
                            duration = TimeSpan.FromMilliseconds(millis);
                            break;
                        }
                    }
                }
            }
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            // Unknown length: the caller checks again on a short timer instead.
        }

        if (_durations.Count > 200)
            _durations.Clear();
        _durations[appleId] = duration;
        return duration;
    }

    private static TimeSpan? MatchOffset(JsonElement root)
    {
        if (root.TryGetProperty("matches", out var matches) && matches.ValueKind == JsonValueKind.Array)
        {
            foreach (var match in matches.EnumerateArray())
            {
                if (match.TryGetProperty("offset", out var offset) && offset.TryGetDouble(out var seconds) && seconds >= 0)
                    return TimeSpan.FromSeconds(seconds);
            }
        }

        return null;
    }

    private static string? AppleId(JsonElement track)
    {
        if (!track.TryGetProperty("hub", out var hub) || !hub.TryGetProperty("actions", out var actions)
            || actions.ValueKind != JsonValueKind.Array)
            return null;

        foreach (var action in actions.EnumerateArray())
        {
            if (action.TryGetProperty("type", out var type) && type.GetString() == "applemusicplay"
                && action.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String
                && id.GetString() is { Length: > 0 } value && value.All(char.IsAsciiDigit))
                return value;
        }

        return null;
    }

    /// <summary>The album cover, in the best size Shazam offers.</summary>
    private static string? CoverUrl(JsonElement track)
    {
        if (!track.TryGetProperty("images", out var images) || images.ValueKind != JsonValueKind.Object)
            return null;

        foreach (var name in new[] { "coverarthq", "coverart" })
        {
            if (images.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                && Uri.TryCreate(value.GetString(), UriKind.Absolute, out var uri)
                && uri.Scheme == Uri.UriSchemeHttps)
                return uri.AbsoluteUri;
        }

        return null;
    }

    public void Dispose() => _http.Dispose();
}
