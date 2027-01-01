using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.PixelArt;

/// <summary>Copy a small picture onto squared paper. Pull the finger to paint many squares in one go.</summary>
public partial class PixelArtPage
{
    /// <param name="Name">Danish, with its article.</param>
    private sealed record Picture(string Name, params string[] Rows);

    private const char Empty = '.';

    private static readonly Dictionary<char, (string Name, string Colour)> Colours = new()
    {
        ['r'] = ("rød", "#ef4444"), ['y'] = ("gul", "#ffd21f"), ['o'] = ("orange", "#ff8f3d"), ['g'] = ("grøn", "#35b04a"),
        ['b'] = ("blå", "#2f86ea"), ['p'] = ("lyserød", "#ff9fc8"), ['n'] = ("brun", "#9a6236"), ['k'] = ("sort", "#2b2440")
    };

    private static readonly Picture[] Small =
    [
        new("et hjerte", "rr..rr", "rrrrrr", "rrrrrr", "rrrrrr", ".rrrr.", "..rr.."),
        new("en and", ".yyy..", "oyky..", ".yyy..", ".yyyyy", ".yyyy.", "..oo.."),
        new("en svamp", ".rrrr.", "rprrpr", "rrrrrr", "..nn..", "..nn..", "gggggg")
    ];

    private static readonly Picture[] Large =
    [
        new("en raket", "...rr...", "..rrrr..", "..bbbb..", "..byyb..", "..bbbb..", ".rbbbbr.", "rrbbbbrr", "...oo..."),
        new("en kat", "n......n", "nn....nn", "nnnnnnnn", "ngnnnngn", "nnnppnnn", "nnnnnnnn", ".nnnnnn.", "..nnnn.."),
        new("en fisk", "........", "..bbb..b", ".bbbbbbb", "bkbbybbb", "bbbbybbb", ".bbbbbbb", "..bbb..b", "........"),
        new("et træ", "...gg...", "..gggg..", ".grgggg.", ".ggggrg.", "..gggg..", "...nn...", "...nn...", "gggggggg")
    ];

    private readonly Deck<Picture> _small = new(Small);
    private readonly Deck<Picture> _large = new(Large);
    private Picture _picture = Small[0];
    private char[] _goal = [];
    private char[] _pixels = [];
    private char[] _palette = [];
    private char _chosen;
    private bool _erasing;
    private DrawPoint _finger;
    private int _size;
    private int _play;

    protected override string GameId => "shapes/pixel-art";

    public override int TotalRounds => 4;

    protected override void SetupRound()
    {
        _play++;
        _picture = (Round < 2 ? _small : _large).Draw();
        _size = _picture.Rows.Length;
        _goal = string.Concat(_picture.Rows).ToCharArray();
        _pixels = Enumerable.Repeat(Empty, _goal.Length).ToArray();
        _palette = _goal.Where(pixel => pixel != Empty).Distinct().ToArray();
        _chosen = _palette[0];
        Prompt = $"Mal {_picture.Name} på det ternede papir, så de to billeder er ens!";
    }

    private static string ColourOf(char pixel) => pixel == Empty ? "#ffffff" : Colours[pixel].Colour;

    private async Task PaintAsync(DrawEvent draw)
    {
        if (Locked || draw.Phase == DrawPhase.End) return;
        if (draw.Phase == DrawPhase.Start)
        {
            _finger = draw.Point;
            // Starting on a square that already has this colour rubs out instead.
            _erasing = _chosen == Empty || (At(draw.Point) is { } first && _pixels[first] == _chosen);
        }

        var changed = false;
        foreach (var point in _finger.StepsTo(draw.Point, 4))
        {
            if (At(point) is not { } pixel) continue;
            var wanted = _erasing ? Empty : _chosen;
            changed |= _pixels[pixel] != wanted;
            _pixels[pixel] = wanted;
        }

        _finger = draw.Point;
        if (changed) await Audio.PlayAsync(_erasing ? Sound.Pop : Sound.Drop);
    }

    private int? At(DrawPoint point)
    {
        var (column, row) = ((int)double.Floor(point.X / 10), (int)double.Floor(point.Y / 10));
        return column >= 0 && column < _size && row >= 0 && row < _size ? row * _size + column : null;
    }

    private Task CheckAsync() => _pixels.SequenceEqual(_goal)
        ? CorrectAsync($"Sådan! Du har malet {_picture.Name}!")
        : WrongAsync("sheet");
}
