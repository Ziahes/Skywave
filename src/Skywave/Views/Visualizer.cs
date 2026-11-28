using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace Skywave.Views;

/// <summary>Something that can provide frequency levels from 0 to 1.</summary>
public interface ISpectrumSource
{
    /// <summary>Fills the bars and returns true, or returns false when there is nothing to show.</summary>
    bool GetSpectrum(Span<float> bars);
}

/// <summary>
/// Animated frequency bars that follow the music. Bars rise quickly and fall slowly,
/// and settle into a thin line when nothing is playing.
/// </summary>
public sealed class Visualizer : Control
{
    public static readonly StyledProperty<ISpectrumSource?> SourceProperty =
        AvaloniaProperty.Register<Visualizer, ISpectrumSource?>(nameof(Source));

    public static readonly StyledProperty<int> BarCountProperty =
        AvaloniaProperty.Register<Visualizer, int>(nameof(BarCount), 36);

    public static readonly StyledProperty<IBrush?> BarBrushProperty =
        AvaloniaProperty.Register<Visualizer, IBrush?>(nameof(BarBrush));

    private const double Gap = 3;
    private const float Rise = 0.55f;
    private const float Fall = 0.12f;

    private readonly DispatcherTimer _timer;
    private float[] _targets = [];
    private float[] _levels = [];

    public Visualizer()
    {
        _timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(33) };
        _timer.Tick += (_, _) => Update();
    }

    public ISpectrumSource? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public int BarCount
    {
        get => GetValue(BarCountProperty);
        set => SetValue(BarCountProperty, value);
    }

    public IBrush? BarBrush
    {
        get => GetValue(BarBrushProperty);
        set => SetValue(BarBrushProperty, value);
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
        // No need to animate while the window is hidden in the tray.
        if (!IsEffectivelyVisible || TopLevel.GetTopLevel(this) is not { IsVisible: true })
            return;

        var count = Math.Max(1, BarCount);
        if (_levels.Length != count)
        {
            _levels = new float[count];
            _targets = new float[count];
        }

        if (Source is null || !Source.GetSpectrum(_targets))
            Array.Clear(_targets);

        var changed = false;
        for (var i = 0; i < count; i++)
        {
            var target = _targets[i];
            var current = _levels[i];
            var next = target > current
                ? current + (target - current) * Rise
                : current - (current - target) * Fall;

            if (MathF.Abs(next - current) > 0.001f)
                changed = true;

            _levels[i] = next;
        }

        if (changed)
            InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        var count = _levels.Length;
        if (count == 0)
            return;

        var brush = BarBrush ?? Brushes.SteelBlue;
        var width = Bounds.Width;
        var height = Bounds.Height;
        var barWidth = Math.Max(1, (width - Gap * (count - 1)) / count);
        var radius = Math.Min(2, barWidth / 2);

        for (var i = 0; i < count; i++)
        {
            var barHeight = Math.Max(2, _levels[i] * height);
            var x = i * (barWidth + Gap);
            var rect = new Rect(x, height - barHeight, barWidth, barHeight);
            context.DrawRectangle(brush, null, rect, radius, radius);
        }
    }
}
