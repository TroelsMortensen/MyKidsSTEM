using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.ShapeSorter;

public partial class ShapeSorterPage
{
    private sealed record Shape(string Id, string Name, string Colour, string Path);

    private static readonly Shape[] Shapes =
    [
        new("circle", "cirkel", "#ff5d5d", "M50 6 A44 44 0 1 1 49.9 6 Z"),
        new("square", "firkant", "#2f98ea", "M12 12 H88 V88 H12 Z"),
        new("triangle", "trekant", "#ffc53d", "M50 8 L94 90 H6 Z"),
        new("star", "stjerne", "#ff8f3d", "M50 4 L63 37 L98 38 L70 60 L80 95 L50 75 L20 95 L30 60 L2 38 L37 37 Z"),
        new("heart", "hjerte", "#f2609f", "M50 92 C-18 48 14 2 50 28 C86 2 118 48 50 92 Z"),
        new("rectangle", "rektangel", "#35c46a", "M4 28 H96 V74 H4 Z"),
        new("hexagon", "sekskant", "#8a63f0", "M27 10 H73 L96 50 L73 90 H27 L4 50 Z"),
        new("moon", "måne", "#f0b429", "M64 6 A45 45 0 1 0 94 70 A38 38 0 0 1 64 6 Z")
    ];

    private readonly HashSet<string> _fitted = [];
    private Shape[] _holes = [];
    private Shape[] _pieces = [];
    private int _play;

    protected override string GameId => "shapes/shape-sorter";

    public override int TotalRounds => 4;

    private string? HintShape => _pieces.FirstOrDefault(shape => !_fitted.Contains(shape.Id))?.Id;

    protected override void SetupRound()
    {
        _play++;
        _fitted.Clear();
        // The first round sticks to the three basic shapes.
        _holes = Round == 0 ? Chance.Shuffled(Shapes.Take(3)) : Chance.Shuffled(Shapes).Take(Round + 2).ToArray();
        _pieces = Chance.Scrambled(_holes);
        Prompt = "Læg formerne i de rigtige huller!";
    }

    private async Task FitAsync(DropResult drop)
    {
        if (Locked || _fitted.Contains(drop.Target)) return;

        if (drop.Item != drop.Target)
        {
            await WrongAsync(drop.Target);
            return;
        }

        _fitted.Add(drop.Target);
        await Audio.PlayAsync(Sound.Drop);
        if (_fitted.Count == _holes.Length)
            await CorrectAsync();
        else
            _ = Audio.SpeakAsync(_holes.First(shape => shape.Id == drop.Target).Name);
    }
}
