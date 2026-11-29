using System.Collections;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Skywave.Models;

namespace Skywave.Views;

/// <summary>
/// A dropdown for countries or genres that can also be searched: open it and start typing,
/// or scroll the list as usual. Accents and capital letters don't matter when typing.
/// </summary>
public sealed class FilterPicker : UserControl
{
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<FilterPicker, IEnumerable?>(nameof(ItemsSource));

    public static readonly StyledProperty<FilterOption?> SelectedItemProperty =
        AvaloniaProperty.Register<FilterPicker, FilterOption?>(nameof(SelectedItem),
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<string?> SearchHintProperty =
        AvaloniaProperty.Register<FilterPicker, string?>(nameof(SearchHint));

    private const double ListHeight = 340;

    private readonly Button _button;
    private readonly TextBlock _label;
    private readonly Flyout _flyout;
    private readonly Border _panel;
    private readonly TextBox _search;
    private readonly ListBox _list;
    private readonly ObservableCollection<FilterOption> _matches = [];

    public FilterPicker()
    {
        _label = new TextBlock
        {
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis,
        };

        var chevron = new PathIcon
        {
            Width = 12,
            Height = 12,
            Margin = new Thickness(8, 0, 0, 0),
            Data = StreamGeometry.Parse("M7 10l5 5 5-5z"),
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid.SetColumn(chevron, 1);

        _search = new TextBox { Margin = new Thickness(0, 0, 0, 8) };
        _search.TextChanged += (_, _) => Refilter();
        _search.AddHandler(KeyDownEvent, OnSearchKeyDown, RoutingStrategies.Tunnel);

        _list = new ListBox
        {
            ItemsSource = _matches,
            MaxHeight = ListHeight,
            Background = Brushes.Transparent,
        };
        _list.Tapped += (_, e) =>
        {
            // Only a tap on an entry picks it, not one on the scroll bar.
            if ((e.Source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true) is { DataContext: FilterOption option })
                Commit(option);
        };
        _list.AddHandler(KeyDownEvent, OnListKeyDown, RoutingStrategies.Tunnel);

        _panel = new Border
        {
            Child = new StackPanel { Children = { _search, _list } },
        };

        _flyout = new Flyout
        {
            Content = _panel,
            Placement = PlacementMode.BottomEdgeAlignedLeft,
        };
        _flyout.Opening += (_, _) => OnOpening();
        _flyout.Opened += (_, _) => Dispatcher.UIThread.Post(() => _search.Focus(), DispatcherPriority.Input);

        _button = new Button
        {
            Classes = { "pill", "picker" },
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Content = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*,Auto"),
                Children = { _label, chevron },
            },
            Flyout = _flyout,
        };

        Content = _button;
    }

    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public FilterOption? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public string? SearchHint
    {
        get => GetValue(SearchHintProperty);
        set => SetValue(SearchHintProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SelectedItemProperty)
            _label.Text = SelectedItem?.Label ?? "";
        else if (change.Property == SearchHintProperty)
            _search.Watermark = SearchHint;
    }

    private void OnOpening()
    {
        _panel.Width = Math.Max(260, Bounds.Width);
        _search.Text = "";
        Refilter();

        if (SelectedItem is { } selected && _matches.Contains(selected))
        {
            _list.SelectedItem = selected;
            Dispatcher.UIThread.Post(() => _list.ScrollIntoView(selected), DispatcherPriority.Background);
        }
    }

    private void Refilter()
    {
        var all = ItemsSource?.OfType<FilterOption>().ToList() ?? [];
        var query = Simplify(_search.Text);

        IEnumerable<FilterOption> matches = all;
        if (query.Length > 0)
        {
            // Names that start with what was typed come first, then the ones that contain it.
            matches = all
                .Where(o => !o.IsAny)
                .Select(o => (Option: o, Name: Simplify(o.Label)))
                .Where(x => x.Name.Contains(query, StringComparison.Ordinal))
                .OrderBy(x => x.Name.StartsWith(query, StringComparison.Ordinal) ? 0 : 1)
                .Select(x => x.Option);
        }

        _matches.Clear();
        foreach (var option in matches)
            _matches.Add(option);

        if (query.Length > 0 && _matches.Count > 0)
            _list.SelectedIndex = 0;
    }

    private void OnSearchKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter:
                Commit((_list.SelectedItem as FilterOption) ?? _matches.FirstOrDefault());
                e.Handled = true;
                break;
            case Key.Down when _matches.Count > 0:
                _list.SelectedIndex = Math.Min(_list.SelectedIndex + 1, _matches.Count - 1);
                _list.ScrollIntoView(_list.SelectedIndex);
                e.Handled = true;
                break;
            case Key.Up when _matches.Count > 0:
                _list.SelectedIndex = Math.Max(_list.SelectedIndex - 1, 0);
                _list.ScrollIntoView(_list.SelectedIndex);
                e.Handled = true;
                break;
        }
    }

    private void OnListKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Commit(_list.SelectedItem as FilterOption);
            e.Handled = true;
        }
    }

    private void Commit(FilterOption? option)
    {
        if (option is null)
            return;

        SelectedItem = option;
        _flyout.Hide();
    }

    /// <summary>Lower case without accents, so "espana" finds "España".</summary>
    private static string Simplify(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "";

        var builder = new StringBuilder(text.Length);
        foreach (var c in text.Trim().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                builder.Append(char.ToLowerInvariant(c));
        }

        return builder.ToString();
    }
}
