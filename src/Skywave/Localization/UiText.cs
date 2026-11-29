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
    public required string CountrySearchHint { get; init; }
    public required string GenreSearchHint { get; init; }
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
    public required string EqualizerCustom { get; init; }
    public required string EqualizerToggle { get; init; }
    public required string EqualizerReset { get; init; }
    public required string SectionVolumeLeveling { get; init; }
    public required string SectionQuality { get; init; }
    public required string QualityHelp { get; init; }
    public required string QualityToggle { get; init; }
    public required string QualityUpgradedFormat { get; init; }
    public required string FavoriteRepairedFormat { get; init; }
    public required string FavoritesRepairedFormat { get; init; }
    public required string VolumeLevelingHelp { get; init; }
    public required string VolumeLevelingToggle { get; init; }
    public required IReadOnlyList<string> EqualizerPresets { get; init; }
    public required string MiniPlayer { get; init; }
    public required string OpenFullPlayer { get; init; }
    public required string SongNotifications { get; init; }
    public required string NowPlayingHeader { get; init; }

    public required string TabGeneral { get; init; }
    public required string TabSound { get; init; }
    public required string TabNotifications { get; init; }
    public required string TabShortcuts { get; init; }
    public required string TabAbout { get; init; }
    public required string Cancel { get; init; }
    public required string Save { get; init; }
    public required string LanguageHelp { get; init; }
    public required string SectionTheme { get; init; }
    public required string SectionVisualizer { get; init; }
    public required string VisualizerHelp { get; init; }
    public required string VisualizerBars { get; init; }
    public required string VisualizerMirror { get; init; }
    public required string VisualizerWave { get; init; }
    public required string VisualizerLed { get; init; }
    public required string VisualizerDots { get; init; }
    public required string ThemeHelp { get; init; }
    public required string SectionTray { get; init; }
    public required string TrayHelp { get; init; }
    public required string EqualizerHelp { get; init; }
    public required string SectionSongs { get; init; }
    public required string SongNotificationsHelp { get; init; }
    public required string ShortcutsIntro { get; init; }
    public required string AboutDescription { get; init; }
    public required string VersionFormat { get; init; }
    public required string OpenGitHub { get; init; }
    public required string SupportKofi { get; init; }
    public required string AboutCredits { get; init; }
    public required string SectionUpdates { get; init; }
    public required string CheckUpdates { get; init; }
    public required string CheckingUpdates { get; init; }
    public required string UpToDate { get; init; }
    public required string UpdateAvailableFormat { get; init; }
    public required string UpdateInstallFormat { get; init; }
    public required string UpdateDownloadFormat { get; init; }
    public required string UpdateDownloadingFormat { get; init; }
    public required string UpdateInstalling { get; init; }
    public required string UpdateCancelled { get; init; }
    public required string UpdateFailedFormat { get; init; }
    public required string SearchSubtitle { get; init; }
    public required string FavoritesSubtitle { get; init; }
    public required string RecentSubtitle { get; init; }
    public required string SongsSubtitle { get; init; }
    public required string TabDiscord { get; init; }
    public required string TabNowPlaying { get; init; }
    public required string TabDiscover { get; init; }
    public required string AmbientMode { get; init; }
    public required string AmbientExit { get; init; }
    public required string DiscoverSubtitle { get; init; }
    public required string DiscoverBecauseFormat { get; init; }
    public required string DiscoverPopularFormat { get; init; }
    public required string DiscoverTrending { get; init; }
    public required string DiscoverSurprise { get; init; }
    public required string DiscoverShuffle { get; init; }
    public required string DiscoverRefresh { get; init; }
    public required string DiscoverLoading { get; init; }
    public required string DiscoverError { get; init; }
    public required string ScrollLeft { get; init; }
    public required string ScrollRight { get; init; }
    public required string NowPlayingEmpty { get; init; }
    public required string NowPlayingEmptyHint { get; init; }
    public required string BrowseStations { get; init; }
    public required string DiscordToggle { get; init; }
    public required string DiscordHelp { get; init; }

    public static UiText English { get; } = new()
    {
        Code = "en",
        SearchNameHint = "Station name",
        AnyCountry = "All countries",
        AnyGenre = "All genres",
        CountrySearchHint = "Type a country…",
        GenreSearchHint = "Type a genre…",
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
        SearchSong = "Listen on…",
        SearchYouTube = "Open on YouTube",
        SearchSpotify = "Open on Spotify",
        SongCopied = "Song copied",
        Equalizer = "Equalizer",
        EqualizerCustom = "Custom",
        EqualizerToggle = "Use the equalizer",
        EqualizerReset = "Reset",
        SectionVolumeLeveling = "Even volume",
        SectionQuality = "Quality",
        QualityHelp = "Many stations are listed several times with different quality. Skywave can play the best one that works.",
        QualityToggle = "Pick the best quality automatically",
        QualityUpgradedFormat = "Better quality: {0} kbps",
        FavoriteRepairedFormat = "\u201C{0}\u201D had stopped working and now plays from a new link",
        FavoritesRepairedFormat = "{0} favorites had stopped working and now play from new links",
        VolumeLevelingHelp = "Some stations sound much louder than others. Skywave can turn each one up or down so they all sound alike.",
        VolumeLevelingToggle = "Even out the volume between stations",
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
        TabGeneral = "General",
        TabSound = "Sound",
        TabNotifications = "Notices",
        TabShortcuts = "Shortcuts",
        TabAbout = "About",
        Cancel = "Cancel",
        Save = "Save",
        LanguageHelp = "The language of the whole interface. Country names follow it too.",
        SectionTheme = "Theme",
        SectionVisualizer = "Visualizer",
        VisualizerHelp = "How the music is drawn in the player, the mini player and ambient mode.",
        VisualizerBars = "Bars",
        VisualizerMirror = "Mirror",
        VisualizerWave = "Wave",
        VisualizerLed = "LED",
        VisualizerDots = "Dots",
        ThemeHelp = "The colors of Skywave. You can see each one right away; Save keeps it.",
        SectionTray = "System tray",
        TrayHelp = "Skywave keeps an icon in the tray to control it while the window is closed.",
        EqualizerHelp = "Start from a preset or move the sliders yourself. You hear each change straight away.",
        SectionSongs = "New song",
        SongNotificationsHelp = "A small card in the corner of the screen announces each new song.",
        ShortcutsIntro = "Shortcuts work while the Skywave window is active. Media keys work everywhere.",
        AboutDescription = "Internet radio for your desktop. Thousands of stations from all over the world, one double-click away.",
        VersionFormat = "Version {0}",
        OpenGitHub = "View on GitHub",
        SupportKofi = "Support on Ko-fi",
        AboutCredits = "Stations from Radio Browser · Audio by LibVLC · Interface built with Avalonia",
        SectionUpdates = "Updates",
        CheckUpdates = "Check for updates",
        CheckingUpdates = "Checking for updates…",
        UpToDate = "You have the latest version.",
        UpdateAvailableFormat = "Skywave {0} is available.",
        UpdateInstallFormat = "Update to {0}",
        UpdateDownloadFormat = "Download {0}",
        UpdateDownloadingFormat = "Downloading the update… {0}%",
        UpdateInstalling = "Installing the update. Skywave will open again by itself.",
        UpdateCancelled = "Update cancelled.",
        UpdateFailedFormat = "Couldn't update: {0}",
        SearchSubtitle = "Find stations from all over the world",
        FavoritesSubtitle = "The stations you love, one click away",
        RecentSubtitle = "What you have been listening to",
        SongsSubtitle = "Every song you have heard",
        TabDiscord = "Discord",
        TabNowPlaying = "Now playing",
        TabDiscover = "Discover",
        AmbientMode = "Ambient mode",
        AmbientExit = "Exit (Esc)",
        DiscoverSubtitle = "Stations picked for you",
        DiscoverBecauseFormat = "Because you like {0}",
        DiscoverPopularFormat = "Popular in {0}",
        DiscoverTrending = "Trending now",
        DiscoverSurprise = "Surprise me",
        DiscoverShuffle = "Show others",
        DiscoverRefresh = "Refresh",
        DiscoverLoading = "Finding stations for you…",
        DiscoverError = "Couldn't load the recommendations. Check your connection and try again.",
        ScrollLeft = "Previous",
        ScrollRight = "Next",
        NowPlayingEmpty = "Nothing is playing yet",
        NowPlayingEmptyHint = "Pick a station to start listening.",
        BrowseStations = "Browse stations",
        DiscordToggle = "Show what I'm listening to on my Discord profile",
        DiscordHelp = "Your profile will show \"Listening to Skywave\" with the station, the song and its logo. Discord needs to be open on this computer.",
        Shortcuts = "Keyboard shortcuts",
        ShortcutsHelp = "Space · Play / stop\nCtrl+F · Search\nCtrl+D · Favorite the current station\nCtrl+1…6 · Switch sections\nCtrl+↑ / Ctrl+↓ · Volume\nCtrl+Shift+C · Copy the song\nMedia keys · Play / stop, next / previous favorite",
    };

    public static UiText Spanish { get; } = new()
    {
        Code = "es",
        SearchNameHint = "Nombre de la emisora",
        AnyCountry = "Todos los países",
        AnyGenre = "Todos los géneros",
        CountrySearchHint = "Escribe un país…",
        GenreSearchHint = "Escribe un género…",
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
        SearchSong = "Escuchar en…",
        SearchYouTube = "Abrir en YouTube",
        SearchSpotify = "Abrir en Spotify",
        SongCopied = "Canción copiada",
        Equalizer = "Ecualizador",
        EqualizerCustom = "Personalizado",
        EqualizerToggle = "Usar el ecualizador",
        EqualizerReset = "Restablecer",
        SectionVolumeLeveling = "Volumen igualado",
        SectionQuality = "Calidad",
        QualityHelp = "Muchas emisoras aparecen varias veces con distinta calidad. Skywave puede poner la mejor que funcione.",
        QualityToggle = "Elegir la mejor calidad automáticamente",
        QualityUpgradedFormat = "Mejor calidad: {0} kbps",
        FavoriteRepairedFormat = "«{0}» había dejado de funcionar y ahora suena con un enlace nuevo",
        FavoritesRepairedFormat = "{0} favoritas habían dejado de funcionar y ahora suenan con enlaces nuevos",
        VolumeLevelingHelp = "Algunas emisoras suenan mucho más fuerte que otras. Skywave puede subir o bajar cada una para que todas suenen parecido.",
        VolumeLevelingToggle = "Igualar el volumen entre emisoras",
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
        TabGeneral = "General",
        TabSound = "Sonido",
        TabNotifications = "Avisos",
        TabShortcuts = "Atajos",
        TabAbout = "Acerca de",
        Cancel = "Cancelar",
        Save = "Guardar",
        LanguageHelp = "El idioma de toda la interfaz. Los nombres de los países también lo siguen.",
        SectionTheme = "Tema",
        SectionVisualizer = "Visualizador",
        VisualizerHelp = "Cómo se dibuja la música en el reproductor, el mini reproductor y el modo ambiente.",
        VisualizerBars = "Barras",
        VisualizerMirror = "Espejo",
        VisualizerWave = "Onda",
        VisualizerLed = "LED",
        VisualizerDots = "Puntos",
        ThemeHelp = "Los colores de Skywave. Cada uno se ve al momento; Guardar lo deja puesto.",
        SectionTray = "Bandeja del sistema",
        TrayHelp = "Skywave deja un icono en la bandeja para controlarlo con la ventana cerrada.",
        EqualizerHelp = "Parte de un ajuste o mueve tú los deslizadores. Cada cambio se oye al momento.",
        SectionSongs = "Canción nueva",
        SongNotificationsHelp = "Una pequeña tarjeta en la esquina de la pantalla anuncia cada canción nueva.",
        ShortcutsIntro = "Los atajos funcionan con la ventana de Skywave activa. Las teclas multimedia, en cualquier sitio.",
        AboutDescription = "Radio por internet para tu escritorio. Miles de emisoras de todo el mundo a un doble clic.",
        VersionFormat = "Versión {0}",
        OpenGitHub = "Ver en GitHub",
        SupportKofi = "Apoyar en Ko-fi",
        AboutCredits = "Emisoras de Radio Browser · Audio con LibVLC · Interfaz hecha con Avalonia",
        SectionUpdates = "Actualizaciones",
        CheckUpdates = "Buscar actualizaciones",
        CheckingUpdates = "Buscando actualizaciones…",
        UpToDate = "Tienes la última versión.",
        UpdateAvailableFormat = "Está disponible Skywave {0}.",
        UpdateInstallFormat = "Actualizar a {0}",
        UpdateDownloadFormat = "Descargar {0}",
        UpdateDownloadingFormat = "Descargando la actualización… {0} %",
        UpdateInstalling = "Instalando la actualización. Skywave se volverá a abrir solo.",
        UpdateCancelled = "Actualización cancelada.",
        UpdateFailedFormat = "No se pudo actualizar: {0}",
        SearchSubtitle = "Encuentra emisoras de todo el mundo",
        FavoritesSubtitle = "Las emisoras que te gustan, a un clic",
        RecentSubtitle = "Lo que has estado escuchando",
        SongsSubtitle = "Todas las canciones que has escuchado",
        TabDiscord = "Discord",
        TabNowPlaying = "Reproduciendo",
        TabDiscover = "Descubrir",
        AmbientMode = "Modo ambiente",
        AmbientExit = "Salir (Esc)",
        DiscoverSubtitle = "Emisoras elegidas para ti",
        DiscoverBecauseFormat = "Porque te gusta {0}",
        DiscoverPopularFormat = "Popular en {0}",
        DiscoverTrending = "Tendencias",
        DiscoverSurprise = "Sorpréndeme",
        DiscoverShuffle = "Otras",
        DiscoverRefresh = "Actualizar",
        DiscoverLoading = "Buscando emisoras para ti…",
        DiscoverError = "No se han podido cargar las recomendaciones. Revisa tu conexión y vuelve a intentarlo.",
        ScrollLeft = "Anteriores",
        ScrollRight = "Siguientes",
        NowPlayingEmpty = "Todavía no suena nada",
        NowPlayingEmptyHint = "Elige una emisora para empezar a escuchar.",
        BrowseStations = "Buscar emisoras",
        DiscordToggle = "Mostrar en mi perfil de Discord lo que estoy escuchando",
        DiscordHelp = "Tu perfil mostrará \"Escuchando Skywave\" con la emisora, la canción y su logo. Discord tiene que estar abierto en este ordenador.",
        Shortcuts = "Atajos de teclado",
        ShortcutsHelp = "Espacio · Reproducir / detener\nCtrl+F · Buscar\nCtrl+D · Favorita la emisora actual\nCtrl+1…6 · Cambiar de sección\nCtrl+↑ / Ctrl+↓ · Volumen\nCtrl+Shift+C · Copiar la canción\nTeclas multimedia · Reproducir / detener, favorita siguiente / anterior",
    };

    public static IReadOnlyList<UiText> All { get; } = [English, Spanish];

    public static UiText FromCode(string? code) =>
        All.FirstOrDefault(t => string.Equals(t.Code, code, StringComparison.OrdinalIgnoreCase))
        ?? (System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es" ? Spanish : English);
}
