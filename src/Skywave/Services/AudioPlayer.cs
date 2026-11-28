using LibVLCSharp.Shared;

namespace Skywave.Services;

public enum PlaybackState
{
    Stopped,
    Connecting,
    Playing,
    Error,
}

/// <summary>
/// Plays internet radio streams through LibVLC. Events are raised on a LibVLC thread.
/// </summary>
public sealed class AudioPlayer : IDisposable
{
    private readonly LibVLC _libVlc;
    private readonly MediaPlayer _player;
    private readonly Timer _nowPlayingTimer;
    private readonly object _nowPlayingLock = new();
    private Media? _media;
    private string? _lastNowPlaying;
    private volatile bool _disposed;
    private int _volume = 70;
    private Equalizer? _equalizer;

    public event EventHandler<PlaybackState>? StateChanged;

    /// <summary>Raised with the song title sent by the station, or null when there is none.</summary>
    public event EventHandler<string?>? NowPlayingChanged;

    public AudioPlayer()
    {
        Core.Initialize();

        _libVlc = new LibVLC("--no-video");
        _player = new MediaPlayer(_libVlc);

        _player.Opening += (_, _) => Raise(PlaybackState.Connecting);
        _player.Playing += (_, _) =>
        {
            _player.Volume = _volume;
            Raise(PlaybackState.Playing);
        };
        _player.Stopped += (_, _) => Raise(PlaybackState.Stopped);
        _player.EndReached += (_, _) => Raise(PlaybackState.Stopped);
        _player.EncounteredError += (_, _) => Raise(PlaybackState.Error);

        using (var probe = new Equalizer())
        {
            EqualizerPresetNames = Enumerable.Range(0, (int)probe.PresetCount)
                .Select(i => probe.PresetName((uint)i) ?? $"Preset {i + 1}")
                .ToList();
        }

        // Not every stream raises LibVLC's meta event reliably, so also check the title periodically.
        _nowPlayingTimer = new Timer(_ => CheckNowPlaying(), null, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(2));
    }

    /// <summary>LibVLC's built-in equalizer presets, in English.</summary>
    public IReadOnlyList<string> EqualizerPresetNames { get; }

    /// <summary>Applies one of LibVLC's equalizer presets, or turns the equalizer off with a negative index.</summary>
    public void SetEqualizerPreset(int index)
    {
        if (index < 0 || index >= EqualizerPresetNames.Count)
        {
            _player.UnsetEqualizer();
            _equalizer?.Dispose();
            _equalizer = null;
            return;
        }

        var equalizer = new Equalizer((uint)index);
        _player.SetEqualizer(equalizer);
        _equalizer?.Dispose();
        _equalizer = equalizer;
    }

    public int Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0, 100);
            _player.Volume = _volume;
        }
    }

    public void Play(string url)
    {
        var media = new Media(_libVlc, new Uri(url));
        media.MetaChanged += OnMetaChanged;

        Media? previous;
        lock (_nowPlayingLock)
        {
            previous = _media;
            _media = media;
        }

        ResetNowPlaying();
        _player.Play(media);

        if (previous is not null)
        {
            previous.MetaChanged -= OnMetaChanged;
            lock (_nowPlayingLock)
                previous.Dispose();
        }
    }

    public void Stop()
    {
        _player.Stop();
        ResetNowPlaying();
    }

    private void OnMetaChanged(object? sender, MediaMetaChangedEventArgs e)
    {
        if (e.MetadataType == MetadataType.NowPlaying)
            CheckNowPlaying();
    }

    private void CheckNowPlaying()
    {
        if (_disposed || !_player.IsPlaying)
            return;

        string? title;
        lock (_nowPlayingLock)
        {
            if (_media is null)
                return;

            title = Clean(_media.Meta(MetadataType.NowPlaying));
            if (title == _lastNowPlaying)
                return;
            _lastNowPlaying = title;
        }

        NowPlayingChanged?.Invoke(this, title);
    }

    private void ResetNowPlaying()
    {
        lock (_nowPlayingLock)
            _lastNowPlaying = null;

        NowPlayingChanged?.Invoke(this, null);
    }

    private static string? Clean(string? text)
    {
        var value = text?.Trim();
        return string.IsNullOrEmpty(value) || value is "-" ? null : value;
    }

    private void Raise(PlaybackState state) => StateChanged?.Invoke(this, state);

    public void Dispose()
    {
        _disposed = true;
        _nowPlayingTimer.Dispose();
        _player.Stop();
        _player.Dispose();
        _equalizer?.Dispose();
        lock (_nowPlayingLock)
        {
            if (_media is not null)
            {
                _media.MetaChanged -= OnMetaChanged;
                _media.Dispose();
                _media = null;
            }
        }
        _libVlc.Dispose();
    }
}
