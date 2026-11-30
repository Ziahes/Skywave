using System.Text.Json.Serialization;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Skywave.Models;

public sealed class Station : ObservableObject
{
    private bool _isFavorite;
    private Bitmap? _logo;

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
    [JsonPropertyName("clickcount")] public int ClickCount { get; set; }

    /// <summary>1 when Radio Browser's last check found the stream working.</summary>
    [JsonPropertyName("lastcheckok")] public int LastCheckOk { get; set; } = 1;

    /// <summary>Added by hand from a link, so it isn't in the Radio Browser catalog.</summary>
    [JsonIgnore]
    public bool IsCustom => StationUuid.StartsWith("custom-", StringComparison.Ordinal);

    [JsonIgnore]
    public bool IsFavorite
    {
        get => _isFavorite;
        set => SetProperty(ref _isFavorite, value);
    }

    [JsonIgnore]
    public Bitmap? Logo
    {
        get => _logo;
        set
        {
            if (SetProperty(ref _logo, value))
                OnPropertyChanged(nameof(HasLogo));
        }
    }

    [JsonIgnore]
    public bool HasLogo => _logo is not null;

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
