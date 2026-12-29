namespace BlazorUI.Features.Shapes.FittingPiece.Models;

public enum Bump { Round, Triangle, Square, Dovetail }

/// <summary>
/// The line where two puzzle pieces meet, drawn downward from y = 0 to 100. Two pieces fit when both follow the same line:
/// a bump on one of them is then a hole in the other.
/// </summary>
/// <param name="Centre">How far down the bump is.</param>
/// <param name="Right">The bump points to the right, out of the left piece and into the right one.</param>
public readonly record struct Edge(Bump Bump, int Centre, bool Right)
{
    /// <summary>Path of the piece whose right side is this line. The line is at x = 100.</summary>
    public string LeftPiece => $"M4 0 H100 {Line} V100 H4 Q0 100 0 96 V4 Q0 0 4 0 Z";

    /// <summary>Path of the piece whose left side is this line. The line is at x = 0.</summary>
    public string RightPiece => $"M96 0 H0 {Line} V100 H96 Q100 100 100 96 V4 Q100 0 96 0 Z";

    private string Line => $"V{Centre - 17} " + (Bump, Right) switch
    {
        (Bump.Round, true) => "a17 17 0 0 1 0 34",
        (Bump.Round, false) => "a17 17 0 0 0 0 34",
        (Bump.Triangle, true) => "l24 17 l-24 17",
        (Bump.Triangle, false) => "l-24 17 l24 17",
        (Bump.Square, true) => "h18 v34 h-18",
        (Bump.Square, false) => "h-18 v34 h18",
        (_, true) => "v7 l20 -8 v36 l-20 -8 v7",
        (_, false) => "v7 l-20 -8 v36 l20 -8 v7"
    };
}
