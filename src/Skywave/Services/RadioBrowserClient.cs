using System.Net.Http.Json;
using Skywave.Models;

namespace Skywave.Services;

/// <summary>
/// Client for the free Radio Browser catalog (https://www.radio-browser.info).
/// </summary>
public sealed class RadioBrowserClient : IDisposable
{
    private static readonly string[] Servers =
    [
        "de1.api.radio-browser.info",
        "fi1.api.radio-browser.info",
        "de2.api.radio-browser.info",
    ];

    private readonly HttpClient _http;

    public RadioBrowserClient()
    {
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

        var version = typeof(RadioBrowserClient).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";
        _http.DefaultRequestHeaders.UserAgent.ParseAdd($"Skywave/{version}");
    }

    public Task<IReadOnlyList<Station>> SearchAsync(
        string name, string countryCode, string tag, CancellationToken cancellationToken) =>
        QueryAsync("clickcount", name, countryCode, tag, 100, cancellationToken);

    /// <summary>
    /// Stations in a given order: "clickcount" (most played), "clicktrend" (trending now) or "random".
    /// </summary>
    public async Task<IReadOnlyList<Station>> QueryAsync(
        string order, string? name, string? countryCode, string? tag, int limit, CancellationToken cancellationToken)
    {
        var query = new List<string>
        {
            "hidebroken=true",
            $"order={order}",
            "reverse=true",
            $"limit={limit}",
        };

        if (!string.IsNullOrWhiteSpace(name)) query.Add($"name={Uri.EscapeDataString(name)}");
        if (!string.IsNullOrWhiteSpace(countryCode)) query.Add($"countrycode={Uri.EscapeDataString(countryCode)}");
        if (!string.IsNullOrWhiteSpace(tag))
        {
            query.Add($"tag={Uri.EscapeDataString(tag)}");
            query.Add("tagExact=true");
        }

        var stations = await GetAsync<List<Station>>("/json/stations/search?" + string.Join('&', query), cancellationToken);

        return (stations ?? [])
            .Where(s => Uri.TryCreate(s.StreamUrl, UriKind.Absolute, out _))
            .ToList();
    }

    /// <summary>Working stations whose name is exactly this one, most played first.</summary>
    public async Task<IReadOnlyList<Station>> FindByNameAsync(string name, CancellationToken cancellationToken)
    {
        var stations = await GetAsync<List<Station>>(
            "/json/stations/search?hidebroken=true&order=clickcount&reverse=true&limit=40&nameExact=true&name="
            + Uri.EscapeDataString(name.Trim()), cancellationToken);

        return (stations ?? [])
            .Where(s => Uri.TryCreate(s.StreamUrl, UriKind.Absolute, out _))
            .ToList();
    }

    /// <summary>The catalog's current entries for these stations, including whether they still work.</summary>
    public async Task<IReadOnlyList<Station>> GetByUuidsAsync(IEnumerable<string> uuids, CancellationToken cancellationToken)
    {
        var all = new List<Station>();
        foreach (var chunk in uuids.Where(u => !string.IsNullOrWhiteSpace(u)).Chunk(40))
        {
            var stations = await GetAsync<List<Station>>(
                "/json/stations/byuuid?uuids=" + Uri.EscapeDataString(string.Join(',', chunk)), cancellationToken);
            all.AddRange(stations ?? []);
        }

        return all;
    }

    public async Task<IReadOnlyList<CountryInfo>> GetCountriesAsync(CancellationToken cancellationToken)
    {
        var countries = await GetAsync<List<CountryInfo>>("/json/countries?hidebroken=true", cancellationToken);

        return (countries ?? [])
            .Where(c => c.Code.Length == 2 && c.StationCount > 0)
            .ToList();
    }

    public async Task<IReadOnlyList<TagInfo>> GetTagsAsync(CancellationToken cancellationToken)
    {
        var tags = await GetAsync<List<TagInfo>>(
            "/json/tags?order=stationcount&reverse=true&hidebroken=true&limit=150", cancellationToken);

        return (tags ?? [])
            .Where(t => !string.IsNullOrWhiteSpace(t.Name))
            .ToList();
    }

    private async Task<T?> GetAsync<T>(string path, CancellationToken cancellationToken)
    {
        Exception? lastError = null;

        foreach (var server in Servers)
        {
            try
            {
                return await _http.GetFromJsonAsync<T>($"https://{server}{path}", cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                lastError = ex;
            }
        }

        throw new HttpRequestException("No Radio Browser server responded.", lastError);
    }

    /// <summary>
    /// Tells Radio Browser that a station was played, which keeps its popularity ranking useful.
    /// </summary>
    public async Task RegisterClickAsync(string stationUuid)
    {
        if (string.IsNullOrWhiteSpace(stationUuid))
            return;

        foreach (var server in Servers)
        {
            try
            {
                using var response = await _http.GetAsync($"https://{server}/json/url/{Uri.EscapeDataString(stationUuid)}");
                if (response.IsSuccessStatusCode)
                    return;
            }
            catch
            {
                // Not important enough to bother the user; try the next server.
            }
        }
    }

    public void Dispose() => _http.Dispose();
}
