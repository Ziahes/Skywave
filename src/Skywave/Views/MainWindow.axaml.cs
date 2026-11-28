using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Skywave.ViewModels;

namespace Skywave.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Tunnel so shortcuts work even when a list or button has focus.
        AddHandler(KeyDownEvent, OnShortcutKeyDown, RoutingStrategies.Tunnel);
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

    private void OnShortcutKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel)
            return;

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
                viewModel.SelectTab(0);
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
                viewModel.SelectTab(0);
                break;

            case Key.D2 or Key.NumPad2:
                viewModel.SelectTab(1);
                break;

            case Key.D3 or Key.NumPad3:
                viewModel.SelectTab(2);
                break;

            case Key.D4 or Key.NumPad4:
                viewModel.SelectTab(3);
                break;

            default:
                return;
        }

        e.Handled = true;
    }

    private void OnStationDoubleTapped(object? sender, TappedEventArgs e)
    {
        // Double-clicking the favorite button should not start playback.
        if (e.Source is Visual source && source.FindAncestorOfType<Button>(includeSelf: true) is not null)
            return;

        if (DataContext is MainWindowViewModel viewModel && viewModel.SelectedStation is { } station)
            viewModel.PlayCommand.Execute(station);
    }
}
