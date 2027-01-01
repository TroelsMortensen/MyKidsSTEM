namespace BlazorUI.Features.Shapes.ColourByLetter.Models;

/// <param name="Paint">Letter of the paint, see <see cref="Lettering.Paints"/>.</param>
public sealed record Region(char Paint, string Path, int X, int Y);

/// <param name="Name">Danish, with its article.</param>
public sealed record Lettering(string Name, params Region[] Regions)
{
    public static IReadOnlyDictionary<char, (string Name, string Colour)> Paints { get; } = new Dictionary<char, (string, string)>
    {
        ['A'] = ("rød", "#ef4444"), ['B'] = ("gul", "#ffc91f"), ['C'] = ("grøn", "#4cbf5a"),
        ['Æ'] = ("blå", "#6cc3ff"), ['Ø'] = ("brun", "#a8703c"), ['Å'] = ("orange", "#ff9436")
    };

    public char[] Letters => Regions.Select(region => region.Paint).Distinct().Order().ToArray();

    public static IReadOnlyList<Lettering> All { get; } =
    [
        new("en sol",
            new('Æ', "M0 0H300V200H0Z", 40, 36),
            new('B', Circle(150, 100, 48), 150, 100),
            new('Å', "M150 8L164 36L136 36Z", 150, 24),
            new('Å', "M150 192L164 164L136 164Z", 150, 176),
            new('Å', "M58 100L86 86L86 114Z", 76, 100),
            new('Å', "M242 100L214 86L214 114Z", 224, 100),
            new('Å', "M84 34L112 48L96 62Z", 98, 48),
            new('Å', "M216 166L188 152L204 138Z", 202, 152),
            new('Å', "M216 34L188 48L204 62Z", 202, 48),
            new('Å', "M84 166L112 152L96 138Z", 98, 152)),
        new("et hus",
            new('Æ', "M0 0H300V200H0Z", 40, 50),
            new('C', "M0 150H300V200H0Z", 40, 176),
            new('B', "M80 90H220V170H80Z", 150, 130),
            new('A', "M60 94L150 28L240 94Z", 150, 70),
            new('Ø', "M135 118H165V170H135Z", 150, 146)),
        new("en fisk",
            new('Æ', "M0 0H300V200H0Z", 260, 30),
            new('A', "M112 62Q148 16 186 64Z", 148, 48),
            new('A', "M214 100L268 54Q248 100 268 146Z", 240, 100),
            new('B', "M54 100Q138 24 222 100Q138 176 54 100Z", 140, 100)),
        new("en blomst",
            new('Æ', "M0 0H300V200H0Z", 40, 40),
            new('C', "M0 158H300V200H0Z", 40, 180),
            new('C', "M144 128H156V168H144Z", 150, 150),
            new('A', Circle(150, 58, 22), 150, 58), new('A', Circle(186, 86, 22), 186, 86),
            new('A', Circle(172, 126, 22), 172, 126), new('A', Circle(128, 126, 22), 128, 126),
            new('A', Circle(114, 86, 22), 114, 86),
            new('B', Circle(150, 100, 20), 150, 100))
    ];

    private static string Circle(int x, int y, int r) =>
        $"M{x - r} {y}A{r} {r} 0 1 0 {x + r} {y}A{r} {r} 0 1 0 {x - r} {y}Z";
}
