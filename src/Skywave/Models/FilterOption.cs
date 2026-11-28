using System.Text.Json.Serialization;

namespace Skywave.Models;

/// <summary>
/// One entry of the country or genre dropdown. An empty value means "any".
/// </summary>
public sealed record FilterOption(string Value, string Label)
{
    public bool IsAny => Value.Length == 0;

    public override string ToString() => Label;
}

/// <summary>Country entry as returned by Radio Browser.</summary>
public sealed class CountryInfo
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("iso_3166_1")] public string Code { get; set; } = "";
    [JsonPropertyName("stationcount")] public int StationCount { get; set; }
}

/// <summary>Tag (genre) entry as returned by Radio Browser.</summary>
public sealed class TagInfo
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("stationcount")] public int StationCount { get; set; }
}
