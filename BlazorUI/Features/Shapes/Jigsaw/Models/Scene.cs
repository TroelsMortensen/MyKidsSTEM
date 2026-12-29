namespace BlazorUI.Features.Shapes.Jigsaw.Models;

/// <summary>A thing in the picture. Position and size are percentages; the size is of the picture's height.</summary>
public readonly record struct Prop(string Glyph, int X, int Y, int Size);

/// <summary>A picture made of emoji on a background. Things are spread out, so that every piece shows something.</summary>
/// <param name="Name">Danish, said when the puzzle is finished.</param>
public sealed record Scene(string Name, string Background, Prop[] Props)
{
    public static IReadOnlyList<Scene> All { get; } =
    [
        new("havet", "linear-gradient(#a5ecff, #37a3e6 55%, #1763b8)",
        [
            new("🐳", 28, 28, 46), new("🐠", 76, 22, 30), new("🐙", 72, 70, 42), new("🦀", 20, 82, 28),
            new("🐟", 49, 54, 22), new("🐚", 46, 90, 16), new("🐡", 93, 46, 18), new("🐬", 6, 56, 20)
        ]),
        new("bondegården", "linear-gradient(#8fd8ff, #d8f4ff 48%, #a5dd7c 49%, #66b554)",
        [
            new("☀️", 13, 15, 24), new("🏡", 64, 34, 48), new("🐮", 26, 62, 40), new("🐷", 58, 80, 30),
            new("🌻", 90, 72, 36), new("☁️", 38, 15, 22), new("🐔", 9, 90, 22), new("🐑", 92, 40, 18)
        ]),
        new("rummet", "linear-gradient(160deg, #1d1b52, #4b2f8f 60%, #8a4fb5)",
        [
            new("🚀", 50, 46, 48), new("🌍", 17, 76, 36), new("🌙", 84, 20, 32), new("⭐", 16, 20, 22),
            new("🛸", 84, 72, 34), new("⭐", 50, 90, 14), new("☄️", 47, 11, 18), new("⭐", 8, 48, 12), new("🌟", 92, 47, 14)
        ]),
        new("junglen", "linear-gradient(#ffe9a0, #a4de7f 45%, #3f9a4b)",
        [
            new("🦁", 32, 64, 46), new("🦒", 74, 46, 54), new("🌴", 11, 30, 46), new("🦜", 46, 18, 26),
            new("🐍", 90, 86, 24), new("🌺", 55, 88, 20), new("🐵", 93, 16, 24), new("🍄", 9, 86, 20)
        ]),
        new("fødselsdagen", "linear-gradient(#ffd6ea, #ffb0d2 60%, #e98bb8)",
        [
            new("🎂", 50, 60, 48), new("🎈", 15, 26, 38), new("🎁", 84, 78, 34), new("🧸", 17, 76, 36),
            new("🎈", 82, 26, 36), new("🎉", 48, 15, 24), new("🍬", 50, 93, 14)
        ])
    ];
}
