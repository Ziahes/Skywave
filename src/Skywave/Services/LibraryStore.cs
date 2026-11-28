using System.Text.Json;
using Skywave.Models;

namespace Skywave.Services;

public sealed class Library
{
    public List<Station> Favorites { get; set; } = [];
    public List<Station> Recent { get; set; } = [];
    public List<SongEntry> Songs { get; set; } = [];
    public Station? LastStation { get; set; }
}

/// <summary>
/// Saves favorites, recent stations and the last station to %AppData%\Skywave\library.json.
/// </summary>
public static class LibraryStore
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Skywave", "library.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static Library Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<Library>(File.ReadAllText(FilePath), JsonOptions) ?? new Library();
        }
        catch
        {
            // A damaged library file should never stop the app from opening.
        }

        return new Library();
    }

    public static void Save(Library library)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);

            // Write to a temporary file first so a crash mid-write cannot wipe the favorites.
            var tempPath = FilePath + ".tmp";
            File.WriteAllText(tempPath, JsonSerializer.Serialize(library, JsonOptions));
            File.Move(tempPath, FilePath, overwrite: true);
        }
        catch
        {
            // Losing a save is not worth crashing over.
        }
    }
}
