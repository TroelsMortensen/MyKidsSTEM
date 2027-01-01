namespace BlazorUI.Shared.Models;

/// <param name="Code">One letter, so that a mixture can be written as text, e.g. <c>"ryy"</c>.</param>
public sealed record Paint(char Code, string Name, string Colour);

/// <summary>
/// Mixes any number of drops the way paint does: yellow and blue make green. Only the share of each paint matters,
/// so two drops of each give the same colour as one of each.
/// </summary>
public static class PaintMixer
{
    private readonly record struct Rgb(double R, double G, double B)
    {
        public static Rgb operator +(Rgb a, Rgb b) => new(a.R + b.R, a.G + b.G, a.B + b.B);
        public static Rgb operator *(Rgb a, double share) => new(a.R * share, a.G * share, a.B * share);
    }

    public static IReadOnlyList<Paint> Paints { get; } =
    [
        new('r', "rød", "#f23c3c"), new('y', "gul", "#ffd92e"), new('b', "blå", "#2b6fe8"),
        new('w', "hvid", "#ffffff"), new('k', "sort", "#2b2440")
    ];

    // What red, yellow and blue become together, by which of them are fully present.
    private static readonly Dictionary<(bool Red, bool Yellow, bool Blue), Rgb> Corners = new()
    {
        [(true, false, false)] = new(242, 60, 60), [(false, true, false)] = new(255, 217, 46), [(false, false, true)] = new(43, 111, 232),
        [(true, true, false)] = new(255, 150, 43), [(false, true, true)] = new(61, 187, 79), [(true, false, true)] = new(139, 69, 201),
        [(true, true, true)] = new(122, 82, 48)
    };

    private static readonly Rgb White = new(255, 255, 255);
    private static readonly Rgb Black = new(43, 36, 64);

    private static readonly (string Name, string Drops)[] Names =
    [
        ("rød", "r"), ("gul", "y"), ("blå", "b"), ("hvid", "w"), ("sort", "k"),
        ("orange", "ry"), ("grøn", "yb"), ("lilla", "rb"), ("brun", "ryb"),
        ("lyserød", "rw"), ("lysegul", "yw"), ("lyseblå", "bw"), ("grå", "wk"),
        ("lysegrøn", "ybw"), ("lyselilla", "rbw"), ("ferskenfarvet", "ryw"), ("lysebrun", "rybw"),
        ("mørkerød", "rk"), ("mørkeblå", "bk"), ("mørkegrøn", "ybk"), ("mørkelilla", "rbk"), ("mørkebrun", "rybk"),
        ("turkis", "ybb"), ("rødorange", "rry"), ("olivengrøn", "yk")
    ];

    /// <summary>A CSS colour. The drops must not be empty.</summary>
    public static string Mix(string drops)
    {
        var (r, g, b) = Blend(drops);
        return $"rgb({(int)double.Round(r)} {(int)double.Round(g)} {(int)double.Round(b)})";
    }

    /// <summary>The Danish name of the nearest well-known colour.</summary>
    public static string NameOf(string drops)
    {
        var colour = Blend(drops);
        return Names.MinBy(entry => Distance(colour, Blend(entry.Drops))).Name;
    }

    public static bool LooksLike(string drops, string others) => Distance(Blend(drops), Blend(others)) < 4;

    private static double Distance(Rgb a, Rgb b) =>
        double.Sqrt((a.R - b.R) * (a.R - b.R) + (a.G - b.G) * (a.G - b.G) + (a.B - b.B) * (a.B - b.B));

    private static Rgb Blend(string drops)
    {
        double Count(char code) => drops.Count(drop => drop == code);
        var (red, yellow, blue) = (Count('r'), Count('y'), Count('b'));
        var coloured = red + yellow + blue;
        var mixed = White * (Count('w') / drops.Length) + Black * (Count('k') / drops.Length);
        if (coloured == 0) return mixed;

        // The strongest paint counts as fully present, and the others in proportion to it.
        var strongest = double.Max(red, double.Max(yellow, blue));
        var (redShare, yellowShare, blueShare) = (red / strongest, yellow / strongest, blue / strongest);
        var hue = new Rgb();
        foreach (var (corner, colour) in Corners)
        {
            hue += colour * ((corner.Red ? redShare : 1 - redShare)
                             * (corner.Yellow ? yellowShare : 1 - yellowShare)
                             * (corner.Blue ? blueShare : 1 - blueShare));
        }

        return mixed + hue * (coloured / drops.Length);
    }
}
