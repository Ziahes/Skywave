namespace Skywave.Services;

/// <summary>
/// Evens out the volume between stations: it measures how loud the station has been over the last
/// few seconds and slowly turns it up or down towards the same level. A soft limiter keeps loud
/// peaks from distorting. Runs on the audio output thread.
/// </summary>
public sealed class LoudnessLeveler(int sampleRate, int channels)
{
    // Around -16 dBFS RMS: comfortable, with room for peaks.
    private const float TargetRms = 0.16f;
    private const float MinGain = 0.4f;   // about -8 dB
    private const float MaxGain = 3.2f;   // about +10 dB
    private const float SilenceRms = 0.003f;
    private const float SlowSeconds = 3f;
    private const float FastSeconds = 0.6f;
    private const float WarmUpSeconds = 3f;
    private const float GainGlideSeconds = 0.5f;
    private const float LimitStart = 26000f;

    private float _meanSquare = TargetRms * TargetRms;
    private float _gain = 1f;
    private float _heardSeconds;
    private volatile bool _resetRequested = true;

    /// <summary>When off, only the user's volume is applied.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Starts measuring again, for a new station. Safe to call from any thread.</summary>
    public void Reset() => _resetRequested = true;

    /// <summary>Applies the levelling and the user's volume to interleaved 16-bit samples.</summary>
    public void Process(Span<short> samples, float volume)
    {
        if (samples.Length == 0)
            return;

        if (_resetRequested)
        {
            _resetRequested = false;
            _meanSquare = TargetRms * TargetRms;
            _gain = 1f;
            _heardSeconds = 0;
        }

        var start = _gain;
        var end = 1f;

        if (Enabled)
        {
            double sum = 0;
            foreach (var s in samples)
            {
                var x = s / 32768f;
                sum += x * x;
            }

            var blockSquare = (float)(sum / samples.Length);
            var seconds = (float)samples.Length / (sampleRate * channels);

            // Silence and very quiet moments don't count, or the level would rise during pauses.
            if (MathF.Sqrt(blockSquare) > SilenceRms)
            {
                // Quick at first so a new station is levelled within a moment, then slow and steady.
                var timeConstant = _heardSeconds < WarmUpSeconds ? FastSeconds : SlowSeconds;
                var alpha = 1f - MathF.Exp(-seconds / timeConstant);
                _meanSquare += (blockSquare - _meanSquare) * alpha;
                _heardSeconds += seconds;
            }

            var target = Math.Clamp(TargetRms / MathF.Sqrt(MathF.Max(_meanSquare, 1e-8f)), MinGain, MaxGain);
            end = _gain + (target - _gain) * MathF.Min(1f, seconds / GainGlideSeconds);
        }

        _gain = end;

        if (!Enabled && volume >= 0.999f && start >= 0.999f)
            return;

        // Glide from the previous gain to the new one across the block, so there are no clicks.
        var step = (end - start) / samples.Length;
        var gain = start;
        for (var i = 0; i < samples.Length; i++)
        {
            gain += step;
            var value = samples[i] * gain * volume;
            samples[i] = Limit(value);
        }
    }

    /// <summary>Soft limiter: untouched up to a point, then gently squeezed below full scale.</summary>
    private static short Limit(float value)
    {
        var magnitude = MathF.Abs(value);
        if (magnitude <= LimitStart)
            return (short)value;

        const float room = 32767f - LimitStart;
        var over = magnitude - LimitStart;
        var squeezed = LimitStart + room * (over / (over + room));
        return (short)(value < 0 ? -squeezed : squeezed);
    }
}
