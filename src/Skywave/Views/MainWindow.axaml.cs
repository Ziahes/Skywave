using Avalonia.Controls;
using Avalonia.Input;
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
        if (DataContext is MainWindowViewModel viewModel && viewModel.SelectedStation is { } station)
            viewModel.PlayCommand.Execute(station);
    }
}
