using System.Collections.ObjectModel;
using System.Globalization;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Skywave.Localization;
using Skywave.Models;
using Skywave.Services;

namespace Skywave.ViewModels;

public partial class MainWindowViewModel : ObservableObject, IDisposable
{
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
    private CancellationTokenSource? _searchCts;
    private SearchStatus _searchStatus;
    private int _resultCount;

    [ObservableProperty] private UiText _text = UiText.English;
    [ObservableProperty] private int _languageIndex;
    [ObservableProperty] private string _searchName = "";
    [ObservableProperty] private string _searchCountry = "";
    [ObservableProperty] private string _searchTag = "";
    [ObservableProperty] private bool _isSearching;
    [ObservableProperty] private Station? _selectedStation;
    [ObservableProperty] private Station? _currentStation;
    [ObservableProperty] private PlaybackState _playbackState = PlaybackState.Stopped;
    [ObservableProperty] private double _volume = 70;
    [ObservableProperty] private string? _nowPlaying;

    public MainWindowViewModel()
    {
        var settings = SettingsStore.Load();
        Text = UiText.FromCode(settings.Language);
        LanguageIndex = IndexOf(Text);
        Volume = Math.Clamp(settings.Volume, 0, 100);
        _player.Volume = (int)Math.Round(Volume);

        Stations.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasStations));
        _player.StateChanged += (_, state) => Dispatcher.UIThread.Post(() => PlaybackState = state);
        _player.NowPlayingChanged += (_, title) => Dispatcher.UIThread.Post(() => NowPlaying = title);

        // Start with the most popular stations so the window is never empty.
        SearchCommand.Execute(null);
    }

    public ObservableCollection<Station> Stations { get; } = [];

    public IReadOnlyList<string> LanguageNames { get; } = ["English", "Español"];

    public bool HasStations => Stations.Count > 0;

    public bool IsPlaying => PlaybackState is PlaybackState.Playing or PlaybackState.Connecting;

    public bool HasNowPlaying => !string.IsNullOrEmpty(NowPlaying);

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
        PlaybackState.Connecting => Text.Connecting,
        PlaybackState.Playing => Text.Live,
        PlaybackState.Error => Text.PlaybackError,
        _ => CurrentStation is null ? Text.DoubleClickHint : Text.Stopped,
    };

    partial void OnLanguageIndexChanged(int value)
    {
        if (value >= 0 && value < UiText.All.Count)
            Text = UiText.All[value];
    }

    partial void OnTextChanged(UiText value)
    {
        OnPropertyChanged(nameof(StatusText));
        OnPropertyChanged(nameof(PlaybackLabel));
        OnPropertyChanged(nameof(CurrentStationName));
    }

    partial void OnNowPlayingChanged(string? value) => OnPropertyChanged(nameof(HasNowPlaying));

    partial void OnPlaybackStateChanged(PlaybackState value)
    {
        if (value is PlaybackState.Stopped or PlaybackState.Error)
            NowPlaying = null;

        OnPropertyChanged(nameof(IsPlaying));
        OnPropertyChanged(nameof(PlaybackLabel));
    }

    partial void OnCurrentStationChanged(Station? value)
    {
        OnPropertyChanged(nameof(CurrentStationName));
        OnPropertyChanged(nameof(PlaybackLabel));
    }

    partial void OnVolumeChanged(double value) => _player.Volume = (int)Math.Round(value);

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
            var results = await _client.SearchAsync(SearchName.Trim(), SearchCountry.Trim(), SearchTag.Trim(), token);

            Stations.Clear();
            foreach (var station in results)
                Stations.Add(station);

            SetStatus(SearchStatus.Results, results.Count);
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

    [RelayCommand]
    private void Play(Station? station)
    {
        station ??= SelectedStation;
        if (station is null)
            return;

        if (!Uri.TryCreate(station.StreamUrl, UriKind.Absolute, out _))
        {
            SetStatus(SearchStatus.InvalidStationUrl);
            return;
        }

        CurrentStation = station;
        _player.Play(station.StreamUrl);
        _ = _client.RegisterClickAsync(station.StationUuid);
    }

    [RelayCommand]
    private void TogglePlayback()
    {
        if (IsPlaying)
            _player.Stop();
        else
            Play(CurrentStation ?? SelectedStation);
    }

    public void Dispose()
    {
        SettingsStore.Save(new AppSettings { Volume = Volume, Language = Text.Code });
        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _player.Dispose();
        _client.Dispose();
    }
}
