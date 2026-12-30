namespace BlazorUI.Features.Shapes.ShapeDetective.Models;

/// <param name="Name">Danish, with its article.</param>
/// <param name="Clue">Danish, said by the shape itself.</param>
/// <param name="Path">SVG path within a 100 by 100 square.</param>
public sealed record Suspect(string Name, string Clue, string Path)
{
    public static IReadOnlyList<Suspect> Easy { get; } =
    [
        new("en cirkel", "Jeg er helt rund og har ingen hjørner.", "M50 8 A42 42 0 0 1 50 92 A42 42 0 0 1 50 8 Z"),
        new("en trekant", "Jeg har tre hjørner.", "M50 10 L94 88 H6 Z"),
        new("en stjerne", "Jeg har fem spidser og lyser på himlen.", "M50 5 L63 36 L96 39 L71 61 L79 94 L50 76 L21 94 L29 61 L4 39 L37 36 Z"),
        new("et hjerte", "Jeg er rund foroven og spids forneden.", "M50 92 C10 64 4 46 4 32 C4 8 38 4 50 28 C62 4 96 8 96 32 C96 46 90 64 50 92 Z")
    ];

    public static Suspect Square { get; } =
        new("et kvadrat", "Jeg har fire hjørner, og alle mine sider er lige lange.", "M12 12 H88 V88 H12 Z");

    public static Suspect Rectangle { get; } =
        new("et rektangel", "Jeg har fire hjørner. To af mine sider er lange, og to er korte.", "M4 27 H96 V73 H4 Z");

    public static Suspect Pentagon { get; } = new("en femkant", "Jeg har fem hjørner.", "M50 6 L95 40 L78 93 H22 L5 40 Z");

    public static Suspect Hexagon { get; } = new("en sekskant", "Jeg har seks hjørner.", "M27 10 H73 L97 50 L73 90 H27 L3 50 Z");
}
