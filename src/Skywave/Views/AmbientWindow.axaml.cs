using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace Skywave.Views;

/// <summary>
/// Full-screen Now playing: big artwork, the song, a drifting background and the visualizer.
/// The controls and the mouse pointer show up when the mouse moves and hide again by themselves.
/// </summary>
public partial class AmbientWindow : Window
{
    private static readonly TimeSpan IdleTime = TimeSpan.FromSeconds(3);

    private readonly DispatcherTimer _drift;
    private readonly DispatcherTimer _idle;
    private readonly ScaleTransform _scale = new(1.15, 1.15);
    private readonly TranslateTransform _move = new();
    private readonly DateTime _started = DateTime.UtcNow;
    private Point? _lastPointer;

    public AmbientWindow()
    {
        InitializeComponent();

        Backdrop.RenderTransform = new TransformGroup { Children = { _scale, _move } };
        Backdrop.RenderTransformOrigin = RelativePoint.Center;

        // The background moves very slowly, so 20 updates a second are plenty.
        _drift = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(50) };
        _drift.Tick += (_, _) => Drift();

        _idle = new DispatcherTimer { Interval = IdleTime };
        _idle.Tick += (_, _) => HideControls();

        AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        _drift.Start();
        ShowControls();
    }

    protected override void OnClosed(EventArgs e)
    {
        _drift.Stop();
        _idle.Stop();
        base.OnClosed(e);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        // Some systems send small "moves" without the mouse moving; ignore those.
        var point = e.GetPosition(this);
        if (_lastPointer is { } last && Math.Abs(point.X - last.X) < 2 && Math.Abs(point.Y - last.Y) < 2)
            return;

        _lastPointer = point;
        ShowControls();
    }

    private void Drift()
    {
        var t = (DateTime.UtcNow - _started).TotalSeconds;
        var zoom = 1.18 + 0.07 * Math.Sin(t * 0.09);
        _scale.ScaleX = zoom;
        _scale.ScaleY = zoom;
        _move.X = 70 * Math.Sin(t * 0.05);
        _move.Y = 45 * Math.Cos(t * 0.037);
    }

    private void ShowControls()
    {
        ControlsBar.Opacity = 1;
        ControlsBar.IsHitTestVisible = true;
        Cursor = Cursor.Default;
        _idle.Stop();
        _idle.Start();
    }

    private void HideControls()
    {
        _idle.Stop();

        // Keep them while the mouse is over them, for example while dragging the volume.
        if (ControlsBar.IsPointerOver)
        {
            _idle.Start();
            return;
        }

        ControlsBar.Opacity = 0;
        ControlsBar.IsHitTestVisible = false;
        Cursor = new Cursor(StandardCursorType.None);
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
        }
    }

    private void OnExitClick(object? sender, RoutedEventArgs e) => Close();
}
