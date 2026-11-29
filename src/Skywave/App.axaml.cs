using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Threading;
using Skywave.Models;
using Skywave.Services;
using Skywave.ViewModels;
using Skywave.Views;

namespace Skywave;

public partial class App : Application
{
    private const int MaxTooltipLength = 120;
    private const string DiscordApplicationId = "1576298550047019078";

    private MainWindowViewModel? _viewModel;
    private MainWindow? _window;
    private MiniPlayerWindow? _miniPlayer;
    private SongNotificationWindow? _notification;
    private MediaKeyListener? _mediaKeys;
    private DiscordPresence? _discord;
    private string? _discordStationId;
    private DateTimeOffset _discordStartedAt;
    private NativeMenuItem? _miniItem;
    private TrayIcon? _trayIcon;
    private NativeMenuItem? _showItem;
    private NativeMenuItem? _playItem;
    private NativeMenuItem? _exitItem;
    private AmbientWindow? _ambient;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var viewModel = new MainWindowViewModel();
            _viewModel = viewModel;
            _window = new MainWindow { DataContext = viewModel };
            viewModel.CopyText = async text =>
            {
                if (_window?.Clipboard is { } clipboard)
                    await clipboard.SetTextAsync(text);
            };
            desktop.MainWindow = _window;

            viewModel.MiniPlayerRequested += (_, _) => ShowMiniPlayer();
            viewModel.AmbientRequested += (_, _) => ShowAmbient();
            viewModel.MainWindowRequested += (_, _) => ShowWindow();
            viewModel.SongStarted += (_, song) => ShowSongNotification(song);
            viewModel.UpdateReadyToInstall += launch =>
            {
                // If starting the update fails, the error goes back to the settings screen and Skywave stays open.
                launch();
                desktop.Shutdown();
            };

            _discord = new DiscordPresence(DiscordApplicationId);
            _discord.SetEnabled(viewModel.DiscordPresence);
            UpdateDiscord();

            if (OperatingSystem.IsWindows())
            {
                _mediaKeys = new MediaKeyListener();
                _mediaKeys.KeyPressed += (_, key) => Dispatcher.UIThread.Post(() => viewModel.HandleMediaKey(key));
            }

            CreateTrayIcon(desktop);

            desktop.Exit += (_, _) =>
            {
                _trayIcon?.Dispose();
                _mediaKeys?.Dispose();
                _discord?.Dispose();
                viewModel.Dispose();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void CreateTrayIcon(IClassicDesktopStyleApplicationLifetime desktop)
    {
        _showItem = new NativeMenuItem();
        _showItem.Click += (_, _) => ShowWindow();

        _miniItem = new NativeMenuItem();
        _miniItem.Click += (_, _) => ShowMiniPlayer();

        _playItem = new NativeMenuItem();
        _playItem.Click += (_, _) => _viewModel?.TogglePlaybackCommand.Execute(null);

        _exitItem = new NativeMenuItem();
        _exitItem.Click += (_, _) => desktop.Shutdown();

        var menu = new NativeMenu();
        menu.Items.Add(_showItem);
        menu.Items.Add(_miniItem);
        menu.Items.Add(_playItem);
        menu.Items.Add(new NativeMenuItemSeparator());
        menu.Items.Add(_exitItem);

        _trayIcon = new TrayIcon
        {
            Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://Skywave/Assets/skywave.ico"))),
            Menu = menu,
            IsVisible = true,
        };
        _trayIcon.Clicked += (_, _) => ShowWindow();

        TrayIcon.SetIcons(this, new TrayIcons { _trayIcon });

        if (_viewModel is not null)
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;

        UpdateTray();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(MainWindowViewModel.Text)
            or nameof(MainWindowViewModel.IsPlaying)
            or nameof(MainWindowViewModel.CurrentStationName)
            or nameof(MainWindowViewModel.NowPlaying)
            or nameof(MainWindowViewModel.PlaybackState))
        {
            UpdateTray();
        }

        if (e.PropertyName is nameof(MainWindowViewModel.IsPlaying)
            or nameof(MainWindowViewModel.CurrentStation)
            or nameof(MainWindowViewModel.NowPlaying)
            or nameof(MainWindowViewModel.PlaybackState)
            or nameof(MainWindowViewModel.DiscordPresence))
        {
            UpdateDiscord();
        }
    }

    private void UpdateDiscord()
    {
        if (_viewModel is null || _discord is null)
            return;

        _discord.SetEnabled(_viewModel.DiscordPresence);

        if (_viewModel.CurrentStation is not { } station || _viewModel.PlaybackState != Services.PlaybackState.Playing)
        {
            _discordStationId = null;
            _discord.Update(null);
            return;
        }

        // The elapsed time counts from when this station started playing.
        if (_discordStationId != station.StationUuid)
        {
            _discordStationId = station.StationUuid;
            _discordStartedAt = DateTimeOffset.UtcNow;
        }

        var logo = station.Favicon?.Trim();
        var logoUrl = logo is { Length: < 256 } && logo.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            ? logo
            : null;

        _discord.Update(new PresenceInfo(station.DisplayName, _viewModel.NowPlaying, logoUrl, _discordStartedAt));
    }

