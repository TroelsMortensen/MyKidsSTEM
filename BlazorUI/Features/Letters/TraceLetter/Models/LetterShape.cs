using BlazorUI.Shared.Components;

namespace BlazorUI.Features.Letters.TraceLetter.Models;

/// <summary>A capital letter as strokes in writing order, drawn in a 100 × 120 box and cut into evenly spaced points.</summary>
public sealed class LetterShape
{
    private const double Spacing = 4;

    private LetterShape(string symbol, params DrawPoint[][] strokes)
    {
        Symbol = symbol;
        Strokes = strokes.Select(Even).ToArray();
    }

    public string Symbol { get; }

    public IReadOnlyList<IReadOnlyList<DrawPoint>> Strokes { get; }

    public static LetterShape For(string symbol) => symbol switch
    {
        "A" => new(symbol, Line(50, 15, 20, 105), Line(50, 15, 80, 105), Line(31, 72, 69, 72)),
        "B" => new(symbol, Line(28, 15, 28, 105), Arc(28, 37, 40, 22, -90, 90), Arc(28, 82, 46, 23, -90, 90)),
        "C" => new(symbol, Arc(52, 60, 32, 45, -45, -315)),
        "D" => new(symbol, Line(28, 15, 28, 105), Arc(28, 60, 50, 45, -90, 90)),
        "E" => new(symbol, Line(28, 15, 28, 105), Line(28, 15, 75, 15), Line(28, 60, 68, 60), Line(28, 105, 75, 105)),
        "F" => new(symbol, Line(28, 15, 28, 105), Line(28, 15, 75, 15), Line(28, 60, 68, 60)),
        "G" => new(symbol, [.. Arc(52, 60, 32, 45, -45, -320), .. Line(78, 62, 56, 62)]),
        "H" => new(symbol, Line(25, 15, 25, 105), Line(75, 15, 75, 105), Line(25, 60, 75, 60)),
        "I" => new(symbol, Line(50, 15, 50, 105)),
        "J" => new(symbol, [.. Line(64, 15, 64, 78), .. Arc(43, 78, 21, 27, 0, 160)]),
        "K" => new(symbol, Line(28, 15, 28, 105), Line(75, 15, 28, 62), Line(40, 52, 76, 105)),
        "L" => new(symbol, Line(28, 15, 28, 105, 75, 105)),
        "M" => new(symbol, Line(18, 15, 18, 105), Line(18, 15, 50, 72, 82, 15), Line(82, 15, 82, 105)),
        "N" => new(symbol, Line(25, 15, 25, 105), Line(25, 15, 75, 105), Line(75, 15, 75, 105)),
        "O" => new(symbol, Arc(50, 60, 34, 45, -90, -450)),
        "P" => new(symbol, Line(28, 15, 28, 105), Arc(28, 39, 44, 24, -90, 90)),
        "Q" => new(symbol, Arc(50, 60, 34, 45, -90, -450), Line(58, 80, 84, 110)),
        "R" => new(symbol, Line(28, 15, 28, 105), Arc(28, 39, 44, 24, -90, 90), Line(44, 63, 76, 105)),
        "S" => new(symbol, [.. Arc(51, 37, 26, 22, -30, -270), .. Arc(49, 82, 27, 23, -90, 150)]),
        "T" => new(symbol, Line(20, 15, 80, 15), Line(50, 15, 50, 105)),
        "U" => new(symbol, [.. Line(25, 15, 25, 75), .. Arc(50, 75, 25, 30, 180, 0), .. Line(75, 75, 75, 15)]),
        "V" => new(symbol, Line(20, 15, 50, 105, 80, 15)),
        "W" => new(symbol, Line(12, 15, 31, 105, 50, 40, 69, 105, 88, 15)),
        "X" => new(symbol, Line(24, 15, 76, 105), Line(76, 15, 24, 105)),
        "Y" => new(symbol, Line(20, 15, 50, 60), Line(80, 15, 50, 60, 50, 105)),
        "Z" => new(symbol, Line(22, 15, 78, 15, 22, 105, 78, 105)),
        "Æ" => new(symbol, Line(48, 15, 12, 105), Line(48, 15, 48, 105), Line(48, 15, 88, 15), Line(26, 70, 80, 70), Line(48, 105, 88, 105)),
        "Ø" => new(symbol, Arc(50, 60, 34, 45, -90, -450), Line(82, 12, 18, 108)),
        "Å" => new(symbol, Line(50, 34, 22, 108), Line(50, 34, 78, 108), Line(32, 82, 68, 82), Arc(50, 17, 12, 12, -90, -450)),
        _ => throw new ArgumentOutOfRangeException(nameof(symbol), symbol, "No strokes defined for this letter.")
    };

    /// <summary>Straight segments through x, y pairs.</summary>
    private static DrawPoint[] Line(params double[] coordinates) =>
        coordinates.Chunk(2).Select(pair => new DrawPoint(pair[0], pair[1])).ToArray();

    /// <summary>Part of an ellipse. Degrees run clockwise on screen from the right; 90 is the bottom.</summary>
    private static DrawPoint[] Arc(double centreX, double centreY, double radiusX, double radiusY, double from, double to)
    {
        const int steps = 40;
        return Enumerable.Range(0, steps + 1).Select(i =>
        {
            var (sin, cos) = double.SinCos(double.DegreesToRadians(from + (to - from) * i / steps));
            return new DrawPoint(centreX + radiusX * cos, centreY + radiusY * sin);
        }).ToArray();
    }

    private static IReadOnlyList<DrawPoint> Even(DrawPoint[] corners)
    {
        var points = new List<DrawPoint> { corners[0] };
        foreach (var (from, to) in corners.Zip(corners.Skip(1)))
            if (from.DistanceTo(to) > 0.01)
                points.AddRange(from.StepsTo(to, Spacing));
        return points;
    }
}
