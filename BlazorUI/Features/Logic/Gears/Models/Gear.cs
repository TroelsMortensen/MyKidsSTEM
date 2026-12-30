using System.Text;

namespace BlazorUI.Features.Logic.Gears.Models;

/// <summary>A gear in a row where each one drives the next.</summary>
/// <param name="X">Centre, in the units of the drawing.</param>
/// <param name="Path">SVG path around 0,0, turned so that its teeth fit between those of the gear before it.</param>
/// <param name="Clockwise">Neighbours always turn opposite ways.</param>
public sealed record Gear(int Teeth, int X, string Path, bool Clockwise)
{
    private const int UnitsPerTooth = 10; // radius per tooth: the same for all sizes, or the teeth would not fit
    private const int ToothHeight = 10;

    /// <summary>From the centre to the tips of the teeth.</summary>
    public int Reach => ReachOf(Teeth);

    public static int ReachOf(int teeth) => teeth * UnitsPerTooth + ToothHeight;

    /// <summary>Places the gears from left to right with their teeth in each other.</summary>
    public static Gear[] Row(IReadOnlyList<int> sizes)
    {
        var gears = new Gear[sizes.Count];
        var x = 0;
        var angle = 0d; // of one of the teeth, in degrees
        for (var i = 0; i < sizes.Count; i++)
        {
            var pitch = 360d / sizes[i];
            if (i == 0)
            {
                x = ReachOf(sizes[0]);
            }
            else
            {
                // Where the gear before has a tooth on its right side, this one has a gap on its left side.
                x += (sizes[i - 1] + sizes[i]) * UnitsPerTooth;
                angle = 180 - (angle / (360d / sizes[i - 1]) + .5) * pitch;
            }

            gears[i] = new Gear(sizes[i], x, Outline(sizes[i], angle), i % 2 == 0);
        }

        return gears;
    }

    public static string Outline(int teeth, double angle = 0)
    {
        var pitch = 360d / teeth;
        var path = new StringBuilder();
        for (var tooth = 0; tooth < teeth; tooth++)
        {
            var middle = angle + tooth * pitch;
            Add(middle - .3 * pitch, -ToothHeight - 2);
            Add(middle - .15 * pitch, ToothHeight);
            Add(middle + .15 * pitch, ToothHeight);
            Add(middle + .3 * pitch, -ToothHeight - 2);
        }

        return path.Append('Z').ToString();

        void Add(double degrees, int height)
        {
            var (sin, cos) = double.SinCos(double.DegreesToRadians(degrees));
            var radius = teeth * UnitsPerTooth + height;
            path.Append(path.Length == 0 ? 'M' : 'L').Append((int)double.Round(radius * cos)).Append(' ').Append((int)double.Round(radius * sin));
        }
    }
}