    private void UpdateTray()
    {
        if (_viewModel is null || _trayIcon is null)
            return;

        var text = _viewModel.Text;
        _showItem!.Header = text.TrayShow;
        _miniItem!.Header = text.MiniPlayer;
        _playItem!.Header = _viewModel.IsPlaying ? text.TrayStop : text.TrayPlay;
        _playItem.IsEnabled = _viewModel.HasCurrentStation;
        _exitItem!.Header = text.TrayExit;

        var tooltip = "Skywave";
        if (_viewModel.HasCurrentStation)
        {
            tooltip += " — " + _viewModel.CurrentStationName;
            if (_viewModel.HasNowPlaying)
                tooltip += "\n♪ " + _viewModel.NowPlaying;
        }

        _trayIcon.ToolTipText = tooltip.Length > MaxTooltipLength ? tooltip[..(MaxTooltipLength - 1)] + "…" : tooltip;
    }

    private void ShowMiniPlayer()
    {
        if (_viewModel is not { } viewModel)
            return;

        if (_miniPlayer is null)
        {
            _miniPlayer = new MiniPlayerWindow { DataContext = viewModel };
            _miniPlayer.Position = InitialMiniPlayerPosition(_miniPlayer);
            _miniPlayer.PositionChanged += (_, e) =>
            {
                viewModel.MiniPlayerX = e.Point.X;
                viewModel.MiniPlayerY = e.Point.Y;
            };
        }

        _window?.Hide();
        _miniPlayer.Show();
        _miniPlayer.Activate();
    }

    /// <summary>Opens ambient mode full screen on the monitor where the main window is.</summary>
    private void ShowAmbient()
    {
        if (_viewModel is null || _window is null)
            return;

        if (_ambient is not null)
        {
            _ambient.Activate();
            return;
        }

        var screen = _window.Screens.ScreenFromWindow(_window) ?? _window.Screens.Primary;
        _ambient = new AmbientWindow { DataContext = _viewModel };
        if (screen is not null)
        {
            _ambient.Position = screen.Bounds.TopLeft;
            _ambient.Width = screen.Bounds.Width / screen.Scaling;
            _ambient.Height = screen.Bounds.Height / screen.Scaling;
        }

        _ambient.WindowState = WindowState.FullScreen;
        _ambient.Closed += (_, _) =>
        {
            _ambient = null;
            _window?.Activate();
        };
        _ambient.Show();
    }

    private void ShowSongNotification(SongEntry song)
    {
        if (_viewModel is not { ShowSongNotifications: true } viewModel)
            return;

        // Only when the main window is out of sight.
        if (_window is { IsVisible: true } && _window.WindowState != WindowState.Minimized)
            return;

        if (_notification is null)
        {
            _notification = new SongNotificationWindow();
            _notification.Clicked += (_, _) => ShowWindow();
        }

        var station = viewModel.CurrentStation;
        var content = new SongNotification(
            viewModel.Text.NowPlayingHeader,
            song.Title,
            song.StationName,
            station?.Logo,
            station?.Initial ?? "♪");

        _notification.ShowSong(content, NotificationPosition(_notification));
    }

    private PixelPoint NotificationPosition(Window notification)
    {
        var screen = notification.Screens.Primary ?? notification.Screens.All.FirstOrDefault();
        if (screen is null)
            return new PixelPoint(100, 100);

        var area = screen.WorkingArea;
        var width = (int)(notification.Width * screen.Scaling);
        var height = (int)(notification.Height * screen.Scaling);
        var margin = (int)(16 * screen.Scaling);

        // Sit just above the mini player when it is open, so they never overlap.
        if (_miniPlayer is { IsVisible: true } mini)
        {
            var miniWidth = (int)(mini.Width * screen.Scaling);
            var x = mini.Position.X + miniWidth - width;
            var y = mini.Position.Y - height - margin / 2;
            if (y < area.Y)
                y = mini.Position.Y + (int)(mini.Height * screen.Scaling) + margin / 2;

            return new PixelPoint(Math.Max(area.X, x), y);
        }

        return new PixelPoint(area.Right - width - margin, area.Bottom - height - margin);
    }

    private PixelPoint InitialMiniPlayerPosition(Window miniPlayer)
    {
        if (_viewModel?.MiniPlayerX is { } x && _viewModel.MiniPlayerY is { } y)
        {
            var saved = new PixelPoint(x, y);
            if (miniPlayer.Screens.All.Any(s => s.WorkingArea.Contains(saved)))
                return saved;
        }

        // First time, or the saved spot is on a screen that is gone: bottom-right corner.
        var screen = miniPlayer.Screens.Primary ?? miniPlayer.Screens.All.FirstOrDefault();
        if (screen is null)
            return new PixelPoint(100, 100);

        var area = screen.WorkingArea;
        var width = (int)(miniPlayer.Width * screen.Scaling);
        var height = (int)(miniPlayer.Height * screen.Scaling);
        var margin = (int)(16 * screen.Scaling);

        return new PixelPoint(area.Right - width - margin, area.Bottom - height - margin);
    }

    private void ShowWindow()
    {
        if (_window is null)
            return;

        _miniPlayer?.Hide();

        _window.Show();
        if (_window.WindowState == WindowState.Minimized)
            _window.WindowState = WindowState.Normal;
        _window.Activate();
    }
}
