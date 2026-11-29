using System.Text.Json;

namespace Skywave.Services;

public sealed class AppSettings
{
    public double Volume { get; set; } = 70;

    /// <summary>Interface language code ("en" or "es"). Null means follow the system language.</summary>
    public string? Language { get; set; }

    /// <summary>When true, closing the window keeps Skywave playing in the system tray.</summary>
    public bool CloseToTray { get; set; } = true;

    /// <summary>LibVLC equalizer preset index, or -1 when the equalizer is off.</summary>
    public int EqualizerPreset { get; set; } = -1;

    /// <summary>Show a notice when the song changes while the main window is hidden.</summary>
    public bool ShowSongNotifications { get; set; } = true;

    /// <summary>Show the station and song on the user's Discord profile.</summary>
    public bool DiscordPresence { get; set; } = true;

    /// <summary>Color theme id.</summary>
    public string? Theme { get; set; }

    /// <summary>Last position of the mini player on screen, in pixels.</summary>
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
