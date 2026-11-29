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
    public const int SearchTab = 1;
    public const int FavoritesTab = 2;
    public const int RecentTab = 3;
    public const int SongsTab = 4;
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
    [ObservableProperty] private string? _toast;
    [ObservableProperty] private int _equalizerIndex;
    [ObservableProperty] private bool _showSongNotifications = true;

    // Settings panel: changes are edited on copies and applied only when saved, like in Golem.
    [ObservableProperty] private bool _isSettingsOpen;
    [ObservableProperty] private int _settingsTabIndex;
    [ObservableProperty] private int _editLanguageIndex;
    [ObservableProperty] private int _editEqualizerIndex;
    [ObservableProperty] private bool _editCloseToTray;
    [ObservableProperty] private bool _editShowSongNotifications;
    [ObservableProperty] private bool _editDiscordPresence;
    [ObservableProperty] private bool _discordPresence = true;
    private int _appliedEqualizerIndex;

    public MainWindowViewModel()
    {
        var settings = SettingsStore.Load();
        Text = UiText.FromCode(settings.Language);
        LanguageIndex = IndexOf(Text);
        ApplyCulture();
        ThemeManager.SetLanguage(Text.Code);
        _themeId = ThemeManager.Find(settings.Theme).Id;
        ThemeManager.Apply(_themeId);
        RebuildFilterOptions();
        Volume = Math.Clamp(settings.Volume, 0, 100);
        CloseToTray = settings.CloseToTray;
        ShowSongNotifications = settings.ShowSongNotifications;
        DiscordPresence = settings.DiscordPresence;
        MiniPlayerX = settings.MiniPlayerX;
        MiniPlayerY = settings.MiniPlayerY;
        EqualizerIndex = Math.Clamp(settings.EqualizerPreset + 1, 0, _player.EqualizerPresetNames.Count);
        _player.Volume = (int)Math.Round(Volume);

        LoadLibrary();
        var savedStations = Favorites.Concat(Recent).ToList();
        if (CurrentStation is not null)
            savedStations.Add(CurrentStation);
        LogoLoader.LoadFor(savedStations);

        Stations.CollectionChanged += (_, _) => OnListChanged();
        Favorites.CollectionChanged += (_, _) => OnListChanged();
        Recent.CollectionChanged += (_, _) => OnListChanged();
        Songs.CollectionChanged += (_, _) => OnListChanged();

        _player.StateChanged += (_, state) => Dispatcher.UIThread.Post(() => PlaybackState = state);

        // Start with the most popular stations so the window is never empty.
        SearchCommand.Execute(null);
        _ = LoadFiltersAsync();
    }

    public ObservableCollection<FilterOption> Countries { get; } = [];

    public ObservableCollection<FilterOption> Genres { get; } = [];

    public ObservableCollection<Station> Stations { get; } = [];

    public ObservableCollection<Station> Favorites { get; } = [];

    public ObservableCollection<Station> Recent { get; } = [];

    public IReadOnlyList<string> LanguageNames { get; } = ["English", "Español"];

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

    /// <summary>"Off" followed by the equalizer presets in the interface language.</summary>
    public IReadOnlyList<string> EqualizerNames =>
    [
        Text.EqualizerOff,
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
        FavoritesTab => Text.TabFavorites,
        RecentTab => Text.TabRecent,
        SongsTab => Text.TabSongs,
        _ => Text.TabSearch,
    };

    public string PageSubtitle => SelectedTab switch
    {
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

    public bool ShowPageHeader => SelectedTab != NowPlayingTab;

    public bool HasToast => !string.IsNullOrEmpty(Toast);

    public bool HasItems => IsNowPlayingTab || (IsSongsTab ? Songs.Count > 0 : VisibleStations.Count > 0);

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

    partial void OnEqualizerIndexChanged(int value)
    {
        // Swapping the preset names can make the dropdown clear its selection for a moment.
        if (value < 0)
        {
            Dispatcher.UIThread.Post(() => EqualizerIndex = _appliedEqualizerIndex);
            return;
        }

        _appliedEqualizerIndex = value;
        _player.SetEqualizerPreset(value - 1);
    }

    [RelayCommand]
    private void OpenSettings()
    {
        EditLanguageIndex = LanguageIndex;
        EditEqualizerIndex = EqualizerIndex;
        EditCloseToTray = CloseToTray;
        EditShowSongNotifications = ShowSongNotifications;
        EditDiscordPresence = DiscordPresence;
        EditTheme = ThemeManager.Find(_themeId);
        SettingsTabIndex = 0;
        IsSettingsOpen = true;
    }

    [RelayCommand]
    private void CancelSettings()
    {
        IsSettingsOpen = false;
        // Undo the preview of a theme that was not saved.
        ThemeManager.Apply(_themeId);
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
        var equalizer = EditEqualizerIndex;

        CloseToTray = EditCloseToTray;
        ShowSongNotifications = EditShowSongNotifications;
        DiscordPresence = EditDiscordPresence;
        LanguageIndex = EditLanguageIndex;
        _themeId = EditTheme?.Id ?? ThemeManager.DefaultId;
        ThemeManager.Apply(_themeId);
        if (equalizer >= 0)
            EqualizerIndex = equalizer;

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
        ShowSongNotifications = ShowSongNotifications,
        DiscordPresence = DiscordPresence,
        Theme = _themeId,
        EqualizerPreset = _appliedEqualizerIndex - 1,
        MiniPlayerX = MiniPlayerX,
        MiniPlayerY = MiniPlayerY,
    });

    [RelayCommand]
    private void OpenMiniPlayer() => MiniPlayerRequested?.Invoke(this, EventArgs.Empty);

    [RelayCommand]
    private void OpenMainWindow() => MainWindowRequested?.Invoke(this, EventArgs.Empty);

    partial void OnTextChanged(UiText value)
    {
        OnPropertyChanged(nameof(EqualizerNames));
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(PageSubtitle));
        OnPropertyChanged(nameof(VersionText));
        OnPropertyChanged(nameof(UpdateButtonText));
        ThemeManager.SetLanguage(value.Code);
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
            ShowSongCover(null);
        OnPropertyChanged(nameof(ShowMiniPlaybackLabel));

        if (string.IsNullOrEmpty(value) || CurrentStation is not { } station)
            return;

        if (Songs.Count > 0 && Songs[0].Title == value && Songs[0].StationName == station.DisplayName)
            return;

        var song = new SongEntry { Title = value, StationName = station.DisplayName, PlayedAt = DateTime.UtcNow };
        Songs.Insert(0, song);
        while (Songs.Count > MaxSongs)
            Songs.RemoveAt(Songs.Count - 1);

        SaveLibrary();
        SongStarted?.Invoke(this, song);
    }

    partial void OnToastChanged(string? value) => OnPropertyChanged(nameof(HasToast));

    private void ShowToast(string message)
    {
        _toastTimer?.Dispose();
        Toast = message;
        _toastTimer = DispatcherTimer.RunOnce(() => Toast = null, TimeSpan.FromSeconds(2));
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

    [RelayCommand]
    private void SearchYouTube(string? title)
    {
        if (!string.IsNullOrWhiteSpace(title))
            OpenUrl("https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(title));
    }

    [RelayCommand]
    private void SearchSpotify(string? title)
    {
        if (!string.IsNullOrWhiteSpace(title))
            OpenUrl("https://open.spotify.com/search/" + Uri.EscapeDataString(title));
    }

    partial void OnPlaybackStateChanged(PlaybackState value)
    {
        if (value is PlaybackState.Stopped or PlaybackState.Error)
            NowPlaying = null;

        if (value == PlaybackState.Playing)
        {
            _isReconnecting = false;
            _lastPlayingAt = DateTime.UtcNow;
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

            _player.Play(CurrentStation.StreamUrl);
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
        CancelReconnect();
        CancelRecognition();
        _player.Stop();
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
        foreach (var station in Stations.Concat(Favorites).Concat(Recent))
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
        _player.Play(station.StreamUrl);
        RestartRecognition();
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

                NowPlaying = song?.Display;
                ShowSongCover(song?.CoverUrl);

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
