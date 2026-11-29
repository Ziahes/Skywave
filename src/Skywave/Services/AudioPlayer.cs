using System.Runtime.InteropServices;
using LibVLCSharp.Shared;
using NAudio.Wave;
using Skywave.Services.Recognition;

namespace Skywave.Services;

public enum PlaybackState
{
    Stopped,
    Connecting,
    Playing,
    Error,
}

/// <summary>
/// Plays internet radio streams. LibVLC decodes the stream (with the equalizer and volume applied) and
/// hands the sound to Skywave, which plays it through NAudio and analyzes it for the visualizer.
/// Events are raised on a LibVLC thread.
/// </summary>
public sealed class AudioPlayer : IDisposable
{
    private const int SampleRate = 44100;
    private const int Channels = 2;
    private static readonly TimeSpan MaxBufferedAudio = TimeSpan.FromSeconds(2);

    private readonly LibVLC _libVlc;
    private readonly MediaPlayer _player;
    private readonly BufferedWaveProvider _buffer;
    private readonly WaveOutEvent _output;
    private readonly SpectrumAnalyzer _analyzer = new(SampleRate);
    private readonly AudioCapture _capture = new(SampleRate, 14);
    private readonly object _mediaLock = new();
    private byte[] _pcm = [];
    private Media? _media;
    private volatile bool _disposed;
    private int _volume = 70;
    private float _gain = 0.7f;
    private Equalizer? _equalizer;

    public event EventHandler<PlaybackState>? StateChanged;

    public AudioPlayer()
    {
        Core.Initialize();

        _libVlc = new LibVLC("--no-video");
        _player = new MediaPlayer(_libVlc);

        // Sound goes through Skywave: a buffer feeds the speakers, and the analyzer listens to what is
        // actually being played so the bars stay in time with the music.
        _buffer = new BufferedWaveProvider(new WaveFormat(SampleRate, 16, Channels))
        {
            BufferDuration = TimeSpan.FromSeconds(4),
            DiscardOnBufferOverflow = true,
            ReadFully = true,
        };
        _output = new WaveOutEvent { DesiredLatency = 150 };
        _output.Init(new AnalyzingWaveProvider(_buffer, _analyzer, _capture, () => _gain));
        _output.Play();

        _player.SetAudioFormat("S16N", SampleRate, Channels);
        _player.SetAudioCallbacks(OnAudioPlay, OnAudioPause, OnAudioResume, OnAudioFlush, OnAudioDrain);
        _player.SetVolumeCallback(OnAudioVolume);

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
            _gain = _volume / 100f;
            _player.Volume = _volume;
        }
    }

    /// <summary>
    /// Fills <paramref name="bars"/> with the current frequency levels (0 to 1).
    /// Returns false when nothing is playing.
    /// </summary>
    public bool GetSpectrum(Span<float> bars)
    {
        if (_disposed || !_player.IsPlaying)
            return false;

        // The analyzer hears the sound before the volume is applied, so the bars keep their size.
        _analyzer.GetBars(bars, 1f);
        return true;
    }

    /// <summary>
    /// The last seconds of what has actually been heard, at 16 kHz mono, for song recognition.
    /// Null until that much has played since the station started.
    /// </summary>
    public short[]? GetRecentAudio(int seconds) => _capture.GetRecent16k(seconds);

    public void Play(string url)
    {
        var media = new Media(_libVlc, new Uri(url));

        Media? previous;
        lock (_mediaLock)
        {
            previous = _media;
            _media = media;
        }

        ClearAudio();
        _player.Play(media);

        if (previous is not null)
        {
            lock (_mediaLock)
                previous.Dispose();
        }
    }

    public void Stop()
    {
        _player.Stop();
        ClearAudio();
    }

    private void ClearAudio()
    {
        _buffer.ClearBuffer();
        _analyzer.Clear();
        _capture.Clear();
    }

    // ── Audio callbacks (LibVLC thread) ─────────────────────────────────────

    private void OnAudioPlay(IntPtr data, IntPtr samples, uint count, long pts)
    {
        var bytes = (int)count * Channels * sizeof(short);
        if (bytes <= 0)
            return;

        if (_pcm.Length < bytes)
            _pcm = new byte[bytes];

        Marshal.Copy(samples, _pcm, 0, bytes);

        // Keep the delay short if the stream ever runs ahead of the speakers.
        if (_buffer.BufferedDuration > MaxBufferedAudio)
            _buffer.ClearBuffer();

        _buffer.AddSamples(_pcm, 0, bytes);
    }

    private void OnAudioPause(IntPtr data, long pts) { }

    private void OnAudioResume(IntPtr data, long pts) { }

    private void OnAudioFlush(IntPtr data, long pts) => ClearAudio();

    private void OnAudioDrain(IntPtr data) { }

    // Skywave applies the volume itself, after the analyzer, so the visualizer does not shrink with it.
    // Registering this callback stops LibVLC from changing the samples; the value it reports is ignored,
    // because LibVLC sends its own default again every time playback restarts.
    private void OnAudioVolume(IntPtr data, float volume, bool mute) { }

    private void Raise(PlaybackState state) => StateChanged?.Invoke(this, state);

    public void Dispose()
    {
        _disposed = true;
        _player.Stop();
        _player.Dispose();
        _equalizer?.Dispose();
        lock (_mediaLock)
        {
            _media?.Dispose();
            _media = null;
        }
        _libVlc.Dispose();
        _output.Stop();
        _output.Dispose();
    }

    /// <summary>
    /// Passes audio to the speakers: the analyzer hears it first, then the volume is applied.
    /// </summary>
    private sealed class AnalyzingWaveProvider(
        IWaveProvider source, SpectrumAnalyzer analyzer, AudioCapture capture, Func<float> gain) : IWaveProvider
    {
        public WaveFormat WaveFormat => source.WaveFormat;

        public int Read(byte[] buffer, int offset, int count)
        {
            var read = source.Read(buffer, offset, count);
            if (read <= 0)
                return read;

            var samples = MemoryMarshal.Cast<byte, short>(buffer.AsSpan(offset, read));
            analyzer.AddStereoSamples(samples);
            capture.AddStereo(samples);

            var level = gain();
            if (level < 0.999f)
            {
                for (var i = 0; i < samples.Length; i++)
                    samples[i] = (short)(samples[i] * level);
            }

            return read;
        }
    }
}
