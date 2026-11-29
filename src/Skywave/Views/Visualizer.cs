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

/// <summary>How the visualizer draws the music.</summary>
public enum VisualizerStyle
{
    /// <summary>Bars rising from the bottom.</summary>
    Bars,
    /// <summary>Bars growing up and down from the middle.</summary>
    Mirror,
    /// <summary>A smooth filled wave.</summary>
    Wave,
    /// <summary>Segmented bars with a slowly falling peak, like an old stereo.</summary>
    Led,
    /// <summary>Circles that grow and glow.</summary>
    Dots,
}

/// <summary>
/// Animated frequency levels that follow the music. Levels rise quickly and fall slowly,
/// and settle down when nothing is playing. Every visualizer follows <see cref="GlobalStyle"/>
/// unless it has its own <see cref="DrawStyle"/>.
/// </summary>
public sealed class Visualizer : Control
{
    public static readonly StyledProperty<ISpectrumSource?> SourceProperty =
        AvaloniaProperty.Register<Visualizer, ISpectrumSource?>(nameof(Source));

    public static readonly StyledProperty<int> BarCountProperty =
        AvaloniaProperty.Register<Visualizer, int>(nameof(BarCount), 36);

    public static readonly StyledProperty<IBrush?> BarBrushProperty =
        AvaloniaProperty.Register<Visualizer, IBrush?>(nameof(BarBrush));

    /// <summary>A fixed style for this visualizer (used by the previews in the settings).</summary>
    public static readonly StyledProperty<VisualizerStyle?> DrawStyleProperty =
        AvaloniaProperty.Register<Visualizer, VisualizerStyle?>(nameof(DrawStyle));

    /// <summary>Shows made-up music when there is nothing to show, for previews.</summary>
    public static readonly StyledProperty<bool> DemoProperty =
        AvaloniaProperty.Register<Visualizer, bool>(nameof(Demo));

    private const double Gap = 3;
    private const float Rise = 0.55f;
    private const float Fall = 0.12f;
    private const float PeakFall = 0.012f;

    private static VisualizerStyle _globalStyle = VisualizerStyle.Bars;
    private static event Action? GlobalStyleChanged;

    private readonly DispatcherTimer _timer;
    private readonly DateTime _started = DateTime.UtcNow;
    private float[] _targets = [];
    private float[] _levels = [];
    private float[] _peaks = [];

