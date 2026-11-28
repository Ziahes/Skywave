using NAudio.Dsp;

namespace Skywave.Services;

/// <summary>
/// Keeps the last moment of audio and turns it into frequency bars for the visualizer.
/// Samples arrive on the audio thread; bars are read from the UI thread.
/// </summary>
public sealed class SpectrumAnalyzer
{
    private const int FftSize = 2048;
    private const int FftPower = 11; // 2^11 = 2048
    private const float MinFrequency = 40f;
    private const float MaxFrequency = 16000f;
    private const float FloorDb = -78f;
    private const float RangeDb = 66f;

    private readonly float[] _ring = new float[FftSize];
    private readonly Complex[] _fft = new Complex[FftSize];
    private readonly float[] _window = new float[FftSize];
    private readonly object _lock = new();
    private readonly int _sampleRate;
    private int _position;

    public SpectrumAnalyzer(int sampleRate)
    {
        _sampleRate = sampleRate;
        for (var i = 0; i < FftSize; i++)
            _window[i] = (float)FastFourierTransform.HannWindow(i, FftSize);
    }

    /// <summary>Adds interleaved 16-bit stereo samples, mixed down to mono.</summary>
    public void AddStereoSamples(ReadOnlySpan<short> samples)
    {
        lock (_lock)
        {
            for (var i = 0; i + 1 < samples.Length; i += 2)
            {
                _ring[_position] = (samples[i] + samples[i + 1]) / 65536f;
                _position = (_position + 1) % FftSize;
            }
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            Array.Clear(_ring);
            _position = 0;
        }
    }

    /// <summary>
    /// Fills <paramref name="bars"/> with levels from 0 to 1, spread on a logarithmic frequency scale.
    /// <paramref name="gain"/> compensates for the user's volume so the bars do not shrink with it.
    /// </summary>
    public void GetBars(Span<float> bars, float gain)
    {
        lock (_lock)
        {
            for (var i = 0; i < FftSize; i++)
            {
                var sample = _ring[(_position + i) % FftSize];
                _fft[i].X = sample * _window[i] * gain;
                _fft[i].Y = 0;
            }
        }

        FastFourierTransform.FFT(true, FftPower, _fft);

        var binWidth = (float)_sampleRate / FftSize;
        var ratio = MaxFrequency / MinFrequency;

        for (var bar = 0; bar < bars.Length; bar++)
        {
            var low = MinFrequency * MathF.Pow(ratio, (float)bar / bars.Length);
            var high = MinFrequency * MathF.Pow(ratio, (float)(bar + 1) / bars.Length);

            var first = Math.Clamp((int)(low / binWidth), 1, FftSize / 2 - 1);
            var last = Math.Clamp((int)(high / binWidth), first, FftSize / 2 - 1);

            var peak = 0f;
            for (var bin = first; bin <= last; bin++)
            {
                var magnitude = MathF.Sqrt(_fft[bin].X * _fft[bin].X + _fft[bin].Y * _fft[bin].Y);
                peak = MathF.Max(peak, magnitude);
            }

            // Treble carries less energy than bass; tilt it up a little so the bars look balanced.
            peak *= 1f + bar * 3f / bars.Length;

            var db = 20f * MathF.Log10(peak + 1e-9f);
            bars[bar] = Math.Clamp((db - FloorDb) / RangeDb, 0f, 1f);
        }
    }
}
