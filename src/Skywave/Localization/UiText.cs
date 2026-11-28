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

    public required string ReconnectingFormat { get; init; }
    public required string CloseToTray { get; init; }
    public required string TrayShow { get; init; }
    public required string TrayPlay { get; init; }
    public required string TrayStop { get; init; }
    public required string TrayExit { get; init; }

    public required string TabSongs { get; init; }
    public required string SongsEmpty { get; init; }
    public required string CopySong { get; init; }
    public required string SearchSong { get; init; }
    public required string SearchYouTube { get; init; }
    public required string SearchSpotify { get; init; }
    public required string SongCopied { get; init; }
    public required string Shortcuts { get; init; }
    public required string ShortcutsHelp { get; init; }

    public required string Equalizer { get; init; }
    public required string EqualizerOff { get; init; }
    public required IReadOnlyList<string> EqualizerPresets { get; init; }
    public required string MiniPlayer { get; init; }
    public required string OpenFullPlayer { get; init; }
    public required string SongNotifications { get; init; }
    public required string NowPlayingHeader { get; init; }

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
        ReconnectingFormat = "Connection lost. Reconnecting… (attempt {0} of {1})",
        CloseToTray = "Keep playing in the tray when the window is closed",
        TrayShow = "Show Skywave",
        TrayPlay = "Play",
        TrayStop = "Stop",
        TrayExit = "Exit",
        TabSongs = "Songs",
        SongsEmpty = "The songs you hear will appear here.",
        CopySong = "Copy song",
        SearchSong = "Search song",
        SearchYouTube = "Search on YouTube",
        SearchSpotify = "Search on Spotify",
        SongCopied = "Song copied",
        Equalizer = "Equalizer",
        EqualizerOff = "Off",
        EqualizerPresets =
        [
            "Flat", "Classical", "Club", "Dance", "Full bass", "Full bass and treble", "Full treble",
            "Headphones", "Large hall", "Live", "Party", "Pop", "Reggae", "Rock", "Ska", "Soft",
            "Soft rock", "Techno",
        ],
        MiniPlayer = "Mini player",
        OpenFullPlayer = "Open Skywave",
        SongNotifications = "Show a notice when the song changes while the window is hidden",
        NowPlayingHeader = "Now playing",
        Shortcuts = "Keyboard shortcuts",
        ShortcutsHelp = "Space · Play / stop\nCtrl+F · Search\nCtrl+D · Favorite the current station\nCtrl+1…4 · Switch tabs\nCtrl+↑ / Ctrl+↓ · Volume\nCtrl+Shift+C · Copy the song\nMedia keys · Play / stop, next / previous favorite",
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
        ReconnectingFormat = "Se perdió la conexión. Reconectando… (intento {0} de {1})",
        CloseToTray = "Seguir sonando en la bandeja al cerrar la ventana",
        TrayShow = "Mostrar Skywave",
        TrayPlay = "Reproducir",
        TrayStop = "Detener",
        TrayExit = "Salir",
        TabSongs = "Canciones",
        SongsEmpty = "Aquí aparecerán las canciones que escuches.",
        CopySong = "Copiar canción",
        SearchSong = "Buscar canción",
        SearchYouTube = "Buscar en YouTube",
        SearchSpotify = "Buscar en Spotify",
        SongCopied = "Canción copiada",
        Equalizer = "Ecualizador",
        EqualizerOff = "Desactivado",
        EqualizerPresets =
        [
            "Plano", "Clásica", "Club", "Dance", "Graves potentes", "Graves y agudos", "Agudos potentes",
            "Auriculares", "Sala grande", "En directo", "Fiesta", "Pop", "Reggae", "Rock", "Ska", "Suave",
            "Rock suave", "Techno",
        ],
        MiniPlayer = "Mini reproductor",
        OpenFullPlayer = "Abrir Skywave",
        SongNotifications = "Avisar cuando cambia la canción con la ventana oculta",
        NowPlayingHeader = "Ahora suena",
        Shortcuts = "Atajos de teclado",
        ShortcutsHelp = "Espacio · Reproducir / detener\nCtrl+F · Buscar\nCtrl+D · Favorita la emisora actual\nCtrl+1…4 · Cambiar de pestaña\nCtrl+↑ / Ctrl+↓ · Volumen\nCtrl+Shift+C · Copiar la canción\nTeclas multimedia · Reproducir / detener, favorita siguiente / anterior",
    };

    public static IReadOnlyList<UiText> All { get; } = [English, Spanish];

    public static UiText FromCode(string? code) =>
        All.FirstOrDefault(t => string.Equals(t.Code, code, StringComparison.OrdinalIgnoreCase))
        ?? (System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es" ? Spanish : English);
}
