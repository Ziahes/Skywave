using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Skywave.ViewModels;
using Skywave.Views;

namespace Skywave;

public partial class App : Application
{
    private const int MaxTooltipLength = 120;

    private MainWindowViewModel? _viewModel;
    private MainWindow? _window;
    private TrayIcon? _trayIcon;
    private NativeMenuItem? _showItem;
    private NativeMenuItem? _playItem;
    private NativeMenuItem? _exitItem;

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

            CreateTrayIcon(desktop);

            desktop.Exit += (_, _) =>
            {
                _trayIcon?.Dispose();
                viewModel.Dispose();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void CreateTrayIcon(IClassicDesktopStyleApplicationLifetime desktop)
    {
        _showItem = new NativeMenuItem();
        _showItem.Click += (_, _) => ShowWindow();

        _playItem = new NativeMenuItem();
        _playItem.Click += (_, _) => _viewModel?.TogglePlaybackCommand.Execute(null);

        _exitItem = new NativeMenuItem();
        _exitItem.Click += (_, _) => desktop.Shutdown();

        var menu = new NativeMenu();
        menu.Items.Add(_showItem);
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
    }

    private void UpdateTray()
    {
        if (_viewModel is null || _trayIcon is null)
            return;

        var text = _viewModel.Text;
        _showItem!.Header = text.TrayShow;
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

    private void ShowWindow()
    {
        if (_window is null)
            return;

        _window.Show();
        if (_window.WindowState == WindowState.Minimized)
            _window.WindowState = WindowState.Normal;
        _window.Activate();
    }
}
