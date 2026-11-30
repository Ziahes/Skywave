using System.Text.Json;

namespace Skywave.Services;

public sealed class AppSettings
{
    public double Volume { get; set; } = 70;

    /// <summary>Interface language code ("en", "es", "fr", "pt" or "de"). Null means follow the system language.</summary>
    public string? Language { get; set; }

    /// <summary>When true, closing the window keeps Skywave playing in the system tray.</summary>
    public bool CloseToTray { get; set; } = true;

    /// <summary>LibVLC equalizer preset index, or -1 when the equalizer is off.</summary>
    public int EqualizerPreset { get; set; } = -1;

    /// <summary>Whether the equalizer is on. Null in settings from before the custom equalizer.</summary>
    public bool? EqualizerEnabled { get; set; }

    /// <summary>Level of each equalizer band in dB.</summary>
    public float[]? EqualizerBands { get; set; }

    /// <summary>Even out the volume between stations.</summary>
    public bool VolumeLeveling { get; set; } = true;

    /// <summary>Play the best quality version of a station when the catalog has several.</summary>
    public bool BestQuality { get; set; } = true;

    /// <summary>When the favorites were last checked for stations that stopped working.</summary>
    public DateTime? FavoritesCheckedAt { get; set; }

    /// <summary>Show a notice when the song changes while the main window is hidden.</summary>
    public bool ShowSongNotifications { get; set; } = true;

    /// <summary>Show the station and song on the user's Discord profile.</summary>
    public bool DiscordPresence { get; set; } = true;

    /// <summary>How the visualizer draws the music ("Bars", "Mirror", "Wave", "Led" or "Dots").</summary>
    public string? VisualizerStyle { get; set; }

    /// <summary>Color theme id.</summary>
    public string? Theme { get; set; }

    /// <summary>Last position of the mini player on screen, in pixels.</summary>
    /// <summary>True once the welcome screen has been completed or skipped.</summary>
    public bool OnboardingDone { get; set; }

    /// <summary>Country and genres picked on the welcome screen, used by Discover.</summary>
    public string? PreferredCountry { get; set; }
    public List<string>? PreferredGenres { get; set; }

    public bool MiniPlayerTopmost { get; set; } = true;

    /// <summary>0 small, 1 normal, 2 large.</summary>
    public int MiniPlayerSize { get; set; } = 1;

    /// <summary>Opacity in percent, 40 to 100.</summary>
    public int MiniPlayerOpacity { get; set; } = 100;

    public int? MiniPlayerX { get; set; }
    public int? MiniPlayerY { get; set; }
}

/// <summary>
/// Saves user settings to %AppData%\Skywave\settings.json.
/// </summary>
public static class SettingsStore
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Skywave", "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
        }
        catch
        {
            // A damaged settings file should never stop the app from opening.
        }

        return new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(settings, JsonOptions));
        }
        catch
        {
            // Losing a setting is not worth crashing over.
        }
    }
}
