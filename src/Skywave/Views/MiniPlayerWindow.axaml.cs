using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Skywave.ViewModels;

namespace Skywave.Views;

public partial class MiniPlayerWindow : Window
{
    public MiniPlayerWindow()
    {
        InitializeComponent();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        // Alt+F4 on the mini player goes back to the full window instead of destroying it.
        if (e.CloseReason == WindowCloseReason.WindowClosing && DataContext is MainWindowViewModel viewModel)
        {
            e.Cancel = true;
            viewModel.OpenMainWindowCommand.Execute(null);
        }

        base.OnClosing(e);
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (DataContext is MainWindowViewModel viewModel)
            viewModel.Volume = Math.Clamp(viewModel.Volume + e.Delta.Y * 5, 0, 100);
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // Drag the window from anywhere except its controls.
        if (e.Source is Visual source
            && (source.FindAncestorOfType<Button>(includeSelf: true) is not null
                || source.FindAncestorOfType<Slider>(includeSelf: true) is not null))
        {
            return;
        }

        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginMoveDrag(e);
    }
}
