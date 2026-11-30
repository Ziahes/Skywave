using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Skywave.Localization;
using Skywave.Models;
using Skywave.Services;
using Skywave.Services.Recognition;
using Skywave.Themes;
using Skywave.Views;

namespace Skywave.ViewModels;

public partial class MainWindowViewModel : ObservableObject, IDisposable, ISpectrumSource
{
    public const int NowPlayingTab = 0;
    public const int DiscoverTab = 1;
    public const int SearchTab = 2;
    public const int FavoritesTab = 3;
    public const int RecentTab = 4;
    public const int SongsTab = 5;
    private const int MaxSongs = 100;
    private const int MaxRecentStations = 30;
    private static readonly TimeSpan[] ReconnectDelays =
    [
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(4),
        TimeSpan.FromSeconds(8),
        TimeSpan.FromSeconds(15),
        TimeSpan.FromSeconds(30),
    ];

    private enum SearchStatus
    {
        None,
        Searching,
        Results,
        Error,
        InvalidStationUrl,
    }

    private readonly RadioBrowserClient _client = new();
    private readonly AudioPlayer _player = new();
    private readonly ShazamClient _shazam = new();
    private CancellationTokenSource? _recognitionCts;

    // Song recognition timing: wait for enough audio, then check again while the station plays.
    // The first try uses a shorter piece of audio so the song shows up soon after pressing play.
    private const int FirstRecognitionSeconds = 6;
    private const int RecognitionSeconds = 10;
    private static readonly TimeSpan FirstRecognitionDelay = TimeSpan.FromSeconds(7);
    // When the song's length is known, the next check comes right after it should end,
    // but never later than this, in case the station cuts the song short.
    private static readonly TimeSpan MaxAfterMatchDelay = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan MinAfterMatchDelay = TimeSpan.FromSeconds(8);
    private static readonly TimeSpan SongEndMargin = TimeSpan.FromSeconds(4);
    private static readonly TimeSpan UnknownLengthDelay = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan AfterNoMatchDelay = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan AfterErrorDelay = TimeSpan.FromSeconds(60);
    private CancellationTokenSource? _searchCts;
    private SearchStatus _searchStatus;
    private int _resultCount;
    private bool _hasPlayedThisSession;
    private bool _suppressAutoSearch;
    private bool _wantsPlayback;
    private bool _isReconnecting;
    private int _reconnectAttempts;
    private DateTime? _lastPlayingAt;
    private IDisposable? _reconnectTimer;

    // Stream actually playing for the current station (it can be a better quality version of it),
    // and the original to go back to if that better version fails before it starts.
    private string? _playingUrl;
    private Station? _playingVersion;
    private string? _qualityFallbackUrl;
    private int _playRequest;
    private IDisposable? _toastTimer;
    private List<CountryInfo> _countryData = [];
    private List<TagInfo> _tagData = [];

    [ObservableProperty] private UiText _text = UiText.English;
    [ObservableProperty] private int _languageIndex;
    [ObservableProperty] private int _selectedTab = SearchTab;
    [ObservableProperty] private string _searchName = "";
    [ObservableProperty] private FilterOption? _selectedCountry;
    [ObservableProperty] private FilterOption? _selectedGenre;
    [ObservableProperty] private bool _isSearching;
    [ObservableProperty] private Station? _selectedStation;
    [ObservableProperty] private Station? _currentStation;
    [ObservableProperty] private PlaybackState _playbackState = PlaybackState.Stopped;
    [ObservableProperty] private double _volume = 70;
    [ObservableProperty] private string? _nowPlaying;
    [ObservableProperty] private bool _closeToTray = true;

