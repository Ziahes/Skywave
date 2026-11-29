using CommunityToolkit.Mvvm.ComponentModel;

namespace Skywave.Models;

/// <summary>One slider of the equalizer.</summary>
public sealed partial class EqualizerBand(string label, Action<EqualizerBand> changed) : ObservableObject
{
    /// <summary>Frequency label, such as "125" or "2K".</summary>
    public string Label { get; } = label;

    /// <summary>Level in dB.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GainText))]
    private double _gain;

    public string GainText => Gain switch
    {
        > 0.05 => $"+{Gain:0}",
        < -0.05 => $"{Gain:0}",
        _ => "0",
    };

    partial void OnGainChanged(double value) => changed(this);
}
