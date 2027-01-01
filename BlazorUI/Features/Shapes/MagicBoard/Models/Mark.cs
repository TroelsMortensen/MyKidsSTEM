using System.Globalization;
using BlazorUI.Shared.Components;

namespace BlazorUI.Features.Shapes.MagicBoard.Models;

public enum Brush { Neon, Chalk, Rainbow, Spray, Glitter }

/// <summary>One stroke or one stamp on the board. A stroke is a few SVG paths on top of each other.</summary>
public sealed class Mark
{
    public sealed class Layer(string colour, string width, string opacity, string? dashes = null)
    {
        public string Colour { get; } = colour;
        public string Width { get; } = width;
        public string Opacity { get; } = opacity;
        public string? Dashes { get; } = dashes;
        public string Path { get; set; } = "";
    }

    private const int RainbowColours = 12;

    private readonly Brush _brush;
    private DrawPoint _last;
    private int _steps;

    private Mark(DrawPoint at, bool mirrored, Brush brush, string? stamp, params Layer[] layers) =>
        (_last, Mirrored, _brush, Stamp, Layers) = (at, mirrored, brush, stamp, layers);

    public bool Mirrored { get; }
    public string? Stamp { get; }
    public Layer[] Layers { get; }

    /// <summary>Where a stamp sits, in whole units.</summary>
    public (int X, int Y) At => ((int)_last.X, (int)_last.Y);

    /// <summary>Grows with every change, so that finished marks need not be drawn again.</summary>
    public int Version { get; private set; }

    public static Mark Stamped(string stamp, DrawPoint at, bool mirrored) => new(at, mirrored, Brush.Neon, stamp);

    public static Mark Started(Brush brush, string colour, DrawPoint at, bool mirrored)
    {
        Layer[] layers = brush switch
        {
            Brush.Neon => [new(colour, "7", ".25"), new(colour, "3.4", ".7"), new("#ffffff", "1.2", "1")],
            Brush.Chalk => [new(colour, "4", ".35"), new(colour, "3.2", ".75", ".5 .9")],
            Brush.Rainbow => [.. Enumerable.Range(0, RainbowColours).Select(i => new Layer($"hsl({i * 360 / RainbowColours} 100% 65%)", "4.5", "1"))],
            Brush.Spray => [new(colour, ".9", ".8")],
            _ => [new(colour, "1.2", "1"), new("#ffffff", ".8", "1"), new("#ffd93b", "1", "1")]
        };
        var mark = new Mark(at, mirrored, brush, null, layers);
        mark.Add(at, at);
        return mark;
    }

    public void ExtendTo(DrawPoint point)
    {
        if (_last.DistanceTo(point) < 0.8) return;
        foreach (var next in _last.StepsTo(point, 3))
        {
            Add(_last, next);
            _last = next;
        }
    }

    private void Add(DrawPoint from, DrawPoint to)
    {
        Version++;
        _steps++;
        switch (_brush)
        {
            case Brush.Rainbow:
                Layers[_steps % RainbowColours].Path += $"M{from}L{to}";
                break;
            case Brush.Spray:
                for (var i = 0; i < 9; i++) Dot(Layers[0], to, 5.5);
                break;
            case Brush.Glitter:
                foreach (var layer in Layers) Dot(layer, to, 2.6);
                break;
            default:
                foreach (var layer in Layers) layer.Path += layer.Path == "" ? $"M{from}L{to}" : $"L{to}";
                break;
        }
    }

    /// <summary>A line of no length with a round end is a dot.</summary>
    private static void Dot(Layer layer, DrawPoint around, double reach)
    {
        var (angle, distance) = (Random.Shared.NextDouble() * double.Tau, Random.Shared.NextDouble() * reach);
        layer.Path += string.Create(CultureInfo.InvariantCulture,
            $"M{around.X + distance * double.Cos(angle):0.#},{around.Y + distance * double.Sin(angle):0.#}h.01");
    }
}
