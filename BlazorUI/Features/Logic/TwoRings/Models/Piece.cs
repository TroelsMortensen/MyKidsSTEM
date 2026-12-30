namespace BlazorUI.Features.Logic.TwoRings.Models;

/// <param name="Name">Danish plural, as in "røde ting".</param>
/// <param name="Css">CSS colour.</param>
public sealed record Hue(string Name, string Css);

/// <param name="Name">Danish plural.</param>
/// <param name="Path">SVG path within a 100 by 100 square.</param>
public sealed record Form(string Name, string Path);

public sealed record Piece(string Id, Hue Hue, Form Form)
{
    public static IReadOnlyList<Hue> Hues { get; } =
        [new("røde", "#f2453d"), new("blå", "#2f7fe0"), new("gule", "#ffc91f"), new("grønne", "#35b04a")];

    public static IReadOnlyList<Form> Forms { get; } =
    [
        new("cirkler", "M50 8 A42 42 0 0 1 50 92 A42 42 0 0 1 50 8 Z"),
        new("trekanter", "M50 10 L94 88 H6 Z"),
        new("firkanter", "M12 12 H88 V88 H12 Z"),
        new("stjerner", "M50 5 L63 36 L96 39 L71 61 L79 94 L50 76 L21 94 L29 61 L4 39 L37 36 Z"),
        new("hjerter", "M50 92 C10 64 4 46 4 32 C4 8 38 4 50 28 C62 4 96 8 96 32 C96 46 90 64 50 92 Z")
    ];
}
