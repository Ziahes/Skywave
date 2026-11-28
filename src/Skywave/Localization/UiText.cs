namespace Skywave.Localization;

/// <summary>
/// All interface texts for one language. Switching language swaps the whole instance.
/// </summary>
public sealed class UiText
{
    public required string Code { get; init; }

    public required string SearchNameHint { get; init; }
    public required string AnyCountry { get; init; }
    public required string AnyGenre { get; init; }
    public required string SearchButton { get; init; }
    public required string EmptyHint { get; init; }

    public required string Searching { get; init; }
    public required string NoResults { get; init; }
    public required string OneResult { get; init; }
    public required string ManyResultsFormat { get; init; }
    public required string CatalogError { get; init; }
    public required string InvalidStationUrl { get; init; }

    public required string NoStation { get; init; }
    public required string DoubleClickHint { get; init; }
    public required string Connecting { get; init; }
    public required string Live { get; init; }
    public required string PlaybackError { get; init; }
    public required string Stopped { get; init; }

    public required string Settings { get; init; }
    public required string Language { get; init; }

    public required string TabSearch { get; init; }
    public required string TabFavorites { get; init; }
    public required string TabRecent { get; init; }
    public required string FavoritesEmpty { get; init; }
    public required string RecentEmpty { get; init; }
    public required string ClearHistory { get; init; }
    public required string FavoriteTip { get; init; }
    public required string ResumeHint { get; init; }

    public static UiText English { get; } = new()
    {
        Code = "en",
        SearchNameHint = "Station name",
        AnyCountry = "All countries",
        AnyGenre = "All genres",
        SearchButton = "Search",
        EmptyHint = "Search stations by name, country or genre.",
        Searching = "Searching…",
        NoResults = "No stations found.",
        OneResult = "1 station found.",
        ManyResultsFormat = "{0} stations found.",
        CatalogError = "Could not reach the station catalog. Check your connection.",
        InvalidStationUrl = "This station does not have a valid address.",
        NoStation = "No station",
        DoubleClickHint = "Double-click a station to listen",
        Connecting = "Connecting…",
        Live = "Live",
        PlaybackError = "This station could not be played",
        Stopped = "Stopped",
        Settings = "Settings",
        Language = "Language",
        TabSearch = "Search",
        TabFavorites = "Favorites",
        TabRecent = "Recent",
        FavoritesEmpty = "You have no favorites yet. Click the heart next to a station to save it here.",
        RecentEmpty = "The stations you listen to will appear here.",
        ClearHistory = "Clear history",
        FavoriteTip = "Add to or remove from favorites",
        ResumeHint = "Press play to keep listening",
    };

    public static UiText Spanish { get; } = new()
    {
        Code = "es",
        SearchNameHint = "Nombre de la emisora",
        AnyCountry = "Todos los países",
        AnyGenre = "Todos los géneros",
        SearchButton = "Buscar",
        EmptyHint = "Busca emisoras por nombre, país o género.",
        Searching = "Buscando…",
        NoResults = "No se encontraron emisoras.",
        OneResult = "1 emisora encontrada.",
        ManyResultsFormat = "{0} emisoras encontradas.",
        CatalogError = "No se pudo conectar con el catálogo de emisoras. Revisa tu conexión.",
        InvalidStationUrl = "Esta emisora no tiene una dirección válida.",
        NoStation = "Ninguna emisora",
        DoubleClickHint = "Haz doble clic en una emisora para escucharla",
        Connecting = "Conectando…",
        Live = "En directo",
        PlaybackError = "No se pudo reproducir esta emisora",
        Stopped = "Detenido",
        Settings = "Ajustes",
        Language = "Idioma",
        TabSearch = "Buscar",
        TabFavorites = "Favoritas",
        TabRecent = "Recientes",
        FavoritesEmpty = "Todavía no tienes favoritas. Pulsa el corazón de una emisora para guardarla aquí.",
        RecentEmpty = "Aquí aparecerán las emisoras que escuches.",
        ClearHistory = "Borrar historial",
        FavoriteTip = "Añadir o quitar de favoritas",
        ResumeHint = "Pulsa play para seguir escuchando",
    };

    public static IReadOnlyList<UiText> All { get; } = [English, Spanish];

    public static UiText FromCode(string? code) =>
        All.FirstOrDefault(t => string.Equals(t.Code, code, StringComparison.OrdinalIgnoreCase))
        ?? (System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es" ? Spanish : English);
}
