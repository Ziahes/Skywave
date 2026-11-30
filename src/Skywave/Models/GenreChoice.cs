using CommunityToolkit.Mvvm.ComponentModel;

namespace Skywave.Models;

/// <summary>A genre that can be ticked on the welcome screen.</summary>
public sealed partial class GenreChoice(string tag) : ObservableObject
{
    /// <summary>Radio Browser tag, such as "hip hop".</summary>
    public string Tag { get; } = tag;

    public string Label { get; } = char.ToUpperInvariant(tag[0]) + tag[1..];

    [ObservableProperty]
    private bool _isSelected;
}
