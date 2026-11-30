using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Skywave.Themes;

/// <summary>All the colors of one theme.</summary>
public sealed record ThemePalette
{
    public required Color Window { get; init; }
    public required Color Sidebar { get; init; }
    public required Color SidebarLine { get; init; }
    public required Color Surface { get; init; }
    public required Color Hover { get; init; }
    public required Color Selected { get; init; }
    public required Color Input { get; init; }
    public required Color Active { get; init; }
    public required Color ActiveHover { get; init; }
    public required Color Card { get; init; }
    public required Color CardBorder { get; init; }
    public required Color Tile { get; init; }
    public required Color Line { get; init; }
    public required Color Outline { get; init; }
    public required Color Notification { get; init; }
    public required Color MiniTop { get; init; }
    public required Color MiniBottom { get; init; }
    public required Color Hero { get; init; }
    public required Color Text { get; init; }
    public required Color NavText { get; init; }
    public required Color Muted { get; init; }
    public required Color Faint { get; init; }
    public required Color Accent { get; init; }
    public required Color AccentDark { get; init; }
    public required Color AccentLight { get; init; }
}

/// <summary>A theme the user can pick in the settings.</summary>
public sealed partial class SkywaveTheme : ObservableObject
{
    private readonly string _nameEn;
    private readonly string _nameEs;

    public SkywaveTheme(string id, string nameEn, string nameEs, ThemePalette palette)
    {
        Id = id;
        _nameEn = nameEn;
        _nameEs = nameEs;
        Palette = palette;
        Name = nameEn;
    }

    public string Id { get; }
    public ThemePalette Palette { get; }

    [ObservableProperty]
    private string _name = "";

    // Swatches for the little preview in the settings.
    public IBrush BackgroundSwatch => new SolidColorBrush(Palette.Window);
    public IBrush SidebarSwatch => new SolidColorBrush(Palette.Sidebar);
    public IBrush SurfaceSwatch => new SolidColorBrush(Palette.Card);
    public IBrush TextSwatch => new SolidColorBrush(Palette.Text);
    public IBrush AccentSwatch => new SolidColorBrush(Palette.Accent);
    public IBrush HeroSwatch => new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        GradientStops = { new GradientStop(Palette.Hero, 0), new GradientStop(Palette.Window, 0.7) },
    };

    internal void SetLanguage(string code) =>
        Name = code == "es" ? _nameEs
            : ThemeManager.OtherNames.TryGetValue((Id, code), out var name) ? name
            : _nameEn;
}

/// <summary>
/// The color themes of Skywave. Every view uses the theme colors as dynamic resources,
/// so applying a theme repaints the whole app at once.
/// </summary>
public static class ThemeManager
{
    public const string DefaultId = "skywave";

    /// <summary>Theme names in the languages besides English and Spanish.</summary>
    internal static readonly Dictionary<(string Id, string Code), string> OtherNames = new()
    {
        [("amethyst", "fr")] = "Améthyste", [("amethyst", "pt")] = "Ametista", [("amethyst", "de")] = "Amethyst",
        [("emerald", "fr")] = "Émeraude", [("emerald", "pt")] = "Esmeralda", [("emerald", "de")] = "Smaragd",
        [("ember", "fr")] = "Braise", [("ember", "pt")] = "Brasa", [("ember", "de")] = "Glut",
        [("rose", "fr")] = "Rose", [("rose", "pt")] = "Rosa", [("rose", "de")] = "Rosé",
        [("sunset", "fr")] = "Coucher de soleil", [("sunset", "pt")] = "Pôr do sol", [("sunset", "de")] = "Sonnenuntergang",
        [("ocean", "fr")] = "Océan", [("ocean", "pt")] = "Oceano", [("ocean", "de")] = "Ozean",
        [("forest", "fr")] = "Forêt", [("forest", "pt")] = "Floresta", [("forest", "de")] = "Wald",
    };

    public static IReadOnlyList<SkywaveTheme> Themes { get; } =
    [
        // The original look, with its exact colors.
        new(DefaultId, "Skywave", "Skywave", new ThemePalette
        {
            Window = C("#0F1218"),
            Sidebar = C("#0A0D12"),
            SidebarLine = C("#1A212C"),
            Surface = C("#141A24"),
            Hover = C("#161D29"),
            Selected = C("#1C2431"),
            Input = C("#1C2330"),
            Active = C("#212B3A"),
            ActiveHover = C("#263142"),
            Card = C("#1A212C"),
            CardBorder = C("#262F3D"),
            Tile = C("#1E2633"),
            Line = C("#222A36"),
            Outline = C("#2A3446"),
            Notification = C("#161B24"),
            MiniTop = C("#1A2536"),
            MiniBottom = C("#10141C"),
            Hero = C("#1B2940"),
            Text = C("#E6EAF0"),
            NavText = C("#9AA4B5"),
            Muted = C("#8A94A6"),
            Faint = C("#5C6678"),
            Accent = C("#4FA3FF"),
            AccentDark = C("#2F7FE0"),
            AccentLight = C("#9AD2FF"),
        }),

        // Dark themes with another accent.
        new("amethyst", "Amethyst", "Amatista", Build("#120F1A", "#A98BE6", "#A77BFF", "#ECE6F5")),
        new("emerald", "Emerald", "Esmeralda", Build("#0D1411", "#7FD0AE", "#3DDC97", "#E4F0EA")),
        new("ember", "Ember", "Brasa", Build("#15110E", "#E0A77D", "#FF8A3D", "#F3EAE2")),
        new("rose", "Rose", "Rosa", Build("#160E13", "#E08AB0", "#FF5FA2", "#F5E6EE")),

        // Themes with their own mood.
        new("sunset", "Sunset", "Atardecer", Build("#1A1017", "#E39A8C", "#FF7A59", "#F7E9E4", hero: "#40192E")),
        new("ocean", "Ocean", "Océano", Build("#08141A", "#6FC3D6", "#2ED3C9", "#E2F2F4", hero: "#0B3644")),
        new("forest", "Forest", "Bosque", Build("#10140E", "#A8C48A", "#9BD25B", "#ECF0E4", hero: "#23331A")),
    ];

