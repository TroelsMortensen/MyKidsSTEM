using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Coding.MagicButton;

/// <summary>A first function: one card stands for several steps, and without it the program does not fit.</summary>
public partial class MagicButtonPage
{
    private static readonly (string Meaning, int Slots, string[] Map)[] Levels =
    [
        ("FF", 3, [">.....G"]),
        ("FFR", 3, [">..", "##.", "G.."]),
        ("FRFL", 3, [">.##", "#..#", "##.G"]),
        ("FFF", 5, [">...", "###.", "###.", "G..."]),
        ("FFL", 5, ["G..", "##.", "...", "##.", ">.."])
    ];

    private CodeCard[] _meaning = [];
    private CodeCard[] _cards = [];
    private HashSet<(int, int)> _way = [];
    private int _slots;
    private int _play;

    protected override string GameId => "coding/magic-button";

    public override int TotalRounds => Levels.Length;

    private HashSet<(int, int)> Trail => ShowHint ? _way : [];

    protected override void SetupRound()
    {
        _play++;
        (var meaning, _slots, var map) = Levels[Round];
        Enter(new RobotWorld(map));
        _meaning = meaning.Select(step => step switch { 'L' => CodeCard.Left, 'R' => CodeCard.Right, _ => CodeCard.Forward }).ToArray();
        var magic = new CodeCard("magic", "Trylleknappen", "🔮", [.. _meaning.SelectMany(card => card.Steps)]);
        _cards = [CodeCard.Left, CodeCard.Forward, CodeCard.Right, magic];
        _way = RobotBoard.CellsOn(World, World.Start, World.Solve(World.Start, _cards));
        Prompt = "Trylleknappen kan flere ting på én gang! Brug den, så robotten når batteriet.";
    }
}
