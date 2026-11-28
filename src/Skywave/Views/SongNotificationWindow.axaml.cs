using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Threading;

namespace Skywave.Views;

/// <summary>What the song notice shows.</summary>
public sealed record SongNotification(string Header, string Title, string StationName, Bitmap? Logo, string Initial)
{
    public bool HasLogo => Logo is not null;
}

/// <summary>
/// A small card in the corner of the screen that announces a new song, then hides itself.
/// </summary>
public partial class SongNotificationWindow : Window
{
    private static readonly TimeSpan VisibleTime = TimeSpan.FromSeconds(5);

    private readonly DispatcherTimer _hideTimer;

    /// <summary>Raised when the user clicks the notice.</summary>
    public event EventHandler? Clicked;

    public SongNotificationWindow()
    {
        InitializeComponent();

        _hideTimer = new DispatcherTimer { Interval = VisibleTime };
        _hideTimer.Tick += (_, _) =>
        {
            _hideTimer.Stop();
            Hide();
        };
    }

    public void ShowSong(SongNotification notification, PixelPoint position)
    {
        DataContext = notification;
        Position = position;
        Show();

        _hideTimer.Stop();
        _hideTimer.Start();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        // Keep the window around for the next song; it is only really closed when Skywave exits.
        if (e.CloseReason == WindowCloseReason.WindowClosing)
        {
            e.Cancel = true;
            Hide();
        }

        base.OnClosing(e);
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _hideTimer.Stop();
        Hide();
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}
