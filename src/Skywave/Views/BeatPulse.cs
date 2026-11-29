using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace Skywave.Views;

/// <summary>
/// Makes its content beat with the bass of the music: a quick little grow on each kick,
/// then an easy fall back. Stays still when nothing is playing.
/// </summary>
public sealed class BeatPulse : Decorator
{
    public static readonly StyledProperty<ISpectrumSource?> SourceProperty =
        AvaloniaProperty.Register<BeatPulse, ISpectrumSource?>(nameof(Source));

    /// <summary>How much the content grows on a strong beat (0.06 = 6%).</summary>
    public static readonly StyledProperty<double> StrengthProperty =
        AvaloniaProperty.Register<BeatPulse, double>(nameof(Strength), 0.06);

    private const int Bands = 48;
    // The first bands of the analyzer's logarithmic scale cover roughly 40-150 Hz: kick drum and bass.
    private const int BassBands = 6;
    private const float Attack = 0.6f;
    private const float Release = 0.14f;

    private readonly DispatcherTimer _timer;
    private readonly float[] _bands = new float[Bands];
    private readonly ScaleTransform _scale = new(1, 1);
    private float _average;
    private float _pulse;

    public BeatPulse()
    {
        RenderTransform = _scale;
        RenderTransformOrigin = RelativePoint.Center;
        _timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) => Update();
    }

    public ISpectrumSource? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public double Strength
    {
        get => GetValue(StrengthProperty);
        set => SetValue(StrengthProperty, value);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _timer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _timer.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    private void Update()
    {
        // No work while the page or the window is hidden.
        if (!IsEffectivelyVisible || TopLevel.GetTopLevel(this) is not { IsVisible: true })
            return;

        var target = 0f;
        if (Source is not null && Source.GetSpectrum(_bands))
        {
            var bass = 0f;
            for (var i = 0; i < BassBands; i++)
                bass += _bands[i];
            bass /= BassBands;

            // A beat is the bass jumping above its recent average, so loud songs don't just sit big.
            _average += (bass - _average) * 0.05f;
            target = Math.Clamp((bass - _average * 0.92f) * 4.5f, 0f, 1f);
        }
        else
        {
            _average *= 0.9f;
        }

        var previous = _pulse;
        _pulse += (target - _pulse) * (target > _pulse ? Attack : Release);

        if (MathF.Abs(_pulse - previous) < 0.0005f && _pulse < 0.001f)
            return;

        var scale = 1 + _pulse * Strength;
        _scale.ScaleX = scale;
        _scale.ScaleY = scale;
    }
}
