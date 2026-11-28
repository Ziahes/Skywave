using System.Text.Json;

namespace Skywave.Services;

public sealed class AppSettings
{
    public double Volume { get; set; } = 70;

    /// <summary>Interface language code ("en" or "es"). Null means follow the system language.</summary>
    public string? Language { get; set; }

    /// <summary>When true, closing the window keeps Skywave playing in the system tray.</summary>
    public bool CloseToTray { get; set; } = true;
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
