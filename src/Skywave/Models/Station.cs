using System.Text.Json.Serialization;

namespace Skywave.Models;

public sealed class Station
{
    [JsonPropertyName("stationuuid")] public string StationUuid { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("url")] public string Url { get; set; } = "";
    [JsonPropertyName("url_resolved")] public string UrlResolved { get; set; } = "";
    [JsonPropertyName("homepage")] public string Homepage { get; set; } = "";
    [JsonPropertyName("favicon")] public string Favicon { get; set; } = "";
    [JsonPropertyName("tags")] public string Tags { get; set; } = "";
    [JsonPropertyName("country")] public string Country { get; set; } = "";
    [JsonPropertyName("countrycode")] public string CountryCode { get; set; } = "";
    [JsonPropertyName("codec")] public string Codec { get; set; } = "";
    [JsonPropertyName("bitrate")] public int Bitrate { get; set; }

    [JsonIgnore]
    public string DisplayName => string.IsNullOrWhiteSpace(Name) ? "Unnamed station" : Name.Trim();

    [JsonIgnore]
    public string Initial
    {
        get
        {
            var first = DisplayName.FirstOrDefault(char.IsLetterOrDigit);
            return first == default ? "•" : char.ToUpperInvariant(first).ToString();
        }
    }

    [JsonIgnore]
    public string StreamUrl => string.IsNullOrWhiteSpace(UrlResolved) ? Url.Trim() : UrlResolved.Trim();

    [JsonIgnore]
    public string Subtitle
    {
        get
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(Country))
                parts.Add(Country.Trim());

            var tags = Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Take(3)
                .ToArray();
            if (tags.Length > 0)
                parts.Add(string.Join(", ", tags));

            if (!string.IsNullOrWhiteSpace(Codec))
                parts.Add(Bitrate > 0 ? $"{Codec} {Bitrate} kbps" : Codec);

            return string.Join(" · ", parts);
        }
    }
}
