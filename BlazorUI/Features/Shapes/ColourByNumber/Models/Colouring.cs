namespace BlazorUI.Features.Shapes.ColourByNumber.Models;

/// <param name="Paint">Number of the paint, see <see cref="Colouring.Paints"/>.</param>
/// <param name="Path">SVG path in a 300 × 200 picture. Later regions lie on top of earlier ones.</param>
/// <param name="X">Middle of the number.</param>
/// <param name="Y">Middle of the number.</param>
public sealed record Region(int Paint, string Path, int X, int Y);

/// <param name="Name">Danish, with its article.</param>
public sealed record Colouring(string Name, params Region[] Regions)
{
    /// <summary>A number means the same colour in every picture.</summary>
    public static IReadOnlyDictionary<int, (string Name, string Colour)> Paints { get; } = new Dictionary<int, (string, string)>
    {
        [1] = ("rød", "#ef4444"), [2] = ("gul", "#ffc91f"), [3] = ("grøn", "#4cbf5a"),
        [4] = ("blå", "#6cc3ff"), [5] = ("brun", "#a8703c"), [6] = ("orange", "#ff9436")
    };

    public int[] Numbers => Regions.Select(region => region.Paint).Distinct().Order().ToArray();

    /// <summary>From the fewest colours to the most.</summary>
    public static IReadOnlyList<Colouring> All { get; } =
    [
        new("en fisk",
            new(4, "M0 0H300V200H0Z", 270, 30),
            new(1, "M110 66Q140 12 188 62Z", 145, 48),
            new(1, "M212 100L268 52Q250 100 268 148Z", 240, 100),
            new(2, "M56 100Q135 22 224 100Q135 178 56 100Z", 145, 100)),
        new("et hus",
            new(4, "M0 0H300V200H0Z", 40, 60),
            new(3, "M0 150H300V200H0Z", 40, 176),
            new(2, "M75 88H205V172H75Z", 95, 130),
            new(1, "M55 92L140 26L225 92Z", 140, 68),
            new(3, Circle(255, 104, 32), 255, 104),
            new(2, Circle(262, 34, 22), 262, 34)),
        new("en blomst",
            new(4, "M0 0H300V200H0Z", 40, 40),
            new(3, "M150 140Q190 92 232 116Q206 156 150 146Z", 195, 128),
            new(3, "M150 140Q110 92 68 116Q94 156 150 146Z", 105, 128),
            new(1, Circle(150, 28, 22), 150, 25), new(1, Circle(187, 55, 22), 191, 54), new(1, Circle(173, 97, 22), 177, 100),
            new(1, Circle(127, 97, 22), 123, 100), new(1, Circle(113, 55, 22), 109, 54),
            new(2, Circle(150, 66, 23), 150, 66),
            new(5, "M108 150H192L180 198H120Z", 150, 174)),
        new("en raket",
            new(4, "M0 0H300V200H0Z", 270, 170),
            new(3, Circle(52, 56, 30), 52, 56),
            new(5, Circle(252, 48, 24), 252, 48),
            new(6, "M126 134H174L150 196Z", 150, 154),
            new(2, "M122 78L74 140H122Z", 107, 122),
            new(2, "M178 78L226 140H178Z", 193, 122),
            new(1, "M150 4Q190 46 182 138H118Q110 46 150 4Z", 150, 112),
            new(2, Circle(150, 64, 20), 150, 64))
    ];

    private static string Circle(int x, int y, int radius) =>
        $"M{x - radius} {y}a{radius} {radius} 0 1 0 {2 * radius} 0a{radius} {radius} 0 1 0 {-2 * radius} 0Z";
}
