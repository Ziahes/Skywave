using System.Globalization;
using System.Text.Json.Serialization;

namespace Skywave.Models;

/// <summary>
/// A song heard on a station, kept in the song history.
/// </summary>
public sealed class SongEntry
{
    public string Title { get; set; } = "";
    public string StationName { get; set; } = "";
    public DateTime PlayedAt { get; set; }

    /// <summary>Apple Music id from the recognition, used to open the exact song on each platform.</summary>
    public string? AppleId { get; set; }

    [JsonIgnore]
    public string Details
    {
        get
        {
            var local = PlayedAt.ToLocalTime();
            var time = local.Date == DateTime.Today
                ? local.ToString("t", CultureInfo.CurrentCulture)
                : local.ToString("d MMM, t", CultureInfo.CurrentCulture);

            return $"{StationName} · {time}";
        }
    }
}
