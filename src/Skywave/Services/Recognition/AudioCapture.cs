namespace Skywave.Services.Recognition;

/// <summary>
/// Remembers the last few seconds of what Skywave is playing, mixed down to mono, and hands
/// them out resampled to 16 kHz for song recognition. Samples arrive on the audio thread.
/// </summary>
public sealed class AudioCapture
{
    private const int TapsPerSide = 32;
    private const double CutoffHz = 7200;

    private readonly int _sourceRate;
    private readonly float[] _ring;
    private readonly object _lock = new();
    private int _position;
    private long _captured;

    public AudioCapture(int sourceRate, int seconds)
    {
        _sourceRate = sourceRate;
        _ring = new float[sourceRate * seconds];
    }

    /// <summary>Adds interleaved 16-bit stereo samples.</summary>
    public void AddStereo(ReadOnlySpan<short> samples)
    {
        lock (_lock)
        {
            for (var i = 0; i + 1 < samples.Length; i += 2)
            {
                _ring[_position] = (samples[i] + samples[i + 1]) * 0.5f;
                _position = (_position + 1) % _ring.Length;
            }

            _captured += samples.Length / 2;
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            Array.Clear(_ring);
            _position = 0;
            _captured = 0;
        }
    }

    /// <summary>
    /// The last <paramref name="seconds"/> of audio at 16 kHz, or null when not that much
    /// has been heard since the station started.
    /// </summary>
    public short[]? GetRecent16k(int seconds)
    {
        // A little extra on both sides feeds the resampling filter.
        var needed = seconds * _sourceRate + TapsPerSide * 4;
        float[] source;

        lock (_lock)
        {
            if (_captured < needed || needed > _ring.Length)
                return null;

            source = new float[needed];
            var start = (_position - needed + _ring.Length) % _ring.Length;
            for (var i = 0; i < needed; i++)
                source[i] = _ring[(start + i) % _ring.Length];
        }

        return Resample(source, seconds);
    }

    /// <summary>
    /// Windowed-sinc resampling to 16 kHz, with a low-pass filter against aliasing. The filter
    /// phases repeat every few output samples, so their coefficients are computed once.
    /// </summary>
    private short[] Resample(float[] source, int seconds)
    {
        var targetRate = ShazamSignature.SampleRate;
        var outputLength = seconds * targetRate;
        var output = new short[outputLength];
        var step = (double)_sourceRate / targetRate;
        var period = targetRate / Gcd(_sourceRate, targetRate);
        var coefficients = BuildFilter(step, period);
        const int offset = TapsPerSide * 2; // start inside the buffer so every tap has data

        for (var n = 0; n < outputLength; n++)
        {
            var center = offset + n * step;
            var first = (int)Math.Floor(center) - TapsPerSide + 1;
            var taps = coefficients[n % period];
            double sum = 0;

            for (var j = 0; j < taps.Length; j++)
                sum += source[first + j] * taps[j];

            output[n] = (short)Math.Clamp(Math.Round(sum), short.MinValue, short.MaxValue);
        }

        return output;
    }

    private double[][] BuildFilter(double step, int period)
    {
        var cutoff = CutoffHz / _sourceRate; // cycles per source sample
        var filter = new double[period][];

        for (var phase = 0; phase < period; phase++)
        {
            var center = phase * step;
            var first = (int)Math.Floor(center) - TapsPerSide + 1;
            var taps = new double[TapsPerSide * 2];

            for (var j = 0; j < taps.Length; j++)
            {
                var x = center - (first + j);
                var sinc = Math.Abs(x) < 1e-12 ? 2 * cutoff : Math.Sin(2 * Math.PI * cutoff * x) / (Math.PI * x);
                var position = (x + TapsPerSide) / (TapsPerSide * 2);
                var window = 0.42 - 0.5 * Math.Cos(2 * Math.PI * position) + 0.08 * Math.Cos(4 * Math.PI * position);
                taps[j] = sinc * window;
            }

            filter[phase] = taps;
        }

        return filter;
    }

    private static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);
}
