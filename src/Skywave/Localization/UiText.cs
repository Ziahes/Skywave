namespace Skywave.Localization;

/// <summary>
/// All interface texts for one language. Switching language swaps the whole instance.
/// </summary>
public sealed class UiText
{
    public required string Code { get; init; }

    public required string SearchNameHint { get; init; }
    public required string SearchCountryHint { get; init; }
    public required string SearchGenreHint { get; init; }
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

    public static UiText English { get; } = new()
    {
        Code = "en",
        SearchNameHint = "Station name",
        SearchCountryHint = "Country",
        SearchGenreHint = "Genre",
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
    };

    public static UiText Spanish { get; } = new()
    {
        Code = "es",
        SearchNameHint = "Nombre de la emisora",
        SearchCountryHint = "País",
        SearchGenreHint = "Género",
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
    };

    public static IReadOnlyList<UiText> All { get; } = [English, Spanish];

    public static UiText FromCode(string? code) =>
        All.FirstOrDefault(t => string.Equals(t.Code, code, StringComparison.OrdinalIgnoreCase))
        ?? (System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es" ? Spanish : English);
}