    // Mini player look
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MiniWidth), nameof(MiniHeight))]
    private int _miniSize = 1;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MiniOpacityValue))]
    private int _miniOpacity = 100;
    [ObservableProperty] private bool _miniTopmost = true;
    [ObservableProperty] private int _editMiniSize;
    [ObservableProperty] private int _editMiniOpacity;
    [ObservableProperty] private bool _editMiniTopmost;

    private static readonly double[] MiniScales = [0.8, 1.0, 1.25];
    private double MiniScale => MiniScales[Math.Clamp(MiniSize, 0, MiniScales.Length - 1)];
    public double MiniWidth => 400 * MiniScale;
    public double MiniHeight => 150 * MiniScale;
    public double MiniOpacityValue => Math.Clamp(MiniOpacity, 40, 100) / 100.0;

    public IReadOnlyList<string> MiniSizeNames => [Text.MiniSizeSmall, Text.MiniSizeNormal, Text.MiniSizeLarge];
    [ObservableProperty] private string? _toast;
    [ObservableProperty] private bool _showSongNotifications = true;

    // Settings panel: changes are edited on copies and applied only when saved, like in Golem.
    [ObservableProperty] private bool _isSettingsOpen;
    [ObservableProperty] private int _settingsTabIndex;
    [ObservableProperty] private int _editLanguageIndex;
    [ObservableProperty] private int _editEqualizerPreset;
    [ObservableProperty] private bool _editEqualizerEnabled;
    [ObservableProperty] private bool _editVolumeLeveling;
    [ObservableProperty] private bool _editBestQuality;
    private bool _bestQuality = true;
    private DateTime? _favoritesCheckedAt;
    [ObservableProperty] private bool _editCloseToTray;
    [ObservableProperty] private bool _editShowSongNotifications;
    [ObservableProperty] private bool _editDiscordPresence;
    [ObservableProperty] private bool _discordPresence = true;

    // Saved sound settings. While the settings panel is open, edits are heard straight away and
    // Cancel goes back to these.
    private bool _equalizerEnabled;
    private float[] _equalizerBands = [];
    private int _equalizerPreset = -1;
    private bool _volumeLeveling = true;
    private bool _loadingEqualizer;
    private int _lastEditEqualizerPreset;

    public MainWindowViewModel()
    {
        var settings = SettingsStore.Load();
        Text = UiText.FromCode(settings.Language);
        LanguageIndex = IndexOf(Text);
        ApplyCulture();
        ThemeManager.SetLanguage(Text.Code);
        _themeId = ThemeManager.Find(settings.Theme).Id;
        ThemeManager.Apply(_themeId);
        _visualizerStyle = Enum.TryParse<VisualizerStyle>(settings.VisualizerStyle, out var style) ? style : VisualizerStyle.Bars;
        Visualizer.GlobalStyle = _visualizerStyle;
        RebuildVisualizerOptions();
        RebuildFilterOptions();
        Volume = Math.Clamp(settings.Volume, 0, 100);
        CloseToTray = settings.CloseToTray;
        MiniTopmost = settings.MiniPlayerTopmost;
        MiniSize = Math.Clamp(settings.MiniPlayerSize, 0, 2);
        MiniOpacity = Math.Clamp(settings.MiniPlayerOpacity, 40, 100);
        ShowSongNotifications = settings.ShowSongNotifications;
        DiscordPresence = settings.DiscordPresence;
        MiniPlayerX = settings.MiniPlayerX;
        MiniPlayerY = settings.MiniPlayerY;
        LoadSoundSettings(settings);
        _player.Volume = (int)Math.Round(Volume);

        LoadLibrary();

        // Welcome screen: only for a real first start, not for people updating with a library already.
        _onboardingDone = settings.OnboardingDone || Favorites.Count > 0 || Recent.Count > 0;
        _preferredCountry = settings.PreferredCountry;
        _preferredGenres = settings.PreferredGenres ?? [];
        IsOnboarding = !_onboardingDone;
        GenreChoices = WelcomeGenres.Select(g => new GenreChoice(g)).ToList();

        var savedStations = Favorites.Concat(Recent).ToList();
        if (CurrentStation is not null)
            savedStations.Add(CurrentStation);
        LogoLoader.LoadFor(savedStations);
        LoadPlatformIcons();

        Stations.CollectionChanged += (_, _) => OnListChanged();
        Favorites.CollectionChanged += (_, _) => OnListChanged();
        Recent.CollectionChanged += (_, _) => OnListChanged();
        Songs.CollectionChanged += (_, _) => OnListChanged();

        _player.StateChanged += (_, state) => Dispatcher.UIThread.Post(() => PlaybackState = state);

        // Start with the most popular stations so the window is never empty.
        SearchCommand.Execute(null);
        _ = LoadFiltersAsync();
        _ = CheckFavoritesLaterAsync();
    }

    public ObservableCollection<FilterOption> Countries { get; } = [];

    public ObservableCollection<FilterOption> Genres { get; } = [];

    public ObservableCollection<Station> Stations { get; } = [];

    public ObservableCollection<Station> Favorites { get; } = [];

    public ObservableCollection<Station> Recent { get; } = [];

    public IReadOnlyList<string> LanguageNames { get; } = ["English", "Español", "Français", "Português", "Deutsch"];

    public ObservableCollection<Station> VisibleStations => SelectedTab switch
    {
        FavoritesTab => Favorites,
        RecentTab => Recent,
        _ => Stations,
    };

    public ObservableCollection<SongEntry> Songs { get; } = [];

    /// <summary>Raised when a new song starts, after it is added to the song history.</summary>
    public event EventHandler<SongEntry>? SongStarted;

    /// <summary>Raised when the user asks for the mini player.</summary>
    public event EventHandler? MiniPlayerRequested;

    /// <summary>Raised when the user asks to go back to the full window.</summary>
    public event EventHandler? MainWindowRequested;

    /// <summary>Last mini player position, kept between sessions.</summary>
    public int? MiniPlayerX { get; set; }
    public int? MiniPlayerY { get; set; }

    /// <summary>"Custom" followed by the equalizer presets in the interface language.</summary>
    public IReadOnlyList<string> EqualizerNames =>
    [
        Text.EqualizerCustom,
        .. Text.EqualizerPresets.Count == _player.EqualizerPresetNames.Count
            ? Text.EqualizerPresets
            : _player.EqualizerPresetNames,
    ];

    /// <summary>Copies text to the clipboard. Set by the app, which owns the window.</summary>
    public Func<string, Task>? CopyText { get; set; }

    public bool IsSearchTab => SelectedTab == SearchTab;

    public string PageTitle => SelectedTab switch
    {
        NowPlayingTab => Text.TabNowPlaying,
        DiscoverTab => Text.TabDiscover,
        FavoritesTab => Text.TabFavorites,
        RecentTab => Text.TabRecent,
        SongsTab => Text.TabSongs,
        _ => Text.TabSearch,
    };

    public string PageSubtitle => SelectedTab switch
    {
        DiscoverTab => Text.DiscoverSubtitle,
        FavoritesTab => Text.FavoritesSubtitle,
        RecentTab => Text.RecentSubtitle,
        SongsTab => Text.SongsSubtitle,
        _ => Text.SearchSubtitle,
    };

    public string VersionText => string.Format(
        CultureInfo.CurrentCulture,
        Text.VersionFormat,
        typeof(MainWindowViewModel).Assembly.GetName().Version?.ToString(3) ?? "");

    public bool IsSongsTab => SelectedTab == SongsTab;

    public bool IsStationsTab => SelectedTab is SearchTab or FavoritesTab or RecentTab;

    public bool IsNowPlayingTab => SelectedTab == NowPlayingTab;

    public bool IsDiscoverTab => SelectedTab == DiscoverTab;

    public bool IsFavoritesTab => SelectedTab == FavoritesTab;

    public bool ShowPageHeader => SelectedTab != NowPlayingTab;

    public bool HasToast => !string.IsNullOrEmpty(Toast);

    public bool HasItems => IsNowPlayingTab || IsDiscoverTab || (IsSongsTab ? Songs.Count > 0 : VisibleStations.Count > 0);

    public bool ShowClearHistory => (SelectedTab == RecentTab && Recent.Count > 0) || (SelectedTab == SongsTab && Songs.Count > 0);

    public string EmptyHintText => SelectedTab switch
    {
        FavoritesTab => Text.FavoritesEmpty,
        RecentTab => Text.RecentEmpty,
        SongsTab => Text.SongsEmpty,
        _ => Text.EmptyHint,
    };

    public bool IsPlaying => _isReconnecting || PlaybackState is PlaybackState.Playing or PlaybackState.Connecting;

    public bool HasNowPlaying => !string.IsNullOrEmpty(NowPlaying);

    public bool HasCurrentStation => CurrentStation is not null;

    public bool IsCurrentFavorite => CurrentStation?.IsFavorite == true;

    public string CurrentStationName => CurrentStation?.DisplayName ?? Text.NoStation;

    public string StatusText => _searchStatus switch
    {
        SearchStatus.Searching => Text.Searching,
        SearchStatus.Results when _resultCount == 0 => Text.NoResults,
        SearchStatus.Results when _resultCount == 1 => Text.OneResult,
        SearchStatus.Results => string.Format(CultureInfo.CurrentCulture, Text.ManyResultsFormat, _resultCount),
        SearchStatus.Error => Text.CatalogError,
        SearchStatus.InvalidStationUrl => Text.InvalidStationUrl,
        _ => "",
    };

    public string PlaybackLabel => PlaybackState switch
    {
        _ when _isReconnecting && PlaybackState != PlaybackState.Connecting => string.Format(
            CultureInfo.CurrentCulture, Text.ReconnectingFormat, _reconnectAttempts, ReconnectDelays.Length),
        PlaybackState.Connecting => Text.Connecting,
        PlaybackState.Playing => "",
        PlaybackState.Error => Text.PlaybackError,
        _ when CurrentStation is null => Text.DoubleClickHint,
        _ when !_hasPlayedThisSession => Text.ResumeHint,
        _ => Text.Stopped,
    };

    public bool HasPlaybackLabel => !string.IsNullOrEmpty(PlaybackLabel);

    /// <summary>The mini player shows the state line only while no song is known.</summary>
    public bool ShowMiniPlaybackLabel => HasPlaybackLabel && !HasNowPlaying;

    partial void OnSelectedTabChanged(int value)
    {
        OnPropertyChanged(nameof(VisibleStations));
        OnPropertyChanged(nameof(IsSearchTab));
        OnPropertyChanged(nameof(IsSongsTab));
        OnPropertyChanged(nameof(IsNowPlayingTab));
        OnPropertyChanged(nameof(IsDiscoverTab));
        OnPropertyChanged(nameof(IsFavoritesTab));
        if (value == DiscoverTab && DiscoverSections.Count == 0 && !IsDiscoverLoading)
            LoadDiscoverCommand.Execute(null);
        OnPropertyChanged(nameof(ShowPageHeader));
        OnPropertyChanged(nameof(IsStationsTab));
        OnPropertyChanged(nameof(EmptyHintText));
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(PageSubtitle));
        OnListChanged();
    }

    partial void OnLanguageIndexChanged(int value)
    {
        if (value >= 0 && value < UiText.All.Count)
            Text = UiText.All[value];
    }

    // ── Sound: equalizer and volume levelling ─────────────────────────────

    public ObservableCollection<EqualizerBand> EqualizerBands { get; } = [];

    private void LoadSoundSettings(AppSettings settings)
    {
        foreach (var frequency in _player.EqualizerFrequencies)
            EqualizerBands.Add(new EqualizerBand(FrequencyLabel(frequency), OnEqualizerBandChanged));

        var count = _player.EqualizerFrequencies.Count;
        if (settings.EqualizerBands is { } bands && bands.Length == count)
        {
            _equalizerBands = bands;
            _equalizerEnabled = settings.EqualizerEnabled ?? false;
            _equalizerPreset = settings.EqualizerPreset;
        }
        else
        {
            // Settings from before the custom equalizer: the chosen preset becomes the starting point.
            _equalizerPreset = settings.EqualizerPreset;
            _equalizerEnabled = settings.EqualizerPreset >= 0;
            _equalizerBands = _player.GetPresetBands(settings.EqualizerPreset);
        }

        _volumeLeveling = settings.VolumeLeveling;
        _bestQuality = settings.BestQuality;
        _favoritesCheckedAt = settings.FavoritesCheckedAt;
        ApplySavedSound();
    }

    private void ApplySavedSound()
    {
        _player.SetEqualizer(_equalizerEnabled, _equalizerBands);
        _player.VolumeLeveling = _volumeLeveling;
    }

    private static string FrequencyLabel(float hz) =>
        hz >= 1000 ? $"{hz / 1000:0.#}K" : $"{hz:0}";

    private float[] EditedBands() => EqualizerBands.Select(b => (float)b.Gain).ToArray();

    private void ShowBands(float[] bands)
    {
        _loadingEqualizer = true;
        for (var i = 0; i < EqualizerBands.Count && i < bands.Length; i++)
            EqualizerBands[i].Gain = Math.Round(bands[i]);
        _loadingEqualizer = false;
    }

    private void PreviewEqualizer()
    {
        if (IsSettingsOpen)
            _player.SetEqualizer(EditEqualizerEnabled, EditedBands());
    }

    private void OnEqualizerBandChanged(EqualizerBand band)
    {
        if (_loadingEqualizer)
            return;

        // Moving a slider by hand turns the preset into a custom setting and switches the equalizer on.
        _loadingEqualizer = true;
        EditEqualizerPreset = 0;
        _loadingEqualizer = false;
        EditEqualizerEnabled = true;
        PreviewEqualizer();
    }

    partial void OnEditEqualizerPresetChanged(int value)
    {
        // Swapping the preset names on a language change can clear the selection for a moment.
        if (value < 0)
        {
            Dispatcher.UIThread.Post(() => EditEqualizerPreset = _lastEditEqualizerPreset);
            return;
        }

        _lastEditEqualizerPreset = value;
        if (_loadingEqualizer || value == 0)
            return;

        ShowBands(_player.GetPresetBands(value - 1));
        EditEqualizerEnabled = true;
        PreviewEqualizer();
    }

    partial void OnEditEqualizerEnabledChanged(bool value) => PreviewEqualizer();

    partial void OnEditVolumeLevelingChanged(bool value)
    {
        if (IsSettingsOpen)
            _player.VolumeLeveling = value;
    }

    [RelayCommand]
    private void ResetEqualizer()
    {
        ShowBands(new float[EqualizerBands.Count]);
        _loadingEqualizer = true;
        EditEqualizerPreset = 0;
        _loadingEqualizer = false;
        PreviewEqualizer();
    }

    [RelayCommand]
    private void OpenSettings()
    {
        EditLanguageIndex = LanguageIndex;
        _loadingEqualizer = true;
        EditEqualizerEnabled = _equalizerEnabled;
        EditEqualizerPreset = Math.Clamp(_equalizerPreset + 1, 0, _player.EqualizerPresetNames.Count);
        EditVolumeLeveling = _volumeLeveling;
        EditBestQuality = _bestQuality;
        _loadingEqualizer = false;
        ShowBands(_equalizerBands);
        EditCloseToTray = CloseToTray;
        EditMiniTopmost = MiniTopmost;
        EditMiniSize = MiniSize;
        EditMiniOpacity = MiniOpacity;
        EditShowSongNotifications = ShowSongNotifications;
        EditDiscordPresence = DiscordPresence;
        EditTheme = ThemeManager.Find(_themeId);
        EditVisualizer = VisualizerOptions.FirstOrDefault(o => o.Style == _visualizerStyle);
        SettingsTabIndex = 0;
        IsSettingsOpen = true;
    }

    [RelayCommand]
    private void CancelSettings()
    {
        IsSettingsOpen = false;
        // Undo the previews of a theme or a sound that were not saved.
        ThemeManager.Apply(_themeId);
        Visualizer.GlobalStyle = _visualizerStyle;
        ApplySavedSound();
    }

    // ───────────────────────── Visualizer style ─────────────────────────

    private VisualizerStyle _visualizerStyle = VisualizerStyle.Bars;

    [ObservableProperty]
    private IReadOnlyList<VisualizerOption> _visualizerOptions = [];

    [ObservableProperty]
    private VisualizerOption? _editVisualizer;

    // Picking a style in the settings shows it straight away on every visualizer.
    partial void OnEditVisualizerChanged(VisualizerOption? value)
    {
        if (value is not null && IsSettingsOpen)
            Visualizer.GlobalStyle = value.Style;
    }

    private void RebuildVisualizerOptions()
    {
        var selected = EditVisualizer?.Style ?? _visualizerStyle;
        VisualizerOptions =
        [
            new(VisualizerStyle.Bars, Text.VisualizerBars),
            new(VisualizerStyle.Mirror, Text.VisualizerMirror),
            new(VisualizerStyle.Wave, Text.VisualizerWave),
            new(VisualizerStyle.Led, Text.VisualizerLed),
            new(VisualizerStyle.Dots, Text.VisualizerDots),
        ];
        EditVisualizer = VisualizerOptions.FirstOrDefault(o => o.Style == selected);
    }

    // ───────────────────────── Themes ─────────────────────────

    private string _themeId = ThemeManager.DefaultId;

    public IReadOnlyList<SkywaveTheme> Themes => ThemeManager.Themes;

    [ObservableProperty]
    private SkywaveTheme? _editTheme;

    // Picking a theme in the settings shows it straight away.
    partial void OnEditThemeChanged(SkywaveTheme? value)
    {
        if (value is not null && IsSettingsOpen)
            ThemeManager.Apply(value.Id);
    }

    [RelayCommand]
    private void SaveSettings()
    {
        CloseToTray = EditCloseToTray;
        MiniTopmost = EditMiniTopmost;
        MiniSize = Math.Clamp(EditMiniSize, 0, 2);
        MiniOpacity = EditMiniOpacity;
        ShowSongNotifications = EditShowSongNotifications;
        DiscordPresence = EditDiscordPresence;
        LanguageIndex = EditLanguageIndex;
        _themeId = EditTheme?.Id ?? ThemeManager.DefaultId;
        ThemeManager.Apply(_themeId);
        _visualizerStyle = EditVisualizer?.Style ?? VisualizerStyle.Bars;
        Visualizer.GlobalStyle = _visualizerStyle;
        _equalizerEnabled = EditEqualizerEnabled;
        _equalizerBands = EditedBands();
        _equalizerPreset = EditEqualizerPreset - 1;
        _volumeLeveling = EditVolumeLeveling;
        _bestQuality = EditBestQuality;
        ApplySavedSound();

        SaveSettingsToDisk();
        IsSettingsOpen = false;
    }

    [RelayCommand]
    private void OpenGitHub() => OpenUrl("https://github.com/Ziahes/Skywave");

    [RelayCommand]
    private void OpenKofi() => OpenUrl("https://ko-fi.com/ziahes");

    // ───────────────────────── Updates ─────────────────────────

    private static readonly HttpClient UpdateHttp = new() { Timeout = Timeout.InfiniteTimeSpan };

    public static Version CurrentVersion { get; } =
        typeof(MainWindowViewModel).Assembly.GetName().Version ?? new Version(0, 0, 0);

    private readonly InstallKind _installKind = AppUpdater.DetectInstallKind();
    private CancellationTokenSource? _updateCts;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CheckUpdatesCommand))]
    private bool _isCheckingUpdates;

    [ObservableProperty]
    private string? _updateStatus;

    [ObservableProperty]
    private UpdateInfo? _availableUpdate;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CheckUpdatesCommand))]
    private bool _isDownloadingUpdate;

    [ObservableProperty]
    private double _updateProgress;

    public bool HasUpdateStatus => !string.IsNullOrEmpty(UpdateStatus);

    public bool HasUpdate => AvailableUpdate is { IsNewer: true } && !IsDownloadingUpdate;

    /// <summary>Skywave can update itself; otherwise the button opens the release page.</summary>
    private bool CanSelfUpdate => AvailableUpdate is { } update && AppUpdater.AssetFor(update, _installKind) is not null;

    public string UpdateButtonText => AvailableUpdate is null
        ? string.Empty
        : string.Format(CultureInfo.CurrentCulture,
            CanSelfUpdate ? Text.UpdateInstallFormat : Text.UpdateDownloadFormat, AvailableUpdate.LatestTag);

    /// <summary>The update is ready: the app must start it and close.</summary>
    public event Action<Action>? UpdateReadyToInstall;

    partial void OnUpdateStatusChanged(string? value) => OnPropertyChanged(nameof(HasUpdateStatus));

    partial void OnAvailableUpdateChanged(UpdateInfo? value)
    {
        OnPropertyChanged(nameof(HasUpdate));
        OnPropertyChanged(nameof(UpdateButtonText));
    }

    partial void OnIsDownloadingUpdateChanged(bool value) => OnPropertyChanged(nameof(HasUpdate));

    private bool CanCheckUpdates() => !IsCheckingUpdates && !IsDownloadingUpdate;

    [RelayCommand(CanExecute = nameof(CanCheckUpdates))]
    private async Task CheckUpdatesAsync()
    {
        IsCheckingUpdates = true;
        AvailableUpdate = null;
        UpdateStatus = Text.CheckingUpdates;

        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var update = await UpdateChecker.CheckAsync(UpdateHttp, CurrentVersion, timeout.Token);
            AvailableUpdate = update;
            UpdateStatus = update.IsNewer
                ? string.Format(CultureInfo.CurrentCulture, Text.UpdateAvailableFormat, update.LatestTag)
                : Text.UpToDate;
        }
        catch (Exception ex)
        {
            UpdateStatus = string.Format(CultureInfo.CurrentCulture, Text.UpdateFailedFormat,
                ex is OperationCanceledException ? "timeout" : ex.Message);
        }
        finally
        {
            IsCheckingUpdates = false;
        }
    }

    [RelayCommand]
    private async Task OpenUpdateAsync()
    {
        if (AvailableUpdate is not { } update)
            return;

        var asset = AppUpdater.AssetFor(update, _installKind);
        if (asset is null)
        {
            // No automatic update possible here: open the release page.
            OpenUrl(update.ReleaseUrl);
            return;
        }

        IsDownloadingUpdate = true;
        UpdateProgress = 0;
        UpdateStatus = string.Format(CultureInfo.CurrentCulture, Text.UpdateDownloadingFormat, 0);
        var cts = new CancellationTokenSource();
        _updateCts = cts;

        try
        {
            var destination = AppUpdater.DownloadPathFor(asset);
            var progress = new Progress<double>(value =>
            {
                UpdateProgress = value * 100;
                UpdateStatus = string.Format(CultureInfo.CurrentCulture, Text.UpdateDownloadingFormat, (int)(value * 100));
            });
            await AppUpdater.DownloadAsync(UpdateHttp, asset, destination, progress, cts.Token);

            UpdateStatus = Text.UpdateInstalling;
            var kind = _installKind;
            UpdateReadyToInstall?.Invoke(() => AppUpdater.Launch(destination, kind));
        }
        catch (OperationCanceledException)
        {
            UpdateStatus = Text.UpdateCancelled;
        }
        catch (Exception ex)
        {
            UpdateStatus = string.Format(CultureInfo.CurrentCulture, Text.UpdateFailedFormat, ex.Message);
        }
        finally
        {
            IsDownloadingUpdate = false;
            _updateCts = null;
            cts.Dispose();
        }
    }

    [RelayCommand]
    private void CancelUpdate() => _updateCts?.Cancel();

    private void SaveSettingsToDisk() => SettingsStore.Save(new AppSettings
    {
        Volume = Volume,
        Language = Text.Code,
        CloseToTray = CloseToTray,
        OnboardingDone = _onboardingDone,
        PreferredCountry = _preferredCountry,
        PreferredGenres = _preferredGenres,
        MiniPlayerTopmost = MiniTopmost,
        MiniPlayerSize = MiniSize,
        MiniPlayerOpacity = MiniOpacity,
        ShowSongNotifications = ShowSongNotifications,
        DiscordPresence = DiscordPresence,
        Theme = _themeId,
        VisualizerStyle = _visualizerStyle.ToString(),
        EqualizerPreset = _equalizerPreset,
        EqualizerEnabled = _equalizerEnabled,
        EqualizerBands = _equalizerBands,
        VolumeLeveling = _volumeLeveling,
        BestQuality = _bestQuality,
        FavoritesCheckedAt = _favoritesCheckedAt,
        MiniPlayerX = MiniPlayerX,
        MiniPlayerY = MiniPlayerY,
    });

    [RelayCommand]
    private void OpenMiniPlayer() => MiniPlayerRequested?.Invoke(this, EventArgs.Empty);

    /// <summary>Asks the app to show the full-screen ambient mode.</summary>
    public event EventHandler? AmbientRequested;

    [RelayCommand]
    private void OpenAmbient() => AmbientRequested?.Invoke(this, EventArgs.Empty);

    [RelayCommand]
    private void OpenMainWindow() => MainWindowRequested?.Invoke(this, EventArgs.Empty);

    partial void OnTextChanged(UiText value)
    {
        OnPropertyChanged(nameof(EqualizerNames));
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(PageSubtitle));
        OnPropertyChanged(nameof(VersionText));
        OnPropertyChanged(nameof(UpdateButtonText));
        OnPropertyChanged(nameof(QualityText));
        OnPropertyChanged(nameof(MiniSizeNames));
        foreach (var section in DiscoverSections)
            section.Title = DiscoverTitle(section);
        OnPropertyChanged(nameof(DiscoverStatus));
        ThemeManager.SetLanguage(value.Code);
        RebuildVisualizerOptions();
        ApplyCulture();
        RebuildFilterOptions();
        OnPropertyChanged(nameof(StatusText));
        OnPropertyChanged(nameof(PlaybackLabel));
        OnPropertyChanged(nameof(HasPlaybackLabel));
        OnPropertyChanged(nameof(ShowMiniPlaybackLabel));
        OnPropertyChanged(nameof(CurrentStationName));
        OnPropertyChanged(nameof(EmptyHintText));
    }

    partial void OnSelectedCountryChanged(FilterOption? value)
    {
        if (!_suppressAutoSearch && value is not null)
            SearchCommand.Execute(null);
    }

    partial void OnSelectedGenreChanged(FilterOption? value)
    {
        if (!_suppressAutoSearch && value is not null)
            SearchCommand.Execute(null);
    }

    // ── Song cover ─────────────────────────────────────────────────────────

    private string? _songCoverUrl;

    /// <summary>Album cover of the recognized song, shown on the Now Playing page.</summary>
    [ObservableProperty]
    private Bitmap? _songCover;

    public bool HasSongCover => SongCover is not null;

    partial void OnSongCoverChanged(Bitmap? value) => OnPropertyChanged(nameof(HasSongCover));

    private async void ShowSongCover(string? url)
    {
        if (url == _songCoverUrl)
            return;

        _songCoverUrl = url;
        if (url is null)
        {
            SongCover = null;
            return;
        }

        var cover = await LogoLoader.LoadCoverAsync(url);

        // Only if the song did not change while the cover was downloading.
        if (url == _songCoverUrl)
            SongCover = cover;
    }

    partial void OnNowPlayingChanged(string? value)
    {
        OnPropertyChanged(nameof(HasNowPlaying));
        if (string.IsNullOrEmpty(value))
        {
            _songAppleId = null;
            ShowSongCover(null);
        }
        OnPropertyChanged(nameof(ShowMiniPlaybackLabel));

        if (string.IsNullOrEmpty(value) || CurrentStation is not { } station)
            return;

        if (Songs.Count > 0 && Songs[0].Title == value && Songs[0].StationName == station.DisplayName)
            return;

        var song = new SongEntry
        {
            Title = value,
            StationName = station.DisplayName,
            PlayedAt = DateTime.UtcNow,
            AppleId = _songAppleId,
        };
        Songs.Insert(0, song);
        while (Songs.Count > MaxSongs)
            Songs.RemoveAt(Songs.Count - 1);

        SaveLibrary();
        SongStarted?.Invoke(this, song);
    }

    partial void OnToastChanged(string? value) => OnPropertyChanged(nameof(HasToast));

    private void ShowToast(string message, double seconds = 2)
    {
        _toastTimer?.Dispose();
        Toast = message;
        _toastTimer = DispatcherTimer.RunOnce(() => Toast = null, TimeSpan.FromSeconds(seconds));
    }

    private static void OpenUrl(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            // No browser available; nothing useful to do.
        }
    }

    public void SelectTab(int index)
    {
        if (index is >= NowPlayingTab and <= SongsTab)
            SelectedTab = index;
    }

    public bool GetSpectrum(Span<float> bars) => _player.GetSpectrum(bars);

    public void ChangeVolume(int delta) => Volume = Math.Clamp(Volume + delta, 0, 100);

    public void HandleMediaKey(MediaKey key)
    {
        switch (key)
        {
            case MediaKey.PlayPause:
                TogglePlayback();
                break;
            case MediaKey.Stop when IsPlaying:
                StopPlayback();
                break;
            case MediaKey.Next:
                PlayAdjacentFavorite(1);
                break;
            case MediaKey.Previous:
                PlayAdjacentFavorite(-1);
                break;
        }
    }

    [RelayCommand]
    private void PreviousFavorite() => PlayAdjacentFavorite(-1);

    [RelayCommand]
    private void NextFavorite() => PlayAdjacentFavorite(1);

    private void PlayAdjacentFavorite(int direction)
    {
        if (Favorites.Count == 0)
            return;

        var index = -1;
        for (var i = 0; i < Favorites.Count; i++)
        {
            if (Favorites[i].StationUuid == CurrentStation?.StationUuid)
            {
                index = i;
                break;
            }
        }

        var next = index < 0 ? 0 : (index + direction + Favorites.Count) % Favorites.Count;
        StartPlayback(Favorites[next]);
    }

    [RelayCommand]
    private async Task CopySongAsync(string? title)
    {
        if (string.IsNullOrWhiteSpace(title) || CopyText is null)
            return;

        await CopyText(title);
        ShowToast(Text.SongCopied);
    }

    // ── Opening songs on music platforms ──────────────────────────────────

    /// <summary>Apple Music id of the song playing now, when Shazam gave one.</summary>
    private string? _songAppleId;

    // Each platform's own website icon, loaded once and cached on disk.
    [ObservableProperty] private Bitmap? _spotifyIcon;
    [ObservableProperty] private Bitmap? _youTubeIcon;
    [ObservableProperty] private Bitmap? _youTubeMusicIcon;
    [ObservableProperty] private Bitmap? _appleMusicIcon;

    private async void LoadPlatformIcons()
    {
        SpotifyIcon = await LogoLoader.LoadSiteIconAsync("https://open.spotify.com");
        YouTubeIcon = await LogoLoader.LoadSiteIconAsync("https://www.youtube.com");
        YouTubeMusicIcon = await LogoLoader.LoadSiteIconAsync("https://music.youtube.com");
        AppleMusicIcon = await LogoLoader.LoadSiteIconAsync("https://music.apple.com");
    }

    /// <summary>Opens the song playing now on "spotify", "youtube", "youtubeMusic" or "appleMusic".</summary>
    [RelayCommand]
    private Task OpenNowPlayingOn(string? platform) => OpenSongAsync(platform, NowPlaying, _songAppleId);

    [RelayCommand]
    private Task SearchYouTube(SongEntry? song) => OpenSongAsync("youtube", song?.Title, song?.AppleId);

    [RelayCommand]
    private Task SearchSpotify(SongEntry? song) => OpenSongAsync("spotify", song?.Title, song?.AppleId);

    /// <summary>
    /// Opens the exact song when song.link knows it, or a search for it otherwise.
    /// </summary>
    private async Task OpenSongAsync(string? platform, string? title, string? appleId)
    {
        if (string.IsNullOrWhiteSpace(title) || platform is null)
            return;

        SongLinks? links = null;
        if (appleId is not null)
        {
            try
            {
                links = await SongLinkClient.GetAsync(appleId).WaitAsync(TimeSpan.FromSeconds(5));
            }
            catch
            {
                // Too slow or unavailable: fall back to a search.
            }
        }

        var query = Uri.EscapeDataString(title);
        var url = platform switch
        {
            "spotify" => links?.Spotify ?? "https://open.spotify.com/search/" + query,
            "youtube" => links?.YouTube ?? "https://www.youtube.com/results?search_query=" + query,
            "youtubeMusic" => links?.YouTubeMusic ?? "https://music.youtube.com/search?q=" + query,
            "appleMusic" => links?.AppleMusic
                            ?? (appleId is not null ? "https://music.apple.com/song/" + appleId
                                : "https://music.apple.com/search?term=" + query),
            _ => null,
        };

        if (url is not null)
            OpenUrl(url);
    }

    partial void OnPlaybackStateChanged(PlaybackState value)
    {
        if (value is PlaybackState.Stopped or PlaybackState.Error)
            NowPlaying = null;

        if (value == PlaybackState.Playing)
        {
            _isReconnecting = false;
            _lastPlayingAt = DateTime.UtcNow;
            _qualityFallbackUrl = null;
        }
        else if (value == PlaybackState.Error && _wantsPlayback && _qualityFallbackUrl is { } original)
        {
            // The better quality version didn't start: go back to the station's own stream.
            if (CurrentStation is { } station)
                _betterVersions[station.StationUuid] = null;
            _qualityFallbackUrl = null;
            _playingUrl = original;
            _playingVersion = CurrentStation;
            OnPropertyChanged(nameof(QualityText));
            _player.Play(original);
        }
        else if (value is PlaybackState.Stopped or PlaybackState.Error && _wantsPlayback)
        {
            ScheduleReconnect();
        }

        OnPropertyChanged(nameof(IsPlaying));
        OnPropertyChanged(nameof(PlaybackLabel));
        OnPropertyChanged(nameof(HasPlaybackLabel));
        OnPropertyChanged(nameof(ShowMiniPlaybackLabel));
    }

    /// <summary>
    /// The stream dropped without the user stopping it: try again a few times, waiting longer each time.
    /// </summary>
    private void ScheduleReconnect()
    {
        if (_reconnectTimer is not null || CurrentStation is null)
            return;

        // A drop after a long stable stretch starts a fresh round of attempts.
        if (_lastPlayingAt is { } playingSince && DateTime.UtcNow - playingSince > TimeSpan.FromSeconds(30))
            _reconnectAttempts = 0;
        _lastPlayingAt = null;

        if (_reconnectAttempts >= ReconnectDelays.Length)
        {
            _wantsPlayback = false;
            _isReconnecting = false;

            // A favorite that keeps failing may have moved to a new link.
            if (CurrentStation is { IsFavorite: true, IsCustom: false } station)
                _ = RepairAndPlayAsync(station);
            return;
        }

        var delay = ReconnectDelays[_reconnectAttempts];
        _reconnectAttempts++;
        _isReconnecting = true;

        _reconnectTimer = DispatcherTimer.RunOnce(() =>
        {
            _reconnectTimer = null;

            if (!_wantsPlayback || CurrentStation is null)
                return;

            if (PlaybackState is PlaybackState.Playing or PlaybackState.Connecting)
            {
                _isReconnecting = false;
                return;
            }

            _player.Play(_playingUrl ?? CurrentStation.StreamUrl);
        }, delay);
    }

    private void CancelReconnect()
    {
        _reconnectTimer?.Dispose();
        _reconnectTimer = null;
        _isReconnecting = false;
        _reconnectAttempts = 0;
        _lastPlayingAt = null;
    }

    private void StopPlayback()
    {
        _wantsPlayback = false;
        _playRequest++; // a quality look-up still running must not start playback
        _qualityFallbackUrl = null;
        CancelReconnect();
        CancelRecognition();
        _player.Stop();
        if (PlaybackState == PlaybackState.Connecting)
            PlaybackState = PlaybackState.Stopped;
        OnPropertyChanged(nameof(IsPlaying));
        OnPropertyChanged(nameof(PlaybackLabel));
        OnPropertyChanged(nameof(HasPlaybackLabel));
        OnPropertyChanged(nameof(ShowMiniPlaybackLabel));
    }

    partial void OnCurrentStationChanged(Station? value)
    {
        OnPropertyChanged(nameof(CurrentStationName));
        OnPropertyChanged(nameof(PlaybackLabel));
        OnPropertyChanged(nameof(HasPlaybackLabel));
        OnPropertyChanged(nameof(ShowMiniPlaybackLabel));
        OnPropertyChanged(nameof(HasCurrentStation));
        OnPropertyChanged(nameof(IsCurrentFavorite));
    }

    partial void OnVolumeChanged(double value) => _player.Volume = (int)Math.Round(value);

    private void OnListChanged()
    {
        OnPropertyChanged(nameof(HasItems));
        OnPropertyChanged(nameof(ShowClearHistory));
    }

    private void SetStatus(SearchStatus status, int resultCount = 0)
    {
        _searchStatus = status;
        _resultCount = resultCount;
        OnPropertyChanged(nameof(StatusText));
    }

    private static int IndexOf(UiText text)
    {
        for (var i = 0; i < UiText.All.Count; i++)
        {
            if (ReferenceEquals(UiText.All[i], text))
                return i;
        }

        return 0;
    }

    private void ApplyCulture()
    {
        var culture = CultureInfo.GetCultureInfo(Text.Code);
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    private async Task LoadFiltersAsync()
    {
        try
        {
            var countriesTask = _client.GetCountriesAsync(CancellationToken.None);
            var tagsTask = _client.GetTagsAsync(CancellationToken.None);

            _countryData = (await countriesTask)
                .GroupBy(c => c.Code.ToUpperInvariant())
                .Select(g => new CountryInfo
                {
                    Code = g.Key,
                    Name = g.OrderByDescending(c => c.StationCount).First().Name,
                    StationCount = g.Sum(c => c.StationCount),
                })
                .ToList();
            _tagData = (await tagsTask).ToList();

            RebuildFilterOptions();
        }
        catch
        {
            // Without the lists the dropdowns just offer "all"; searching by name still works.
        }
    }

    private void RebuildFilterOptions()
    {
        var countryCode = SelectedCountry?.Value ?? "";
        var genre = SelectedGenre?.Value ?? "";

        _suppressAutoSearch = true;
        try
        {
            var comparer = StringComparer.Create(CultureInfo.GetCultureInfo(Text.Code), ignoreCase: true);

            Countries.Clear();
            Countries.Add(new FilterOption("", Text.AnyCountry));
            foreach (var option in _countryData
                         .Select(c => new FilterOption(c.Code, CountryName(c)))
                         .OrderBy(o => o.Label, comparer))
            {
                Countries.Add(option);
            }

            Genres.Clear();
            Genres.Add(new FilterOption("", Text.AnyGenre));
            foreach (var tag in _tagData)
                Genres.Add(new FilterOption(tag.Name, char.ToUpper(tag.Name[0], CultureInfo.CurrentCulture) + tag.Name[1..]));

            SelectedCountry = Countries.FirstOrDefault(o => o.Value == countryCode) ?? Countries[0];
            SelectedGenre = Genres.FirstOrDefault(o => o.Value == genre) ?? Genres[0];
        }
        finally
        {
            _suppressAutoSearch = false;
        }
    }

    private static string CountryName(CountryInfo country)
    {
        try
        {
            return new RegionInfo(country.Code).DisplayName;
        }
        catch (ArgumentException)
        {
            return country.Name;
        }
    }

    private bool IsFavoriteUuid(string uuid) => Favorites.Any(f => f.StationUuid == uuid);

    private void LoadLibrary()
    {
        var library = LibraryStore.Load();

        foreach (var station in library.Favorites)
        {
            station.IsFavorite = true;
            Favorites.Add(station);
        }

        foreach (var station in library.Recent)
        {
            station.IsFavorite = IsFavoriteUuid(station.StationUuid);
            Recent.Add(station);
        }

        foreach (var song in library.Songs.Take(MaxSongs))
            Songs.Add(song);

        if (library.LastStation is { } last)
        {
            last.IsFavorite = IsFavoriteUuid(last.StationUuid);
            CurrentStation = last;
        }
    }

    private void SaveLibrary() => LibraryStore.Save(new Library
    {
        Favorites = Favorites.ToList(),
        Recent = Recent.ToList(),
        Songs = Songs.ToList(),
        LastStation = CurrentStation,
    });

    private void SetFavoriteFlag(string uuid, bool isFavorite)
    {
        foreach (var station in Stations.Concat(Favorites).Concat(Recent).Concat(DiscoverSections.SelectMany(s => s.Stations)))
        {
            if (station.StationUuid == uuid)
                station.IsFavorite = isFavorite;
        }

        if (CurrentStation?.StationUuid == uuid)
            CurrentStation.IsFavorite = isFavorite;

        OnPropertyChanged(nameof(IsCurrentFavorite));
    }

    private void AddToRecent(Station station)
    {
        for (var i = Recent.Count - 1; i >= 0; i--)
        {
            if (Recent[i].StationUuid == station.StationUuid)
                Recent.RemoveAt(i);
        }

        Recent.Insert(0, station);

        while (Recent.Count > MaxRecentStations)
            Recent.RemoveAt(Recent.Count - 1);
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _searchCts = new CancellationTokenSource();
        var token = _searchCts.Token;

        IsSearching = true;
        SetStatus(SearchStatus.Searching);

        try
        {
            var results = await _client.SearchAsync(
                SearchName.Trim(), SelectedCountry?.Value ?? "", SelectedGenre?.Value ?? "", token);
            var favoriteIds = Favorites.Select(f => f.StationUuid).ToHashSet();

            Stations.Clear();
            foreach (var station in results)
            {
                station.IsFavorite = favoriteIds.Contains(station.StationUuid);
                Stations.Add(station);
            }

            SetStatus(SearchStatus.Results, results.Count);
            LogoLoader.LoadFor(results);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // A newer search replaced this one.
        }
        catch (Exception)
        {
            SetStatus(SearchStatus.Error);
        }
        finally
        {
            if (!token.IsCancellationRequested)
                IsSearching = false;
        }
    }

    /// <summary>Plays a station chosen in the lists and shows the Now playing page.</summary>
    [RelayCommand]
    private void Play(Station? station)
    {
        if (StartPlayback(station ?? SelectedStation))
            SelectedTab = NowPlayingTab;
    }

    [RelayCommand]
    private void GoToSearch() => SelectedTab = SearchTab;

    private bool StartPlayback(Station? station)
    {
        if (station is null)
            return false;

        if (!Uri.TryCreate(station.StreamUrl, UriKind.Absolute, out _))
        {
            SetStatus(SearchStatus.InvalidStationUrl);
            return false;
        }

        CancelReconnect();
        _wantsPlayback = true;
        _hasPlayedThisSession = true;
        CurrentStation = station;
        _ = PlayBestVersionAsync(station);
        RestartRecognition();
        if (!station.IsCustom)
            _ = _client.RegisterClickAsync(station.StationUuid);

        AddToRecent(station);
        SaveLibrary();
        return true;
    }

    [RelayCommand]
    private void TogglePlayback()
    {
        if (IsPlaying)
            StopPlayback();
        else
            StartPlayback(CurrentStation ?? SelectedStation);
    }

    [RelayCommand]
    private void ToggleFavorite(Station? station)
    {
        if (station is null)
            return;

        var uuid = station.StationUuid;

        if (IsFavoriteUuid(uuid))
        {
            for (var i = Favorites.Count - 1; i >= 0; i--)
            {
                if (Favorites[i].StationUuid == uuid)
                    Favorites.RemoveAt(i);
            }

            SetFavoriteFlag(uuid, false);
        }
        else
        {
            Favorites.Insert(0, station);
            SetFavoriteFlag(uuid, true);
        }

        SaveLibrary();
    }

    // ── Best quality and broken favorites ─────────────────────────────────

    private static readonly TimeSpan QualityLookupTimeout = TimeSpan.FromSeconds(2.5);
    private static readonly TimeSpan FavoritesCheckInterval = TimeSpan.FromDays(1);

    /// <summary>Better version found for each station this session (null: there is none).</summary>
    private readonly Dictionary<string, Station?> _betterVersions = new();

    /// <summary>
    /// Plays the station, or a better quality version of the same station when the catalog has one.
    /// The look-up is short and remembered, so starting a station stays quick.
    /// </summary>
    private async Task PlayBestVersionAsync(Station station)
    {
        var request = ++_playRequest;
        _qualityFallbackUrl = null;
        _playingUrl = station.StreamUrl;
        _playingVersion = station;
        OnPropertyChanged(nameof(QualityText));

        var better = _bestQuality ? await FindBetterVersionAsync(station) : null;

        // Another station was started, or playback stopped, while looking.
        if (request != _playRequest || !_wantsPlayback || CurrentStation != station)
            return;

        _playingVersion = better ?? station;
        OnPropertyChanged(nameof(QualityText));
        if (better is not null)
        {
            _playingUrl = better.StreamUrl;
            _qualityFallbackUrl = station.StreamUrl;
            ShowToast(string.Format(CultureInfo.CurrentCulture, Text.QualityUpgradedFormat, better.Bitrate));
        }

        _player.Play(_playingUrl);
    }

    /// <summary>Quality of the stream playing, such as "320 kbps · MP3 · Better quality".</summary>
    public string QualityText
    {
        get
        {
            if (_playingVersion is not { } version)
                return "";

            var parts = new List<string>();
            if (version.Bitrate > 0)
                parts.Add($"{version.Bitrate} kbps");
            if (!string.IsNullOrWhiteSpace(version.Codec))
                parts.Add(version.Codec.ToUpperInvariant());
            if (CurrentStation is { } station && version.StationUuid != station.StationUuid)
                parts.Add(Text.QualityBetter);
            return string.Join(" · ", parts);
        }
    }

    private async Task<Station?> FindBetterVersionAsync(Station station)
    {
        if (string.IsNullOrWhiteSpace(station.Name) || station.IsCustom)
            return null;

        if (_betterVersions.TryGetValue(station.StationUuid, out var known))
            return known;

        PlaybackState = PlaybackState.Connecting;
        Station? better = null;
        try
        {
            using var timeout = new CancellationTokenSource(QualityLookupTimeout);
            var candidates = await _client.FindByNameAsync(station.Name, timeout.Token);

            // Only a clear step up counts; an unknown bitrate (0) is treated as low.
            better = candidates
                .Where(c => c.StationUuid != station.StationUuid && c.LastCheckOk == 1 && IsSameStation(station, c))
                .Where(c => c.Bitrate > Math.Max(station.Bitrate, 0) && c.Bitrate >= (station.Bitrate > 0 ? station.Bitrate + 32 : 128))
                .OrderByDescending(c => c.Bitrate)
                .ThenByDescending(c => c.ClickCount)
                .FirstOrDefault();
        }
        catch
        {
            // Too slow or offline: play the station as it is, and look again next time.
            return null;
        }

        _betterVersions[station.StationUuid] = better;
        return better;
    }

    /// <summary>
    /// Two catalog entries are the same station when their names match (ignoring accents, case and
    /// punctuation), they are from the same country and, when both have a website, it is the same one.
    /// </summary>
    private static bool IsSameStation(Station a, Station b)
    {
        if (SimpleName(a.Name) != SimpleName(b.Name) || SimpleName(a.Name).Length == 0)
            return false;

        if (a.CountryCode.Length > 0 && b.CountryCode.Length > 0
            && !string.Equals(a.CountryCode, b.CountryCode, StringComparison.OrdinalIgnoreCase))
            return false;

        var siteA = SiteOf(a.Homepage);
        var siteB = SiteOf(b.Homepage);
        return siteA is null || siteB is null || siteA == siteB;
    }

    private static string SimpleName(string name)
    {
        var builder = new System.Text.StringBuilder();
        foreach (var c in name.Normalize(System.Text.NormalizationForm.FormD))
        {
            if (char.IsLetterOrDigit(c))
                builder.Append(char.ToLowerInvariant(c));
        }

        return builder.ToString();
    }

    private static string? SiteOf(string url) =>
        Uri.TryCreate(url?.Trim(), UriKind.Absolute, out var uri) && uri.Host.Length > 0
            ? (uri.Host.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? uri.Host[4..] : uri.Host).ToLowerInvariant()
            : null;

    private async Task CheckFavoritesLaterAsync()
    {
        // Let the app settle first; once a day is enough.
        await Task.Delay(TimeSpan.FromSeconds(20));
        if (_favoritesCheckedAt is { } last && DateTime.UtcNow - last < FavoritesCheckInterval)
            return;

        await CheckFavoritesAsync();
    }

    /// <summary>
    /// Asks the catalog about every favorite. A moved link is updated quietly; a station that stopped
    /// working is swapped for a working entry of the same station, when there is one.
    /// </summary>
    private async Task CheckFavoritesAsync()
    {
        if (Favorites.Count == 0)
            return;

        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            var current = (await _client.GetByUuidsAsync(Favorites.Select(f => f.StationUuid), timeout.Token))
                .GroupBy(s => s.StationUuid)
                .ToDictionary(g => g.Key, g => g.First());

            var repaired = new List<string>();
            // Stations added by hand aren't in the catalog: leave them alone.
            foreach (var favorite in Favorites.Where(f => !f.IsCustom).ToList())
            {
                if (current.TryGetValue(favorite.StationUuid, out var entry) && entry.LastCheckOk == 1)
                {
                    // Still working: keep its link up to date.
                    if (!string.IsNullOrWhiteSpace(entry.StreamUrl) && entry.StreamUrl != favorite.StreamUrl)
                    {
                        favorite.Url = entry.Url;
                        favorite.UrlResolved = entry.UrlResolved;
                    }
                    continue;
                }

                if (await RepairFavoriteAsync(favorite, timeout.Token))
                    repaired.Add(favorite.DisplayName);
            }

            _favoritesCheckedAt = DateTime.UtcNow;
            SaveSettingsToDisk();
            SaveLibrary();

            if (repaired.Count == 1)
                ShowToast(string.Format(CultureInfo.CurrentCulture, Text.FavoriteRepairedFormat, repaired[0]), 5);
            else if (repaired.Count > 1)
                ShowToast(string.Format(CultureInfo.CurrentCulture, Text.FavoritesRepairedFormat, repaired.Count), 5);
        }
        catch
        {
            // Offline or the catalog is busy: try again next time Skywave starts.
        }
    }

    /// <summary>Swaps a broken favorite for a working entry of the same station. Returns true if it did.</summary>
    private async Task<bool> RepairFavoriteAsync(Station favorite, CancellationToken token)
    {
        var candidates = await _client.FindByNameAsync(favorite.Name, token);
        var replacement = candidates
            .Where(c => c.StationUuid != favorite.StationUuid && c.LastCheckOk == 1 && IsSameStation(favorite, c))
            .OrderByDescending(c => c.ClickCount)
            .ThenByDescending(c => c.Bitrate)
            .FirstOrDefault();

        if (replacement is null)
            return false;

        var index = Favorites.IndexOf(favorite);
        if (index < 0)
            return false;

        replacement.IsFavorite = true;
        replacement.Logo ??= favorite.Logo;
        Favorites[index] = replacement;

        for (var i = 0; i < Recent.Count; i++)
        {
            if (Recent[i].StationUuid == favorite.StationUuid)
                Recent[i] = replacement;
        }

        if (CurrentStation?.StationUuid == favorite.StationUuid)
            CurrentStation = replacement;

        _betterVersions.Remove(favorite.StationUuid);
        LogoLoader.LoadFor([replacement]);
        return true;
    }

    /// <summary>The current favorite failed again and again: look for a new link and play it.</summary>
    private async Task RepairAndPlayAsync(Station station)
    {
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            if (!await RepairFavoriteAsync(station, timeout.Token) || CurrentStation is not { } replacement)
                return;

            SaveLibrary();
            ShowToast(string.Format(CultureInfo.CurrentCulture, Text.FavoriteRepairedFormat, replacement.DisplayName), 5);
            StartPlayback(replacement);
        }
        catch
        {
            // Nothing better to offer; the station just stays stopped.
        }
    }

    // ── Stations added by hand ─────────────────────────────────────────────

    [ObservableProperty] private bool _isAddingStation;
    [ObservableProperty] private string _newStationName = "";
    [ObservableProperty] private string _newStationUrl = "";
    [ObservableProperty] private string _newStationWebsite = "";
    [ObservableProperty] private string? _newStationError;

    [RelayCommand]
    private void OpenAddStation()
    {
        NewStationName = NewStationUrl = NewStationWebsite = "";
        NewStationError = null;
        IsAddingStation = true;
    }

    [RelayCommand]
    private void CancelAddStation() => IsAddingStation = false;

    /// <summary>Saves the station as a favorite. The website, if given, is where its logo is looked for.</summary>
    [RelayCommand]
    private void SaveNewStation()
    {
        var name = NewStationName.Trim();
        var url = NewStationUrl.Trim();
        var website = NewStationWebsite.Trim();

        if (name.Length == 0)
        {
            NewStationError = Text.AddStationNeedName;
            return;
        }

        if (!IsWebLink(url) || (website.Length > 0 && !IsWebLink(website)))
        {
            NewStationError = Text.AddStationBadLink;
            return;
        }

        var station = new Station
        {
            StationUuid = "custom-" + Guid.NewGuid().ToString("N"),
            Name = name,
            Url = url,
            UrlResolved = url,
            Homepage = website,
        };

        IsAddingStation = false;
        ToggleFavorite(station);
        LogoLoader.LoadFor([station]);
        StartPlayback(station);
    }

    // ── Favorites to the phone ─────────────────────────────────────────────

    private const string WebAppUrl = "https://ziahes.github.io/Skywave/";

    [ObservableProperty] private bool _isSendingToPhone;
    [ObservableProperty] private Bitmap? _phoneQrCode;
    [ObservableProperty] private string _phoneLink = "";
    [ObservableProperty] private bool _phoneLinkCopied;

    /// <summary>
    /// Builds a link to the web version that carries the favorites (catalog ones only) and shows it as a QR code.
    /// Each station id travels as 16 bytes, so even a long list fits in a code a phone can read.
    /// </summary>
    [RelayCommand]
    private void OpenSendToPhone()
    {
        var ids = Favorites.Where(s => !s.IsCustom)
            .Select(s => s.StationUuid.Replace("-", ""))
            .Where(h => h.Length == 32 && h.All(Uri.IsHexDigit))
            .Take(100)
            .SelectMany(h => Convert.FromHexString(h))
            .ToArray();

        PhoneLinkCopied = false;
        PhoneQrCode = null;
        PhoneLink = "";
        if (ids.Length > 0)
        {
            PhoneLink = WebAppUrl + "#import=" + Convert.ToBase64String(ids).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            using var data = new QRCoder.QRCodeGenerator().CreateQrCode(PhoneLink, QRCoder.QRCodeGenerator.ECCLevel.L);
            var pixels = Math.Max(2, 300 / data.ModuleMatrix.Count);
            var png = new QRCoder.PngByteQRCode(data).GetGraphic(pixels);
            PhoneQrCode = new Bitmap(new MemoryStream(png));
        }

        IsSendingToPhone = true;
    }

    [RelayCommand]
    private void CloseSendToPhone() => IsSendingToPhone = false;

    [RelayCommand]
    private async Task CopyPhoneLink()
    {
        var window = (Avalonia.Application.Current?.ApplicationLifetime
            as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        if (window?.Clipboard is { } clipboard && PhoneLink.Length > 0)
        {
            await clipboard.SetTextAsync(PhoneLink);
            PhoneLinkCopied = true;
        }
    }

    private static bool IsWebLink(string text) =>
        Uri.TryCreate(text, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    // ── Welcome screen ─────────────────────────────────────────────────────

    private static readonly string[] WelcomeGenres =
    [
        "pop", "rock", "jazz", "classical", "electronic", "hip hop", "latin", "dance",
        "chillout", "lounge", "indie", "metal", "reggaeton", "80s", "country", "news",
    ];

    private bool _onboardingDone;
    private string? _preferredCountry;
    private List<string> _preferredGenres = [];

    [ObservableProperty] private bool _isOnboarding;
    [ObservableProperty] private FilterOption? _onboardingCountry;
    public IReadOnlyList<GenreChoice> GenreChoices { get; private set; } = [];

    [RelayCommand]
    private void FinishOnboarding()
    {
        _preferredCountry = OnboardingCountry is { IsAny: false } country ? country.Value : null;
        _preferredGenres = GenreChoices.Where(g => g.IsSelected).Select(g => g.Tag).ToList();
        CloseOnboarding();
        SelectedTab = DiscoverTab;
    }

    [RelayCommand]
    private void SkipOnboarding() => CloseOnboarding();

    private void CloseOnboarding()
    {
        _onboardingDone = true;
        IsOnboarding = false;
        DiscoverSections.Clear(); // rebuilt with the new picks
        SaveSettingsToDisk();
    }

    // ── Discover ───────────────────────────────────────────────────────────

    private const int DiscoverRowSize = 20;
    private const int DiscoverGenreRows = 2;

    public ObservableCollection<DiscoverSection> DiscoverSections { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DiscoverStatus))]
    [NotifyPropertyChangedFor(nameof(HasDiscoverStatus))]
    private bool _isDiscoverLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DiscoverStatus))]
    [NotifyPropertyChangedFor(nameof(HasDiscoverStatus))]
    private bool _hasDiscoverError;

    public string DiscoverStatus => IsDiscoverLoading && DiscoverSections.Count == 0 ? Text.DiscoverLoading
        : HasDiscoverError ? Text.DiscoverError
        : "";

    public bool HasDiscoverStatus => !string.IsNullOrEmpty(DiscoverStatus);

    private string DiscoverTitle(DiscoverSection section) => section.Kind switch
    {
        DiscoverKind.Genre => string.Format(CultureInfo.CurrentCulture, Text.DiscoverBecauseFormat, Capitalize(section.Value)),
        DiscoverKind.Country => string.Format(CultureInfo.CurrentCulture, Text.DiscoverPopularFormat, CountryLabel(section.Value)),
        DiscoverKind.Trending => Text.DiscoverTrending,
        _ => Text.DiscoverSurprise,
    };

    private static string Capitalize(string? text) =>
        string.IsNullOrEmpty(text) ? "" : char.ToUpper(text[0], CultureInfo.CurrentCulture) + text[1..];

    private string CountryLabel(string? code)
    {
        if (string.IsNullOrEmpty(code))
            return "";

        var known = _countryData.FirstOrDefault(c => string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase));
        if (known is not null)
            return CountryName(known);

        try
        {
            return new RegionInfo(code).DisplayName;
        }
        catch (ArgumentException)
        {
            return code;
        }
    }

    /// <summary>Builds the Discover rows from what the user listens to.</summary>
    [RelayCommand]
    private async Task LoadDiscoverAsync()
    {
        if (IsDiscoverLoading)
            return;

        IsDiscoverLoading = true;
        HasDiscoverError = false;

        try
        {
            var mine = Favorites.Concat(Recent).ToList();
            var known = mine.Select(s => s.StationUuid).ToHashSet();

            // Genres: favorites count double, so they weigh more than a station tried once.
            var genres = Favorites.SelectMany(s => Tags(s).Concat(Tags(s)))
                .Concat(Recent.SelectMany(Tags))
                .GroupBy(t => t)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .Concat(_preferredGenres) // the welcome screen's picks fill in while the library is small
                .Distinct()
                .Take(DiscoverGenreRows)
                .ToList();

            var country = mine
                .Where(s => s.CountryCode.Length == 2)
                .GroupBy(s => s.CountryCode.ToUpperInvariant())
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? _preferredCountry ?? SystemCountry();

            var sections = genres.Select(g => new DiscoverSection(DiscoverKind.Genre, g)).ToList();
            if (country is not null)
                sections.Add(new DiscoverSection(DiscoverKind.Country, country));
            sections.Add(new DiscoverSection(DiscoverKind.Trending));
            sections.Add(new DiscoverSection(DiscoverKind.Surprise));

            var results = await Task.WhenAll(sections.Select(FetchDiscoverAsync));

            // A station appears only once on the page; the personal rows skip stations the user already has.
            var seen = new HashSet<string>();
            DiscoverSections.Clear();
            for (var i = 0; i < sections.Count; i++)
            {
                var section = sections[i];
                var skipKnown = section.Kind is DiscoverKind.Genre or DiscoverKind.Country;
                var stations = results[i]
                    .Where(s => !(skipKnown && known.Contains(s.StationUuid)) && seen.Add(s.StationUuid))
                    .Take(DiscoverRowSize)
                    .ToList();
                if (stations.Count == 0)
                    continue;

                FillDiscoverSection(section, stations);
                DiscoverSections.Add(section);
            }

            HasDiscoverError = DiscoverSections.Count == 0;
        }
        catch
        {
            HasDiscoverError = DiscoverSections.Count == 0;
        }
        finally
        {
            IsDiscoverLoading = false;
            OnPropertyChanged(nameof(DiscoverStatus));
        }
    }

    /// <summary>New random stations for the "Surprise me" row.</summary>
    [RelayCommand]
    private async Task ShuffleSectionAsync(DiscoverSection? section)
    {
        if (section is null)
            return;

        var stations = await FetchDiscoverAsync(section);
        if (stations.Count > 0)
            FillDiscoverSection(section, stations.Take(DiscoverRowSize).ToList());
    }

    private void FillDiscoverSection(DiscoverSection section, List<Station> stations)
    {
        var favoriteIds = Favorites.Select(f => f.StationUuid).ToHashSet();
        section.Title = DiscoverTitle(section);
        section.Stations.Clear();
        foreach (var station in stations)
        {
            station.IsFavorite = favoriteIds.Contains(station.StationUuid);
            section.Stations.Add(station);
        }

        LogoLoader.LoadFor(stations);
    }

    private async Task<IReadOnlyList<Station>> FetchDiscoverAsync(DiscoverSection section)
    {
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            return section.Kind switch
            {
                DiscoverKind.Genre => await _client.QueryAsync("clickcount", null, null, section.Value, 60, timeout.Token),
                DiscoverKind.Country => await _client.QueryAsync("clickcount", null, section.Value, null, 60, timeout.Token),
                DiscoverKind.Trending => await _client.QueryAsync("clicktrend", null, null, null, 40, timeout.Token),
                _ => await _client.QueryAsync("random", null, null, null, 30, timeout.Token),
            };
        }
        catch
        {
            return [];
        }
    }

    private static IEnumerable<string> Tags(Station station) =>
        station.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => t.ToLowerInvariant())
            .Where(t => t.Length is > 1 and <= 24)
            .Distinct();

    private static string? SystemCountry()
    {
        try
        {
            var code = RegionInfo.CurrentRegion.TwoLetterISORegionName;
            return code.Length == 2 ? code : null;
        }
        catch
        {
            return null;
        }
    }

    [RelayCommand]
    private void ClearHistory()
    {
        if (IsSongsTab)
            Songs.Clear();
        else
            Recent.Clear();
        SaveLibrary();
    }

    // ── Song recognition ───────────────────────────────────────────────────

    private void RestartRecognition()
    {
        CancelRecognition();
        NowPlaying = null;
        _recognitionCts = new CancellationTokenSource();
        _ = RecognitionLoopAsync(_recognitionCts.Token);
    }

    private void CancelRecognition()
    {
        _recognitionCts?.Cancel();
        _recognitionCts?.Dispose();
        _recognitionCts = null;
    }

    /// <summary>
    /// While a station plays, listens to the last seconds of audio and asks Shazam what is playing.
    /// The texts stations send themselves are ignored: they are often slogans or long notices.
    /// When nothing is recognized, or Shazam stops answering, only the station name is shown.
    /// </summary>
    private async Task RecognitionLoopAsync(CancellationToken token)
    {
        var delay = FirstRecognitionDelay;
        var seconds = FirstRecognitionSeconds;

        while (!token.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(delay, token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (PlaybackState != PlaybackState.Playing)
            {
                delay = TimeSpan.FromSeconds(5);
                continue;
            }

            var capturedAt = DateTime.UtcNow;
            var audio = _player.GetRecentAudio(seconds);
            if (audio is null)
            {
                delay = TimeSpan.FromSeconds(4);
                continue;
            }

            try
            {
                var song = await _shazam.RecognizeAsync(audio, token);
                if (token.IsCancellationRequested)
                    return;

                _songAppleId = song?.AppleId;
                NowPlaying = song?.Display;
                ShowSongCover(song?.CoverUrl);
                if (song?.AppleId is { } appleId)
                    _ = SongLinkClient.GetAsync(appleId); // ready before the user clicks

                delay = song is null
                    ? (seconds < RecognitionSeconds ? TimeSpan.FromSeconds(4) : AfterNoMatchDelay)
                    : await DelayUntilSongEndsAsync(song, seconds, capturedAt, token);
                seconds = RecognitionSeconds;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                return;
            }
            catch
            {
                // Network trouble or Shazam refusing: try again later, quietly.
                NowPlaying = null;
                delay = AfterErrorDelay;
            }
        }
    }

    /// <summary>
    /// How long to wait before checking again: just after the song should end when its length is known.
    /// </summary>
    private async Task<TimeSpan> DelayUntilSongEndsAsync(RecognizedSong song, int seconds, DateTime capturedAt,
        CancellationToken token)
    {
        if (song.Offset is not { } offset || song.AppleId is not { } appleId)
            return UnknownLengthDelay;

        var duration = await _shazam.GetDurationAsync(appleId, token);
        if (duration is null)
            return UnknownLengthDelay;

        // The audio sent ended at "capturedAt", "seconds" after the matched offset.
        var position = offset + TimeSpan.FromSeconds(seconds) + (DateTime.UtcNow - capturedAt);
        var remaining = duration.Value - position + SongEndMargin;

        if (remaining < MinAfterMatchDelay)
            return MinAfterMatchDelay;
        return remaining > MaxAfterMatchDelay ? MaxAfterMatchDelay : remaining;
    }

    public void Dispose()
    {
        _toastTimer?.Dispose();
        CancelRecognition();
        _shazam.Dispose();
        _wantsPlayback = false;
        CancelReconnect();
        SaveSettingsToDisk();
        SaveLibrary();
        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _player.Dispose();
        _client.Dispose();
    }
}
