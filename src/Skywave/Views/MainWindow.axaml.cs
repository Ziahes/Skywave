using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Skywave.ViewModels;

namespace Skywave.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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