    public static SkywaveTheme Find(string? id) =>
        Themes.FirstOrDefault(t => t.Id == id) ?? Themes[0];

    public static void SetLanguage(string code)
    {
        foreach (var theme in Themes)
            theme.SetLanguage(code);
    }

    /// <summary>Paints the whole app with a theme.</summary>
    public static void Apply(string? id)
    {
        if (Application.Current is not { } app)
            return;

        var p = Find(id).Palette;
        var r = app.Resources;

        r["WindowBrush"] = Solid(p.Window);
        r["SidebarBrush"] = Solid(p.Sidebar);
        r["SidebarLineBrush"] = Solid(p.SidebarLine);
        r["SurfaceBrush"] = Solid(p.Surface);
        r["HoverBrush"] = Solid(p.Hover);
        r["SelectedBrush"] = Solid(p.Selected);
        r["InputBrush"] = Solid(p.Input);
        r["ActiveBrush"] = Solid(p.Active);
        r["ActiveHoverBrush"] = Solid(p.ActiveHover);
        r["CardBrush"] = Solid(p.Card);
        r["CardBorderBrush"] = Solid(p.CardBorder);
        r["TileBrush"] = Solid(p.Tile);
        r["LineBrush"] = Solid(p.Line);
        r["OutlineBrush"] = Solid(p.Outline);
        r["NotificationBrush"] = Solid(p.Notification);
        r["CardHeartBrush"] = Solid(Color.FromArgb(0xB3, p.Window.R, p.Window.G, p.Window.B));
        r["TextBrush"] = Solid(p.Text);
        r["TextStrongBrush"] = Solid(Colors.White);
        r["NavTextBrush"] = Solid(p.NavText);
        r["MutedBrush"] = Solid(p.Muted);
        r["FaintBrush"] = Solid(p.Faint);
        r["AccentBrush"] = Solid(p.Accent);

        r["PageGradientBrush"] = Vertical((p.Hero, 0), (p.Window, 0.38));
        r["FadeGradientBrush"] = Vertical((Color.FromArgb(0, p.Window.R, p.Window.G, p.Window.B), 0), (p.Window, 1));
        r["MiniBackgroundBrush"] = Vertical((p.MiniTop, 0), (p.MiniBottom, 1));
        r["BarsBrush"] = Vertical((p.AccentDark, 1), (p.AccentLight, 0));

        // Fluent controls (buttons, sliders, checkboxes…) follow the accent too.
        foreach (var style in app.Styles)
        {
            if (style is FluentTheme fluent && fluent.Palettes.TryGetValue(ThemeVariant.Dark, out var palette))
            {
                palette.Accent = p.Accent;
                palette.RegionColor = p.Window;
            }
        }
    }

    /// <summary>Works out a full palette from a background, a tint for surfaces, an accent and a text color.</summary>
    private static ThemePalette Build(string window, string tint, string accent, string text, string? hero = null)
    {
        var w = C(window);
        var t = C(tint);
        var a = C(accent);
        var x = C(text);

        Color Lift(double amount) => Mix(w, t, amount);

        return new ThemePalette
        {
            Window = w,
            Sidebar = Mix(w, Colors.Black, 0.33),
            SidebarLine = Lift(0.10),
            Surface = Lift(0.055),
            Hover = Lift(0.075),
            Selected = Lift(0.12),
            Input = Lift(0.115),
            Active = Lift(0.155),
            ActiveHover = Lift(0.19),
            Card = Lift(0.10),
            CardBorder = Lift(0.165),
            Tile = Lift(0.13),
            Line = Lift(0.14),
            Outline = Lift(0.21),
            Notification = Lift(0.07),
            MiniTop = Mix(Lift(0.08), a, 0.06),
            MiniBottom = Mix(w, Colors.Black, 0.1),
            Hero = hero is null ? Mix(w, a, 0.16) : C(hero),
            Text = x,
            NavText = Mix(w, x, 0.68),
            Muted = Mix(w, x, 0.6),
            Faint = Mix(w, x, 0.37),
            Accent = a,
            AccentDark = Mix(a, Colors.Black, 0.2),
            AccentLight = Mix(a, Colors.White, 0.45),
        };
    }

    private static Color C(string hex) => Color.Parse(hex);

    private static Color Mix(Color from, Color to, double amount) => Color.FromRgb(
        (byte)Math.Round(from.R + (to.R - from.R) * amount),
        (byte)Math.Round(from.G + (to.G - from.G) * amount),
        (byte)Math.Round(from.B + (to.B - from.B) * amount));

    private static SolidColorBrush Solid(Color color) => new(color);

    private static LinearGradientBrush Vertical(params (Color Color, double Offset)[] stops)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        };
        foreach (var (color, offset) in stops.OrderBy(s => s.Offset))
            brush.GradientStops.Add(new GradientStop(color, offset));
        return brush;
    }
}