    public Visualizer()
    {
        _timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(33) };
        _timer.Tick += (_, _) => Update();
    }

    /// <summary>The style every visualizer in the app uses.</summary>
    public static VisualizerStyle GlobalStyle
    {
        get => _globalStyle;
        set
        {
            if (_globalStyle == value)
                return;
            _globalStyle = value;
            GlobalStyleChanged?.Invoke();
        }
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

    public VisualizerStyle? DrawStyle
    {
        get => GetValue(DrawStyleProperty);
        set => SetValue(DrawStyleProperty, value);
    }

    public bool Demo
    {
        get => GetValue(DemoProperty);
        set => SetValue(DemoProperty, value);
    }

    private VisualizerStyle CurrentStyle => DrawStyle ?? _globalStyle;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        GlobalStyleChanged += InvalidateVisual;
        _timer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _timer.Stop();
        GlobalStyleChanged -= InvalidateVisual;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DrawStyleProperty)
            InvalidateVisual();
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
            _peaks = new float[count];
        }

        if (Source is null || !Source.GetSpectrum(_targets))
        {
            if (Demo)
                FillDemo(_targets);
            else
                Array.Clear(_targets);
        }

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

            var peak = MathF.Max(next, _peaks[i] - PeakFall);
            if (MathF.Abs(peak - _peaks[i]) > 0.001f)
                changed = true;
            _peaks[i] = peak;
        }

        if (changed)
            InvalidateVisual();
    }

    /// <summary>Lively made-up levels: stronger bass, moving waves.</summary>
    private void FillDemo(Span<float> bars)
    {
        var t = (float)(DateTime.UtcNow - _started).TotalSeconds;
        for (var i = 0; i < bars.Length; i++)
        {
            var x = (float)i / Math.Max(1, bars.Length - 1);
            var bass = (1 - x) * 0.35f * (0.6f + 0.4f * MathF.Sin(t * 5.2f));
            var wave = 0.25f + 0.2f * MathF.Sin(t * 2.3f + i * 0.55f) + 0.12f * MathF.Sin(t * 3.7f - i * 0.3f);
            bars[i] = Math.Clamp(bass + wave, 0.03f, 1f);
        }
    }

    public override void Render(DrawingContext context)
    {
        if (_levels.Length == 0)
            return;

        var brush = BarBrush ?? Brushes.SteelBlue;
        var width = Bounds.Width;
        var height = Bounds.Height;
        if (width <= 0 || height <= 0)
            return;

        switch (CurrentStyle)
        {
            case VisualizerStyle.Mirror:
                DrawMirror(context, brush, width, height);
                break;
            case VisualizerStyle.Wave:
                DrawWave(context, brush, width, height);
                break;
            case VisualizerStyle.Led:
                DrawLed(context, brush, width, height);
                break;
            case VisualizerStyle.Dots:
                DrawDots(context, brush, width, height);
                break;
            default:
                DrawBars(context, brush, width, height);
                break;
        }
    }

    private double BarWidth(double width) =>
        Math.Max(1, (width - Gap * (_levels.Length - 1)) / _levels.Length);

    private void DrawBars(DrawingContext context, IBrush brush, double width, double height)
    {
        var barWidth = BarWidth(width);
        var radius = Math.Min(2, barWidth / 2);

        for (var i = 0; i < _levels.Length; i++)
        {
            var barHeight = Math.Max(2, _levels[i] * height);
            var rect = new Rect(i * (barWidth + Gap), height - barHeight, barWidth, barHeight);
            context.DrawRectangle(brush, null, rect, radius, radius);
        }
    }

    private void DrawMirror(DrawingContext context, IBrush brush, double width, double height)
    {
        var barWidth = BarWidth(width);
        var radius = Math.Min(2, barWidth / 2);
        var middle = height / 2;

        for (var i = 0; i < _levels.Length; i++)
        {
            var barHeight = Math.Max(2, _levels[i] * height);
            var rect = new Rect(i * (barWidth + Gap), middle - barHeight / 2, barWidth, barHeight);
            context.DrawRectangle(brush, null, rect, radius, radius);
        }
    }

    private void DrawWave(DrawingContext context, IBrush brush, double width, double height)
    {
        var count = _levels.Length;
        var points = new Point[count];
        for (var i = 0; i < count; i++)
        {
            var x = count == 1 ? width / 2 : i * width / (count - 1);
            var y = height - Math.Max(1.5, _levels[i] * height * 0.95);
            points[i] = new Point(x, y);
        }

        var fill = new StreamGeometry();
        using (var g = fill.Open())
        {
            g.BeginFigure(new Point(0, height), true);
            g.LineTo(points[0]);
            SmoothCurve(g, points);
            g.LineTo(new Point(width, height));
            g.EndFigure(true);
        }

        var line = new StreamGeometry();
        using (var g = line.Open())
        {
            g.BeginFigure(points[0], false);
            SmoothCurve(g, points);
            g.EndFigure(false);
        }

        using (context.PushOpacity(0.35))
            context.DrawGeometry(brush, null, fill);
        context.DrawGeometry(null, new Pen(brush, 2.5, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), line);
    }

    /// <summary>A smooth curve through the middle of each pair of points.</summary>
    private static void SmoothCurve(StreamGeometryContext g, Point[] points)
    {
        for (var i = 1; i < points.Length; i++)
        {
            var mid = new Point((points[i - 1].X + points[i].X) / 2, (points[i - 1].Y + points[i].Y) / 2);
            g.QuadraticBezierTo(points[i - 1], mid);
        }

        g.LineTo(points[^1]);
    }

    private void DrawLed(DrawingContext context, IBrush brush, double width, double height)
    {
        var barWidth = BarWidth(width);
        var segment = Math.Max(2, height / 16);
        var gap = Math.Max(1, segment * 0.45);
        var total = Math.Max(1, (int)((height + gap) / (segment + gap)));

        for (var i = 0; i < _levels.Length; i++)
        {
            var x = i * (barWidth + Gap);
            var lit = (int)Math.Round(_levels[i] * total);

            for (var s = 0; s < total; s++)
            {
                var rect = new Rect(x, height - (s + 1) * segment - s * gap, barWidth, segment);
                if (s < lit)
                {
                    context.DrawRectangle(brush, null, rect, 1, 1);
                }
                else
                {
                    using (context.PushOpacity(0.1))
                        context.DrawRectangle(brush, null, rect, 1, 1);
                }
            }

            // The peak hangs on for a moment and then drops slowly.
            var peak = Math.Min(total, (int)Math.Round(_peaks[i] * total));
            if (peak > lit)
            {
                var s = peak - 1;
                using (context.PushOpacity(0.8))
                    context.DrawRectangle(brush, null, new Rect(x, height - (s + 1) * segment - s * gap, barWidth, segment), 1, 1);
            }
        }
    }

    private void DrawDots(DrawingContext context, IBrush brush, double width, double height)
    {
        var slot = width / _levels.Length;
        var maxRadius = Math.Max(1.5, Math.Min(slot * 0.5, height * 0.5));
        var middle = height / 2;

        for (var i = 0; i < _levels.Length; i++)
        {
            var level = Math.Clamp(_levels[i], 0f, 1f);
            var radius = Math.Max(1.5, level * maxRadius);
            var center = new Point(i * slot + slot / 2, middle);
            using (context.PushOpacity(0.3 + 0.7 * level))
                context.DrawEllipse(brush, null, center, radius, radius);
        }
    }
}
