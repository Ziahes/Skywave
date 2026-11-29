using System.ComponentModel;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Skywave.ViewModels;

namespace Skywave.Views;

public partial class MainWindow : Window
{
    private MainWindowViewModel? _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        // Tunnel so shortcuts work even when a list or button has focus.
        AddHandler(KeyDownEvent, OnShortcutKeyDown, RoutingStrategies.Tunnel);
        DiscoverHost.AddHandler(PointerWheelChangedEvent, OnDiscoverWheel, RoutingStrategies.Tunnel);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        if (_viewModel is not null)
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;

        _viewModel = DataContext as MainWindowViewModel;

        if (_viewModel is not null)
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;

        base.OnDataContextChanged(e);
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        // The X button hides Skywave to the tray; quitting from the tray or Windows still closes it.
        if (e.CloseReason == WindowCloseReason.WindowClosing
            && DataContext is MainWindowViewModel { CloseToTray: true })
        {
            e.Cancel = true;
            Hide();
        }

        base.OnClosing(e);
    }

    // ── Animations ─────────────────────────────────────────────────────────

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.SelectedTab))
        {
            FadeIn(PageHost, 240);
            SlideIn(PageHost, 14, 240);
        }
        else if (e.PropertyName == nameof(MainWindowViewModel.IsSettingsOpen) && _viewModel?.IsSettingsOpen == true)
        {
            FadeIn(SettingsOverlay, 160);
            GrowIn(SettingsPanel, 0.96, 220);
        }
    }

    private static Animation CreateAnimation(double from, double to, int milliseconds, params AvaloniaProperty[] properties)
    {
        var start = new KeyFrame { Cue = new Cue(0) };
        var end = new KeyFrame { Cue = new Cue(1) };
        foreach (var property in properties)
        {
            start.Setters.Add(new Setter(property, from));
            end.Setters.Add(new Setter(property, to));
        }

        return new Animation
        {
            Duration = TimeSpan.FromMilliseconds(milliseconds),
            Easing = new CubicEaseOut(),
            Children = { start, end },
        };
    }

    private static void FadeIn(Control target, int milliseconds)
    {
        if (target.IsVisible)
            _ = CreateAnimation(0, 1, milliseconds, OpacityProperty).RunAsync(target);
    }

    /// <summary>Slides a control up into place from <paramref name="offset"/> pixels below.</summary>
    private static void SlideIn(Control target, double offset, int milliseconds)
    {
        if (!target.IsVisible)
            return;

        // Avalonia animates the transform's values through the control that owns it.
        target.RenderTransform = new TranslateTransform();
        _ = CreateAnimation(offset, 0, milliseconds, TranslateTransform.YProperty).RunAsync(target);
    }

    /// <summary>Grows a control from <paramref name="fromScale"/> to its full size.</summary>
    private static void GrowIn(Control target, double fromScale, int milliseconds)
    {
        if (!target.IsVisible)
            return;

        target.RenderTransform = new ScaleTransform();
        _ = CreateAnimation(fromScale, 1, milliseconds, ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty)
            .RunAsync(target);
    }

    // ── Keyboard ───────────────────────────────────────────────────────────

    private void OnShortcutKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel)
            return;

        if (e.Key == Key.Escape && viewModel.IsSettingsOpen)
        {
            viewModel.CancelSettingsCommand.Execute(null);
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Space && e.KeyModifiers == KeyModifiers.None)
        {
            // Let text boxes type spaces normally.
            if (FocusManager?.GetFocusedElement() is TextBox)
                return;

            viewModel.TogglePlaybackCommand.Execute(null);
            e.Handled = true;
            return;
        }

        if (!e.KeyModifiers.HasFlag(KeyModifiers.Control))
            return;

        var shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);

        switch (e.Key)
        {
            case Key.F when !shift:
                viewModel.SelectTab(MainWindowViewModel.SearchTab);
                Dispatcher.UIThread.Post(() =>
                {
                    SearchNameBox.Focus();
                    SearchNameBox.SelectAll();
                }, DispatcherPriority.Background);
                break;

            case Key.D when !shift:
                viewModel.ToggleFavoriteCommand.Execute(viewModel.CurrentStation);
                break;

            case Key.C when shift:
                viewModel.CopySongCommand.Execute(viewModel.NowPlaying);
                break;

            case Key.Up:
                viewModel.ChangeVolume(5);
                break;

            case Key.Down:
                viewModel.ChangeVolume(-5);
                break;

            case Key.D1 or Key.NumPad1:
                viewModel.SelectTab(MainWindowViewModel.NowPlayingTab);
                break;

            case Key.D2 or Key.NumPad2:
                viewModel.SelectTab(MainWindowViewModel.DiscoverTab);
                break;

            case Key.D3 or Key.NumPad3:
                viewModel.SelectTab(MainWindowViewModel.SearchTab);
                break;

            case Key.D4 or Key.NumPad4:
                viewModel.SelectTab(MainWindowViewModel.FavoritesTab);
                break;

            case Key.D5 or Key.NumPad5:
                viewModel.SelectTab(MainWindowViewModel.RecentTab);
                break;

            case Key.D6 or Key.NumPad6:
                viewModel.SelectTab(MainWindowViewModel.SongsTab);
                break;

            default:
                return;
        }

        e.Handled = true;
    }

    // ── Discover ───────────────────────────────────────────────────────────

    /// <summary>
    /// The wheel scrolls the page up and down even over a row of cards; Shift+wheel or the arrows move a row sideways.
    /// </summary>
    private void OnDiscoverWheel(object? sender, PointerWheelEventArgs e)
    {
        if (e.Delta.Y == 0 || e.KeyModifiers.HasFlag(KeyModifiers.Shift))
            return;

        var max = Math.Max(0, DiscoverHost.Extent.Height - DiscoverHost.Viewport.Height);
        var y = Math.Clamp(DiscoverHost.Offset.Y - e.Delta.Y * 80, 0, max);
        DiscoverHost.Offset = new Vector(DiscoverHost.Offset.X, y);
        e.Handled = true;
    }

    private void OnDiscoverScrollLeft(object? sender, RoutedEventArgs e) => ScrollDiscoverRow(sender, -1);

    private void OnDiscoverScrollRight(object? sender, RoutedEventArgs e) => ScrollDiscoverRow(sender, 1);

    /// <summary>Moves the row of the clicked arrow by most of its visible width.</summary>
    private static void ScrollDiscoverRow(object? sender, int direction)
    {
        if (sender is not Control button
            || button.FindAncestorOfType<Grid>() is not { Parent: Control section }
            || section.GetVisualDescendants().OfType<ListBox>().FirstOrDefault() is not { } row
            || row.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault() is not { } viewer)
            return;

        var max = Math.Max(0, viewer.Extent.Width - viewer.Viewport.Width);
        var x = Math.Clamp(viewer.Offset.X + direction * viewer.Viewport.Width * 0.8, 0, max);
        viewer.Offset = new Vector(x, viewer.Offset.Y);
    }

    private void OnDiscoverDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (e.Source is Visual source && source.FindAncestorOfType<Button>(includeSelf: true) is not null)
            return;

        if (sender is ListBox { SelectedItem: Skywave.Models.Station station } && DataContext is MainWindowViewModel viewModel)
            viewModel.PlayCommand.Execute(station);
    }

    private void OnStationDoubleTapped(object? sender, TappedEventArgs e)
    {
        // Double-clicking the favorite or play button should not start playback twice.
        if (e.Source is Visual source && source.FindAncestorOfType<Button>(includeSelf: true) is not null)
            return;

        if (DataContext is MainWindowViewModel viewModel && viewModel.SelectedStation is { } station)
            viewModel.PlayCommand.Execute(station);
    }
}
