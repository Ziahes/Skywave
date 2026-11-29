using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Skywave.Models;

public enum DiscoverKind
{
    /// <summary>A genre that shows up a lot in the user's stations.</summary>
    Genre,
    /// <summary>The most played stations of the user's country.</summary>
    Country,
    /// <summary>What people are listening to right now.</summary>
    Trending,
    /// <summary>Random stations from anywhere.</summary>
    Surprise,
}

/// <summary>One row of the Discover page.</summary>
public sealed partial class DiscoverSection : ObservableObject
{
    public DiscoverSection(DiscoverKind kind, string? value = null)
    {
        Kind = kind;
        Value = value;
    }

    public DiscoverKind Kind { get; }

    /// <summary>The genre tag or country code the row is about, when it has one.</summary>
    public string? Value { get; }

    public bool CanShuffle => Kind == DiscoverKind.Surprise;

    [ObservableProperty]
    private string _title = "";

    public ObservableCollection<Station> Stations { get; } = [];
}
