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

    public async Task<IReadOnlyList<Station>> SearchAsync(
        string name, string country, string tag, CancellationToken cancellationToken)
    {
        var query = new List<string>
        {
            "hidebroken=true",
            "order=clickcount",
            "reverse=true",
            "limit=100",
        };

        if (!string.IsNullOrWhiteSpace(name)) query.Add($"name={Uri.EscapeDataString(name)}");
        if (!string.IsNullOrWhiteSpace(country)) query.Add($"country={Uri.EscapeDataString(country)}");
        if (!string.IsNullOrWhiteSpace(tag)) query.Add($"tag={Uri.EscapeDataString(tag)}");

        var path = "/json/stations/search?" + string.Join('&', query);
        Exception? lastError = null;

        foreach (var server in Servers)
        {
            try
            {
                var stations = await _http.GetFromJsonAsync<List<Station>>(
                    $"https://{server}{path}", cancellationToken);

                return (stations ?? [])
                    .Where(s => Uri.TryCreate(s.StreamUrl, UriKind.Absolute, out _))
                    .ToList();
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
