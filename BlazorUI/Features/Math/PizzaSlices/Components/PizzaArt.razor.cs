using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Math.PizzaSlices.Components;

/// <summary>A pizza seen from above, cut from the middle into slices of the given sizes.</summary>
public partial class PizzaArt
{
    private const int Radius = 86;

    /// <summary>Degrees per slice, 360 in all.</summary>
    [Parameter, EditorRequired] public int[] Slicing { get; set; } = [];

    /// <summary>Degrees the whole pizza is turned.</summary>
    [Parameter] public int Turn { get; set; }

    private IEnumerable<string> Slices()
    {
        var from = Turn;
        foreach (var size in Slicing)
        {
            var (x1, y1) = At(from, Radius);
            // Two arcs, because one arc of half a circle goes visibly flat when its ends are rounded.
            var (x2, y2) = At(from + size / 2, Radius);
            var (x3, y3) = At(from + size, Radius);
            yield return $"M100 100 L{x1} {y1} A{Radius} {Radius} 0 0 1 {x2} {y2} A{Radius} {Radius} 0 0 1 {x3} {y3} Z";
            from += size;
        }
    }

    /// <summary>Spread within each slice, so that none is cut in half.</summary>
    private IEnumerable<(int X, int Y)> Toppings()
    {
        var from = Turn;
        foreach (var size in Slicing)
        {
            var count = int.Max(1, size / 50);
            for (var i = 0; i < count; i++)
                yield return At(from + size * (2 * i + 1) / (2 * count), 58);
            from += size;
        }
    }

    private static (int X, int Y) At(int degrees, int radius)
    {
        var (sin, cos) = double.SinCos(double.DegreesToRadians(degrees));
        return (100 + (int)double.Round(radius * cos), 100 + (int)double.Round(radius * sin));
    }
}
