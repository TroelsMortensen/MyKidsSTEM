namespace BlazorUI.Features.Shapes.BeadBoard.Models;

/// <summary>A bead picture: one string per row, one letter per peg (see <see cref="Colours"/>), and '.' for an empty peg.</summary>
/// <param name="Name">Danish, with its article.</param>
public sealed record BeadPattern(string Name, params string[] Rows)
{
    public const char Empty = '.';

    public static IReadOnlyDictionary<char, (string Name, string Colour)> Colours { get; } = new Dictionary<char, (string, string)>
    {
        ['r'] = ("rød", "#ef4444"), ['y'] = ("gul", "#ffc91f"), ['g'] = ("grøn", "#35b04a"),
        ['b'] = ("blå", "#2f86ea"), ['p'] = ("lyserød", "#ff86bb"), ['n'] = ("brun", "#8a5a33")
    };

    public int Columns => Rows[0].Length;

    /// <summary>All pegs, row by row.</summary>
    public char[] Pegs => string.Concat(Rows).ToCharArray();

    public static IReadOnlyList<BeadPattern> Small { get; } =
    [
        new("et kryds", "r.r", ".r.", "r.r"),
        new("en blomst", ".p.", "pyp", ".p."),
        new("en trappe", "b..", "bb.", "bbb"),
        new("en trekant", "...", ".g.", "ggg")
    ];

    public static IReadOnlyList<BeadPattern> Medium { get; } =
    [
        new("en svamp", ".rr.", "rrrr", ".yy.", ".yy."),
        new("et hus", ".rr.", "rrrr", "yyyy", "ybby"),
        new("en is", ".pp.", "pppp", ".nn.", ".nn."),
        new("et æble", ".ng.", "rrrr", "rrrr", ".rr.")
    ];

    public static IReadOnlyList<BeadPattern> Large { get; } =
    [
        new("et hjerte", ".r.r.", "rrrrr", "rrrrr", ".rrr.", "..r.."),
        new("et træ", "..g..", ".ggg.", "ggggg", "..n..", "..n.."),
        new("en blomst", ".p.p.", "ppypp", ".p.p.", "..g..", ".gg.."),
        new("en båd", "..r..", "..rr.", "..n..", "bbbbb", ".bbb.")
    ];
}
