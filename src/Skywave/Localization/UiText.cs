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
    public required string AddStation { get; init; }
    public required string ToPhone { get; init; }
    public required string ToPhoneTitle { get; init; }
    public required string ToPhoneHelp { get; init; }
    public required string ToPhoneNote { get; init; }
    public required string ToPhoneEmpty { get; init; }
    public required string CopyLink { get; init; }
    public required string LinkCopied { get; init; }
    public required string Done { get; init; }
    public required string AddStationTitle { get; init; }
    public required string AddStationHelp { get; init; }
    public required string AddStationName { get; init; }
    public required string AddStationLink { get; init; }
    public required string AddStationWebsite { get; init; }
    public required string AddStationNeedName { get; init; }
    public required string AddStationBadLink { get; init; }
    public required string WelcomeTitle { get; init; }
    public required string WelcomeSubtitle { get; init; }
    public required string WelcomeCountry { get; init; }
    public required string WelcomeGenres { get; init; }
    public required string WelcomeStart { get; init; }
    public required string WelcomeSkip { get; init; }
    public required string SectionMiniPlayer { get; init; }
    public required string MiniPlayerHelp { get; init; }
    public required string MiniTopmost { get; init; }
    public required string MiniSizeLabel { get; init; }
    public required string MiniSizeSmall { get; init; }
    public required string MiniSizeNormal { get; init; }
    public required string MiniSizeLarge { get; init; }
    public required string MiniOpacityLabel { get; init; }
    public required string QualityBetter { get; init; }
    public required string PreviousFavorite { get; init; }
    public required string NextFavorite { get; init; }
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
        ToPhone = "Send to phone",
        ToPhoneTitle = "Your favorites on your phone",
        ToPhoneHelp = "Scan this code with your phone's camera. Skywave opens in the browser and adds your favorites.",
        ToPhoneNote = "Stations you added by hand, and those that only stream over http, can't be played on the web and are left out.",
        ToPhoneEmpty = "Add some favorites first.",
        CopyLink = "Copy link",
        LinkCopied = "Link copied",
        Done = "Done",
        AddStation = "Add station",
        AddStationTitle = "Add a station",
        AddStationHelp = "Paste the link of any station, even one that isn't in the catalog. It's saved in your favorites.",
        AddStationName = "Name",
        AddStationLink = "Stream link",
        AddStationWebsite = "Website (optional, for the logo)",
        AddStationNeedName = "Give the station a name.",
        AddStationBadLink = "That doesn't look like a valid link. It should start with http:// or https://.",
        WelcomeTitle = "Welcome to Skywave",
        WelcomeSubtitle = "Tell us what you like and we'll pick stations for you. You can change it all later.",
        WelcomeCountry = "Your country",
        WelcomeGenres = "Genres you like",
        WelcomeStart = "Let's go",
        WelcomeSkip = "Skip",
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
        SectionMiniPlayer = "Mini player",
        MiniPlayerHelp = "The mouse wheel over the mini player changes the volume.",
        MiniTopmost = "Keep it above other windows",
        MiniSizeLabel = "Size",
        MiniSizeSmall = "Small",
        MiniSizeNormal = "Normal",
        MiniSizeLarge = "Large",
        MiniOpacityLabel = "Opacity",
        QualityBetter = "Better quality",
        PreviousFavorite = "Previous favorite",
        NextFavorite = "Next favorite",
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
        ToPhone = "Llevar al móvil",
        ToPhoneTitle = "Tus favoritas en el móvil",
        ToPhoneHelp = "Escanea este código con la cámara del móvil. Skywave se abrirá en el navegador y añadirá tus favoritas.",
        ToPhoneNote = "Las emisoras añadidas a mano y las que solo emiten por http no se pueden escuchar en la web y se quedan fuera.",
        ToPhoneEmpty = "Primero guarda alguna favorita.",
        CopyLink = "Copiar enlace",
        LinkCopied = "Enlace copiado",
        Done = "Hecho",
        AddStation = "Añadir emisora",
        AddStationTitle = "Añadir una emisora",
        AddStationHelp = "Pega el enlace de cualquier emisora, aunque no esté en el catálogo. Se guarda en tus favoritas.",
        AddStationName = "Nombre",
        AddStationLink = "Enlace de la emisión",
        AddStationWebsite = "Web (opcional, para el logo)",
        AddStationNeedName = "Ponle un nombre a la emisora.",
        AddStationBadLink = "Eso no parece un enlace válido. Tiene que empezar por http:// o https://.",
        WelcomeTitle = "Te damos la bienvenida a Skywave",
        WelcomeSubtitle = "Cuéntanos qué te gusta y elegiremos emisoras para ti. Puedes cambiarlo todo después.",
        WelcomeCountry = "Tu país",
        WelcomeGenres = "Géneros que te gustan",
        WelcomeStart = "Empezar",
        WelcomeSkip = "Saltar",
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
        SectionMiniPlayer = "Mini reproductor",
        MiniPlayerHelp = "La rueda del ratón sobre el mini reproductor cambia el volumen.",
        MiniTopmost = "Mantenerlo encima de otras ventanas",
        MiniSizeLabel = "Tamaño",
        MiniSizeSmall = "Pequeño",
        MiniSizeNormal = "Normal",
        MiniSizeLarge = "Grande",
        MiniOpacityLabel = "Opacidad",
        QualityBetter = "Mejor calidad",
        PreviousFavorite = "Favorita anterior",
        NextFavorite = "Favorita siguiente",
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

    public static UiText French { get; } = new()
    {
        Code = "fr",
        ToPhone = "Envoyer au mobile",
        ToPhoneTitle = "Vos favoris sur votre mobile",
        ToPhoneHelp = "Scannez ce code avec l'appareil photo de votre mobile. Skywave s'ouvre dans le navigateur et ajoute vos favoris.",
        ToPhoneNote = "Les stations ajoutées à la main et celles qui ne diffusent qu'en http ne peuvent pas être écoutées sur le web et sont laissées de côté.",
        ToPhoneEmpty = "Ajoutez d'abord quelques favoris.",
        CopyLink = "Copier le lien",
        LinkCopied = "Lien copié",
        Done = "Terminé",
        AddStation = "Ajouter une station",
        AddStationTitle = "Ajouter une station",
        AddStationHelp = "Collez le lien de n'importe quelle station, même si elle n'est pas dans le catalogue. Elle est enregistrée dans vos favoris.",
        AddStationName = "Nom",
        AddStationLink = "Lien du flux",
        AddStationWebsite = "Site web (facultatif, pour le logo)",
        AddStationNeedName = "Donnez un nom à la station.",
        AddStationBadLink = "Ce lien ne semble pas valide. Il doit commencer par http:// ou https://.",
        WelcomeTitle = "Bienvenue dans Skywave",
        WelcomeSubtitle = "Dites-nous ce que vous aimez et nous choisirons des stations pour vous. Vous pourrez tout changer plus tard.",
        WelcomeCountry = "Votre pays",
        WelcomeGenres = "Genres que vous aimez",
        WelcomeStart = "C'est parti",
        WelcomeSkip = "Passer",
        SearchNameHint = "Nom de la station",
        AnyCountry = "Tous les pays",
        AnyGenre = "Tous les genres",
        CountrySearchHint = "Tapez un pays…",
        GenreSearchHint = "Tapez un genre…",
        SearchButton = "Rechercher",
        EmptyHint = "Cherchez des stations par nom, pays ou genre.",
        Searching = "Recherche…",
        NoResults = "Aucune station trouvée.",
        OneResult = "1 station trouvée.",
        ManyResultsFormat = "{0} stations trouvées.",
        CatalogError = "Impossible de joindre le catalogue de stations. Vérifiez votre connexion.",
        InvalidStationUrl = "Cette station n'a pas d'adresse valide.",
        NoStation = "Aucune station",
        DoubleClickHint = "Double-cliquez sur une station pour l'écouter",
        Connecting = "Connexion…",
        PlaybackError = "Impossible de lire cette station",
        Stopped = "Arrêté",
        Settings = "Paramètres",
        Language = "Langue",
        TabSearch = "Rechercher",
        TabFavorites = "Favoris",
        TabRecent = "Récents",
        FavoritesEmpty = "Vous n'avez pas encore de favoris. Cliquez sur le cœur à côté d'une station pour l'enregistrer ici.",
        RecentEmpty = "Les stations que vous écoutez apparaîtront ici.",
        ClearHistory = "Effacer l'historique",
        FavoriteTip = "Ajouter aux favoris ou les retirer",
        ResumeHint = "Appuyez sur lecture pour continuer l'écoute",
        ReconnectingFormat = "Connexion perdue. Reconnexion… (tentative {0} sur {1})",
        CloseToTray = "Continuer la lecture dans la zone de notification quand la fenêtre est fermée",
        TrayShow = "Afficher Skywave",
        TrayPlay = "Lecture",
        TrayStop = "Arrêter",
        TrayExit = "Quitter",
        TabSongs = "Chansons",
        SongsEmpty = "Les chansons que vous entendez apparaîtront ici.",
        CopySong = "Copier la chanson",
        SearchSong = "Écouter sur…",
        SearchYouTube = "Ouvrir sur YouTube",
        SearchSpotify = "Ouvrir sur Spotify",
        SongCopied = "Chanson copiée",
        Equalizer = "Égaliseur",
        EqualizerCustom = "Personnalisé",
        EqualizerToggle = "Utiliser l'égaliseur",
        EqualizerReset = "Réinitialiser",
        SectionVolumeLeveling = "Volume égalisé",
        SectionQuality = "Qualité",
        SectionMiniPlayer = "Mini lecteur",
        MiniPlayerHelp = "La molette de la souris sur le mini lecteur change le volume.",
        MiniTopmost = "Le garder au-dessus des autres fenêtres",
        MiniSizeLabel = "Taille",
        MiniSizeSmall = "Petit",
        MiniSizeNormal = "Normal",
        MiniSizeLarge = "Grand",
        MiniOpacityLabel = "Opacité",
        QualityBetter = "Meilleure qualité",
        PreviousFavorite = "Favori précédent",
        NextFavorite = "Favori suivant",
        QualityHelp = "Beaucoup de stations apparaissent plusieurs fois avec une qualité différente. Skywave peut lire la meilleure qui fonctionne.",
        QualityToggle = "Choisir automatiquement la meilleure qualité",
        QualityUpgradedFormat = "Meilleure qualité : {0} kbps",
        FavoriteRepairedFormat = "« {0} » ne fonctionnait plus et utilise maintenant un nouveau lien",
        FavoritesRepairedFormat = "{0} favoris ne fonctionnaient plus et utilisent maintenant de nouveaux liens",
        VolumeLevelingHelp = "Certaines stations sonnent bien plus fort que d'autres. Skywave peut monter ou baisser chacune pour qu'elles sonnent toutes pareil.",
        VolumeLevelingToggle = "Égaliser le volume entre les stations",
        EqualizerPresets =
        [
            "Plat", "Classique", "Club", "Dance", "Basses fortes", "Basses et aigus forts", "Aigus forts", "Casque", "Grande salle", "Live", "Fête", "Pop", "Reggae", "Rock", "Ska", "Doux", "Soft rock", "Techno",
        ],
        MiniPlayer = "Mini lecteur",
        OpenFullPlayer = "Ouvrir Skywave",
        SongNotifications = "Afficher un avis quand la chanson change pendant que la fenêtre est masquée",
        NowPlayingHeader = "En cours de lecture",
        TabGeneral = "Général",
        TabSound = "Son",
        TabNotifications = "Avis",
        TabShortcuts = "Raccourcis",
        TabAbout = "À propos",
        Cancel = "Annuler",
        Save = "Enregistrer",
        LanguageHelp = "La langue de toute l'interface. Les noms des pays la suivent aussi.",
        SectionTheme = "Thème",
        SectionVisualizer = "Visualiseur",
        VisualizerHelp = "La façon dont la musique est dessinée dans le lecteur, le mini lecteur et le mode ambiance.",
        VisualizerBars = "Barres",
        VisualizerMirror = "Miroir",
        VisualizerWave = "Onde",
        VisualizerLed = "LED",
        VisualizerDots = "Points",
        ThemeHelp = "Les couleurs de Skywave. Chacune s'affiche tout de suite ; Enregistrer la conserve.",
        SectionTray = "Zone de notification",
        TrayHelp = "Skywave garde une icône dans la zone de notification pour le contrôler quand la fenêtre est fermée.",
        EqualizerHelp = "Partez d'un préréglage ou bougez vous-même les curseurs. Chaque changement s'entend tout de suite.",
        SectionSongs = "Nouvelle chanson",
        SongNotificationsHelp = "Une petite carte dans le coin de l'écran annonce chaque nouvelle chanson.",
        ShortcutsIntro = "Les raccourcis fonctionnent quand la fenêtre de Skywave est active. Les touches multimédia fonctionnent partout.",
        AboutDescription = "La radio internet pour votre bureau. Des milliers de stations du monde entier, à un double-clic.",
        VersionFormat = "Version {0}",
        OpenGitHub = "Voir sur GitHub",
        SupportKofi = "Soutenir sur Ko-fi",
        AboutCredits = "Stations de Radio Browser · Audio par LibVLC · Interface créée avec Avalonia",
        SectionUpdates = "Mises à jour",
        CheckUpdates = "Rechercher des mises à jour",
        CheckingUpdates = "Recherche de mises à jour…",
        UpToDate = "Vous avez la dernière version.",
        UpdateAvailableFormat = "Skywave {0} est disponible.",
        UpdateInstallFormat = "Mettre à jour vers {0}",
        UpdateDownloadFormat = "Télécharger {0}",
        UpdateDownloadingFormat = "Téléchargement de la mise à jour… {0} %",
        UpdateInstalling = "Installation de la mise à jour. Skywave se rouvrira tout seul.",
        UpdateCancelled = "Mise à jour annulée.",
        UpdateFailedFormat = "Impossible de mettre à jour : {0}",
        SearchSubtitle = "Trouvez des stations du monde entier",
        FavoritesSubtitle = "Les stations que vous aimez, à un clic",
        RecentSubtitle = "Ce que vous avez écouté",
        SongsSubtitle = "Toutes les chansons que vous avez entendues",
        TabDiscord = "Discord",
        TabNowPlaying = "En cours",
        TabDiscover = "Découvrir",
        AmbientMode = "Mode ambiance",
        AmbientExit = "Quitter (Échap)",
        DiscoverSubtitle = "Des stations choisies pour vous",
        DiscoverBecauseFormat = "Parce que vous aimez {0}",
        DiscoverPopularFormat = "Populaire : {0}",
        DiscoverTrending = "Tendances",
        DiscoverSurprise = "Surprenez-moi",
        DiscoverShuffle = "D'autres",
        DiscoverRefresh = "Actualiser",
        DiscoverLoading = "Recherche de stations pour vous…",
        DiscoverError = "Impossible de charger les recommandations. Vérifiez votre connexion et réessayez.",
        ScrollLeft = "Précédentes",
        ScrollRight = "Suivantes",
        NowPlayingEmpty = "Rien n'est encore en lecture",
        NowPlayingEmptyHint = "Choisissez une station pour commencer l'écoute.",
        BrowseStations = "Parcourir les stations",
        DiscordToggle = "Afficher ce que j'écoute sur mon profil Discord",
        DiscordHelp = "Votre profil affichera \"Écoute Skywave\" avec la station, la chanson et son logo. Discord doit être ouvert sur cet ordinateur.",
        Shortcuts = "Raccourcis clavier",
        ShortcutsHelp = "Espace · Lecture / arrêt\nCtrl+F · Rechercher\nCtrl+D · Mettre la station actuelle en favori\nCtrl+1…6 · Changer de section\nCtrl+↑ / Ctrl+↓ · Volume\nCtrl+Shift+C · Copier la chanson\nTouches multimédia · Lecture / arrêt, favori suivant / précédent",
    };

    public static UiText Portuguese { get; } = new()
    {
        Code = "pt",
        ToPhone = "Levar para o celular",
        ToPhoneTitle = "Suas favoritas no celular",
        ToPhoneHelp = "Escaneie este código com a câmera do celular. O Skywave abre no navegador e adiciona suas favoritas.",
        ToPhoneNote = "Estações adicionadas à mão e as que só transmitem por http não tocam na web e ficam de fora.",
        ToPhoneEmpty = "Primeiro salve alguma favorita.",
        CopyLink = "Copiar link",
        LinkCopied = "Link copiado",
        Done = "Pronto",
        AddStation = "Adicionar estação",
        AddStationTitle = "Adicionar uma estação",
        AddStationHelp = "Cole o link de qualquer estação, mesmo que não esteja no catálogo. Ela fica salva nas suas favoritas.",
        AddStationName = "Nome",
        AddStationLink = "Link da transmissão",
        AddStationWebsite = "Site (opcional, para o logo)",
        AddStationNeedName = "Dê um nome à estação.",
        AddStationBadLink = "Isso não parece um link válido. Ele deve começar com http:// ou https://.",
        WelcomeTitle = "Boas-vindas ao Skywave",
        WelcomeSubtitle = "Conte o que você gosta e vamos escolher estações para você. Dá para mudar tudo depois.",
        WelcomeCountry = "Seu país",
        WelcomeGenres = "Gêneros que você curte",
        WelcomeStart = "Começar",
        WelcomeSkip = "Pular",
        SearchNameHint = "Nome da estação",
        AnyCountry = "Todos os países",
        AnyGenre = "Todos os gêneros",
        CountrySearchHint = "Digite um país…",
        GenreSearchHint = "Digite um gênero…",
        SearchButton = "Buscar",
        EmptyHint = "Busque estações por nome, país ou gênero.",
        Searching = "Buscando…",
        NoResults = "Nenhuma estação encontrada.",
        OneResult = "1 estação encontrada.",
        ManyResultsFormat = "{0} estações encontradas.",
        CatalogError = "Não foi possível acessar o catálogo de estações. Verifique sua conexão.",
        InvalidStationUrl = "Esta estação não tem um endereço válido.",
        NoStation = "Nenhuma estação",
        DoubleClickHint = "Clique duas vezes em uma estação para ouvir",
        Connecting = "Conectando…",
        PlaybackError = "Não foi possível tocar esta estação",
        Stopped = "Parado",
        Settings = "Configurações",
        Language = "Idioma",
        TabSearch = "Buscar",
        TabFavorites = "Favoritas",
        TabRecent = "Recentes",
        FavoritesEmpty = "Você ainda não tem favoritas. Clique no coração ao lado de uma estação para salvá-la aqui.",
        RecentEmpty = "As estações que você ouvir vão aparecer aqui.",
        ClearHistory = "Limpar histórico",
        FavoriteTip = "Adicionar ou remover das favoritas",
        ResumeHint = "Aperte play para continuar ouvindo",
        ReconnectingFormat = "Conexão perdida. Reconectando… (tentativa {0} de {1})",
        CloseToTray = "Continuar tocando na bandeja quando a janela for fechada",
        TrayShow = "Mostrar Skywave",
        TrayPlay = "Tocar",
        TrayStop = "Parar",
        TrayExit = "Sair",
        TabSongs = "Músicas",
        SongsEmpty = "As músicas que você ouvir vão aparecer aqui.",
        CopySong = "Copiar música",
        SearchSong = "Ouvir no…",
        SearchYouTube = "Abrir no YouTube",
        SearchSpotify = "Abrir no Spotify",
        SongCopied = "Música copiada",
        Equalizer = "Equalizador",
        EqualizerCustom = "Personalizado",
        EqualizerToggle = "Usar o equalizador",
        EqualizerReset = "Redefinir",
        SectionVolumeLeveling = "Volume equilibrado",
        SectionQuality = "Qualidade",
        SectionMiniPlayer = "Miniplayer",
        MiniPlayerHelp = "A roda do mouse sobre o miniplayer muda o volume.",
        MiniTopmost = "Manter acima das outras janelas",
        MiniSizeLabel = "Tamanho",
        MiniSizeSmall = "Pequeno",
        MiniSizeNormal = "Normal",
        MiniSizeLarge = "Grande",
        MiniOpacityLabel = "Opacidade",
        QualityBetter = "Melhor qualidade",
        PreviousFavorite = "Favorita anterior",
        NextFavorite = "Próxima favorita",
        QualityHelp = "Muitas estações aparecem várias vezes com qualidades diferentes. O Skywave pode tocar a melhor que funcione.",
        QualityToggle = "Escolher a melhor qualidade automaticamente",
        QualityUpgradedFormat = "Melhor qualidade: {0} kbps",
        FavoriteRepairedFormat = "“{0}” tinha parado de funcionar e agora toca com um novo link",
        FavoritesRepairedFormat = "{0} favoritas tinham parado de funcionar e agora tocam com novos links",
        VolumeLevelingHelp = "Algumas estações soam bem mais alto que outras. O Skywave pode aumentar ou diminuir cada uma para que todas soem parecido.",
        VolumeLevelingToggle = "Equilibrar o volume entre as estações",
        EqualizerPresets =
        [
            "Plano", "Clássica", "Clube", "Dance", "Graves fortes", "Graves e agudos fortes", "Agudos fortes", "Fones de ouvido", "Grande salão", "Ao vivo", "Festa", "Pop", "Reggae", "Rock", "Ska", "Suave", "Soft rock", "Techno",
        ],
        MiniPlayer = "Miniplayer",
        OpenFullPlayer = "Abrir Skywave",
        SongNotifications = "Mostrar um aviso quando a música mudar com a janela oculta",
        NowPlayingHeader = "Tocando agora",
        TabGeneral = "Geral",
        TabSound = "Som",
        TabNotifications = "Avisos",
        TabShortcuts = "Atalhos",
        TabAbout = "Sobre",
        Cancel = "Cancelar",
        Save = "Salvar",
        LanguageHelp = "O idioma de toda a interface. Os nomes dos países também o seguem.",
        SectionTheme = "Tema",
        SectionVisualizer = "Visualizador",
        VisualizerHelp = "Como a música é desenhada no player, no miniplayer e no modo ambiente.",
        VisualizerBars = "Barras",
        VisualizerMirror = "Espelho",
        VisualizerWave = "Onda",
        VisualizerLed = "LED",
        VisualizerDots = "Pontos",
        ThemeHelp = "As cores do Skywave. Cada uma aparece na hora; Salvar a mantém.",
        SectionTray = "Bandeja do sistema",
        TrayHelp = "O Skywave mantém um ícone na bandeja para controlá-lo com a janela fechada.",
        EqualizerHelp = "Comece por uma predefinição ou mova os controles você mesmo. Cada mudança se ouve na hora.",
        SectionSongs = "Nova música",
        SongNotificationsHelp = "Um pequeno cartão no canto da tela anuncia cada nova música.",
        ShortcutsIntro = "Os atalhos funcionam com a janela do Skywave ativa. As teclas de mídia funcionam em qualquer lugar.",
        AboutDescription = "Rádio pela internet para o seu computador. Milhares de estações do mundo todo, a um clique duplo.",
        VersionFormat = "Versão {0}",
        OpenGitHub = "Ver no GitHub",
        SupportKofi = "Apoiar no Ko-fi",
        AboutCredits = "Estações do Radio Browser · Áudio com LibVLC · Interface feita com Avalonia",
        SectionUpdates = "Atualizações",
        CheckUpdates = "Procurar atualizações",
        CheckingUpdates = "Procurando atualizações…",
        UpToDate = "Você tem a versão mais recente.",
        UpdateAvailableFormat = "O Skywave {0} está disponível.",
        UpdateInstallFormat = "Atualizar para {0}",
        UpdateDownloadFormat = "Baixar {0}",
        UpdateDownloadingFormat = "Baixando a atualização… {0}%",
        UpdateInstalling = "Instalando a atualização. O Skywave vai abrir de novo sozinho.",
        UpdateCancelled = "Atualização cancelada.",
        UpdateFailedFormat = "Não foi possível atualizar: {0}",
        SearchSubtitle = "Encontre estações do mundo todo",
        FavoritesSubtitle = "As estações que você ama, a um clique",
        RecentSubtitle = "O que você andou ouvindo",
        SongsSubtitle = "Todas as músicas que você ouviu",
        TabDiscord = "Discord",
        TabNowPlaying = "Tocando agora",
        TabDiscover = "Descobrir",
        AmbientMode = "Modo ambiente",
        AmbientExit = "Sair (Esc)",
        DiscoverSubtitle = "Estações escolhidas para você",
        DiscoverBecauseFormat = "Porque você gosta de {0}",
        DiscoverPopularFormat = "Popular em {0}",
        DiscoverTrending = "Em alta",
        DiscoverSurprise = "Me surpreenda",
        DiscoverShuffle = "Outras",
        DiscoverRefresh = "Atualizar",
        DiscoverLoading = "Procurando estações para você…",
        DiscoverError = "Não foi possível carregar as recomendações. Verifique sua conexão e tente de novo.",
        ScrollLeft = "Anteriores",
        ScrollRight = "Próximas",
        NowPlayingEmpty = "Nada tocando ainda",
        NowPlayingEmptyHint = "Escolha uma estação para começar a ouvir.",
        BrowseStations = "Explorar estações",
        DiscordToggle = "Mostrar o que estou ouvindo no meu perfil do Discord",
        DiscordHelp = "Seu perfil vai mostrar \"Ouvindo Skywave\" com a estação, a música e o logo. O Discord precisa estar aberto neste computador.",
        Shortcuts = "Atalhos de teclado",
        ShortcutsHelp = "Espaço · Tocar / parar\nCtrl+F · Buscar\nCtrl+D · Favoritar a estação atual\nCtrl+1…6 · Mudar de seção\nCtrl+↑ / Ctrl+↓ · Volume\nCtrl+Shift+C · Copiar a música\nTeclas de mídia · Tocar / parar, próxima / anterior favorita",
    };

    public static UiText German { get; } = new()
    {
        Code = "de",
        ToPhone = "Aufs Handy",
        ToPhoneTitle = "Deine Favoriten aufs Handy",
        ToPhoneHelp = "Scanne diesen Code mit der Handykamera. Skywave öffnet sich im Browser und fügt deine Favoriten hinzu.",
        ToPhoneNote = "Von Hand hinzugefügte Sender und solche, die nur über http senden, laufen im Web nicht und werden weggelassen.",
        ToPhoneEmpty = "Speichere zuerst ein paar Favoriten.",
        CopyLink = "Link kopieren",
        LinkCopied = "Link kopiert",
        Done = "Fertig",
        AddStation = "Sender hinzufügen",
        AddStationTitle = "Einen Sender hinzufügen",
        AddStationHelp = "Füge den Link eines beliebigen Senders ein, auch wenn er nicht im Katalog ist. Er wird in deinen Favoriten gespeichert.",
        AddStationName = "Name",
        AddStationLink = "Stream-Link",
        AddStationWebsite = "Website (optional, für das Logo)",
        AddStationNeedName = "Gib dem Sender einen Namen.",
        AddStationBadLink = "Das sieht nicht wie ein gültiger Link aus. Er muss mit http:// oder https:// beginnen.",
        WelcomeTitle = "Willkommen bei Skywave",
        WelcomeSubtitle = "Sag uns, was dir gefällt, und wir wählen Sender für dich aus. Du kannst alles später ändern.",
        WelcomeCountry = "Dein Land",
        WelcomeGenres = "Genres, die du magst",
        WelcomeStart = "Los geht's",
        WelcomeSkip = "Überspringen",
        SearchNameHint = "Sendername",
        AnyCountry = "Alle Länder",
        AnyGenre = "Alle Genres",
        CountrySearchHint = "Land eingeben…",
        GenreSearchHint = "Genre eingeben…",
        SearchButton = "Suchen",
        EmptyHint = "Suche Sender nach Name, Land oder Genre.",
        Searching = "Suche…",
        NoResults = "Keine Sender gefunden.",
        OneResult = "1 Sender gefunden.",
        ManyResultsFormat = "{0} Sender gefunden.",
        CatalogError = "Der Senderkatalog ist nicht erreichbar. Prüfe deine Verbindung.",
        InvalidStationUrl = "Dieser Sender hat keine gültige Adresse.",
        NoStation = "Kein Sender",
        DoubleClickHint = "Doppelklicke auf einen Sender, um ihn zu hören",
        Connecting = "Verbinde…",
        PlaybackError = "Dieser Sender konnte nicht abgespielt werden",
        Stopped = "Gestoppt",
        Settings = "Einstellungen",
        Language = "Sprache",
        TabSearch = "Suche",
        TabFavorites = "Favoriten",
        TabRecent = "Zuletzt gehört",
        FavoritesEmpty = "Du hast noch keine Favoriten. Klicke auf das Herz neben einem Sender, um ihn hier zu speichern.",
        RecentEmpty = "Die Sender, die du hörst, erscheinen hier.",
        ClearHistory = "Verlauf löschen",
        FavoriteTip = "Zu Favoriten hinzufügen oder entfernen",
        ResumeHint = "Drücke Play, um weiterzuhören",
        ReconnectingFormat = "Verbindung verloren. Verbinde neu… (Versuch {0} von {1})",
        CloseToTray = "Beim Schließen des Fensters im Infobereich weiterspielen",
        TrayShow = "Skywave anzeigen",
        TrayPlay = "Abspielen",
        TrayStop = "Stoppen",
        TrayExit = "Beenden",
        TabSongs = "Songs",
        SongsEmpty = "Die Songs, die du hörst, erscheinen hier.",
        CopySong = "Song kopieren",
        SearchSong = "Anhören auf…",
        SearchYouTube = "Auf YouTube öffnen",
        SearchSpotify = "Auf Spotify öffnen",
        SongCopied = "Song kopiert",
        Equalizer = "Equalizer",
        EqualizerCustom = "Benutzerdefiniert",
        EqualizerToggle = "Equalizer verwenden",
        EqualizerReset = "Zurücksetzen",
        SectionVolumeLeveling = "Gleiche Lautstärke",
        SectionQuality = "Qualität",
        SectionMiniPlayer = "Mini-Player",
        MiniPlayerHelp = "Das Mausrad über dem Mini-Player ändert die Lautstärke.",
        MiniTopmost = "Über anderen Fenstern halten",
        MiniSizeLabel = "Größe",
        MiniSizeSmall = "Klein",
        MiniSizeNormal = "Normal",
        MiniSizeLarge = "Groß",
        MiniOpacityLabel = "Deckkraft",
        QualityBetter = "Bessere Qualität",
        PreviousFavorite = "Vorheriger Favorit",
        NextFavorite = "Nächster Favorit",
        QualityHelp = "Viele Sender sind mehrfach mit unterschiedlicher Qualität gelistet. Skywave kann die beste funktionierende Version abspielen.",
        QualityToggle = "Automatisch die beste Qualität wählen",
        QualityUpgradedFormat = "Bessere Qualität: {0} kbps",
        FavoriteRepairedFormat = "„{0}“ funktionierte nicht mehr und läuft jetzt über einen neuen Link",
        FavoritesRepairedFormat = "{0} Favoriten funktionierten nicht mehr und laufen jetzt über neue Links",
        VolumeLevelingHelp = "Manche Sender klingen viel lauter als andere. Skywave kann jeden lauter oder leiser stellen, damit alle ähnlich klingen.",
        VolumeLevelingToggle = "Lautstärke zwischen Sendern angleichen",
        EqualizerPresets =
        [
            "Neutral", "Klassik", "Club", "Dance", "Volle Bässe", "Volle Bässe und Höhen", "Volle Höhen", "Kopfhörer", "Großer Saal", "Live", "Party", "Pop", "Reggae", "Rock", "Ska", "Sanft", "Soft Rock", "Techno",
        ],
        MiniPlayer = "Mini-Player",
        OpenFullPlayer = "Skywave öffnen",
        SongNotifications = "Hinweis anzeigen, wenn der Song wechselt, während das Fenster ausgeblendet ist",
        NowPlayingHeader = "Läuft gerade",
        TabGeneral = "Allgemein",
        TabSound = "Klang",
        TabNotifications = "Hinweise",
        TabShortcuts = "Tastenkürzel",
        TabAbout = "Über",
        Cancel = "Abbrechen",
        Save = "Speichern",
        LanguageHelp = "Die Sprache der gesamten Oberfläche. Auch die Ländernamen folgen ihr.",
        SectionTheme = "Design",
        SectionVisualizer = "Visualizer",
        VisualizerHelp = "Wie die Musik im Player, im Mini-Player und im Ambient-Modus dargestellt wird.",
        VisualizerBars = "Balken",
        VisualizerMirror = "Spiegel",
        VisualizerWave = "Welle",
        VisualizerLed = "LED",
        VisualizerDots = "Punkte",
        ThemeHelp = "Die Farben von Skywave. Jede ist sofort zu sehen; Speichern behält sie.",
        SectionTray = "Infobereich",
        TrayHelp = "Skywave behält ein Symbol im Infobereich, um es bei geschlossenem Fenster zu steuern.",
        EqualizerHelp = "Starte mit einer Voreinstellung oder bewege die Regler selbst. Jede Änderung ist sofort zu hören.",
        SectionSongs = "Neuer Song",
        SongNotificationsHelp = "Eine kleine Karte in der Bildschirmecke kündigt jeden neuen Song an.",
        ShortcutsIntro = "Die Tastenkürzel funktionieren, wenn das Skywave-Fenster aktiv ist. Medientasten funktionieren überall.",
        AboutDescription = "Internetradio für deinen Desktop. Tausende Sender aus aller Welt, nur einen Doppelklick entfernt.",
        VersionFormat = "Version {0}",
        OpenGitHub = "Auf GitHub ansehen",
        SupportKofi = "Auf Ko-fi unterstützen",
        AboutCredits = "Sender von Radio Browser · Audio mit LibVLC · Oberfläche mit Avalonia",
        SectionUpdates = "Updates",
        CheckUpdates = "Nach Updates suchen",
        CheckingUpdates = "Suche nach Updates…",
        UpToDate = "Du hast die neueste Version.",
        UpdateAvailableFormat = "Skywave {0} ist verfügbar.",
        UpdateInstallFormat = "Auf {0} aktualisieren",
        UpdateDownloadFormat = "{0} herunterladen",
        UpdateDownloadingFormat = "Update wird heruntergeladen… {0} %",
        UpdateInstalling = "Update wird installiert. Skywave öffnet sich danach von selbst.",
        UpdateCancelled = "Update abgebrochen.",
        UpdateFailedFormat = "Aktualisierung fehlgeschlagen: {0}",
        SearchSubtitle = "Finde Sender aus aller Welt",
        FavoritesSubtitle = "Deine Lieblingssender, nur einen Klick entfernt",
        RecentSubtitle = "Was du zuletzt gehört hast",
        SongsSubtitle = "Alle Songs, die du gehört hast",
        TabDiscord = "Discord",
        TabNowPlaying = "Läuft gerade",
        TabDiscover = "Entdecken",
        AmbientMode = "Ambient-Modus",
        AmbientExit = "Beenden (Esc)",
        DiscoverSubtitle = "Für dich ausgewählte Sender",
        DiscoverBecauseFormat = "Weil du {0} magst",
        DiscoverPopularFormat = "Beliebt in {0}",
        DiscoverTrending = "Gerade angesagt",
        DiscoverSurprise = "Überrasch mich",
        DiscoverShuffle = "Andere",
        DiscoverRefresh = "Aktualisieren",
        DiscoverLoading = "Suche Sender für dich…",
        DiscoverError = "Die Empfehlungen konnten nicht geladen werden. Prüfe deine Verbindung und versuche es erneut.",
        ScrollLeft = "Zurück",
        ScrollRight = "Weiter",
        NowPlayingEmpty = "Noch läuft nichts",
        NowPlayingEmptyHint = "Wähle einen Sender, um loszulegen.",
        BrowseStations = "Sender durchsuchen",
        DiscordToggle = "In meinem Discord-Profil zeigen, was ich höre",
        DiscordHelp = "Dein Profil zeigt \"Hört Skywave\" mit Sender, Song und Logo. Discord muss auf diesem Computer geöffnet sein.",
        Shortcuts = "Tastenkürzel",
        ShortcutsHelp = "Leertaste · Abspielen / Stoppen\nStrg+F · Suchen\nStrg+D · Aktuellen Sender als Favorit\nStrg+1…6 · Bereich wechseln\nStrg+↑ / Strg+↓ · Lautstärke\nStrg+Umschalt+C · Song kopieren\nMedientasten · Abspielen / Stoppen, nächster / vorheriger Favorit",
    };

    public static IReadOnlyList<UiText> All { get; } = [English, Spanish, French, Portuguese, German];

    // With no saved choice, follow the system language when Skywave has it.
    public static UiText FromCode(string? code) =>
        All.FirstOrDefault(t => string.Equals(t.Code, code, StringComparison.OrdinalIgnoreCase))
        ?? All.FirstOrDefault(t => t.Code == System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName)
        ?? English;
}
