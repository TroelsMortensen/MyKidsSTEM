namespace BlazorUI.Features.Shapes.BuildPicture.Models;

/// <summary>One piece, positioned on a canvas 100 wide and 80 high.</summary>
public sealed record Part(string Id, string Colour, string Path, int X, int Y, int Width, int Height);

/// <param name="Name">Danish, with article: "et hus".</param>
public sealed record Picture(string Name, params Part[] Parts)
{
    private const string Box = "M0 0H100V100H0Z";
    private const string Oval = "M50 0A50 50 0 1 1 49.9 0Z";
    private const string Peak = "M50 0L100 100H0Z";
    private const string Cone = "M0 0H100L50 100Z";
    private const string SlopeRight = "M0 0V100H100Z";
    private const string SlopeLeft = "M100 0V100H0Z";
    private const string Hull = "M0 0H100L80 100H20Z";

    // Parts must not overlap, or a drop could land on the wrong one. No two parts of a picture look alike.
    public static IReadOnlyList<Picture> All { get; } =
    [
        new("et hus",
            new("roof", "#ea4f4f", Peak, 14, 8, 60, 26), new("wall", "#ffd257", Box, 20, 36, 48, 36),
            new("tree", "#4db85c", Oval, 76, 30, 20, 24), new("trunk", "#9b6b43", Box, 82, 56, 8, 16),
            new("sun", "#ffb52e", Oval, 80, 4, 14, 14)),
        new("en båd",
            new("hull", "#ea4f4f", Hull, 14, 54, 72, 22), new("mast", "#9b6b43", Box, 46, 8, 7, 44),
            new("sail", "#2f98ea", SlopeRight, 55, 10, 28, 40), new("jib", "#ffd257", SlopeLeft, 22, 24, 22, 26)),
        new("en raket",
            new("nose", "#ea4f4f", Peak, 37, 2, 26, 20), new("body", "#8fb4d9", Box, 37, 24, 26, 32),
            new("left", "#ffb52e", SlopeLeft, 18, 38, 17, 18), new("right", "#8a63f0", SlopeRight, 65, 38, 17, 18),
            new("flame", "#ff8f3d", Cone, 41, 58, 18, 20)),
        new("en is",
            new("cherry", "#e0304a", Oval, 43, 2, 13, 13), new("scoop", "#ffa9c9", Oval, 34, 16, 32, 20),
            new("bowl", "#b98a5e", Oval, 28, 37, 44, 16), new("cone", "#f0b95a", Cone, 34, 54, 32, 25))
    ];
}
