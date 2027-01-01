using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Coding.LoopRobot;

/// <summary>Only room for a few cards, but the robot starts over at the end of the program until it arrives.</summary>
public partial class LoopRobotPage
{
    // Each way is the same few steps again and again. The solution is one that fits; any other that arrives is fine too.
    private static readonly (string Solution, string[] Map)[] Levels =
    [
        ("F", [">....G"]),
        ("FFR", [">..", "G#.", "..."]),
        ("FRFL", [">.##", "#..#", "##.G"]),
        ("FLFR", ["##.G", "#..#", ">.##"]),
        ("FFRFL", [">..###", "##...#", "####.G"])
    ];

    private static readonly CodeCard[] Cards = [CodeCard.Left, CodeCard.Forward, CodeCard.Right];

    private CodeCard[] _solution = [];
    private int _slots;
    private int _play;

    protected override string GameId => "coding/loop-robot";

    public override int TotalRounds => Levels.Length;

    /// <summary>The next card of the solution, as long as the program so far agrees with it.</summary>
    private CodeCard? HintCard => ShowHint && Program.Count < _solution.Length && Program.SequenceEqual(_solution.Take(Program.Count))
        ? _solution[Program.Count]
        : null;

    protected override void SetupRound()
    {
        _play++;
        var (solution, map) = Levels[Round];
        Enter(new RobotWorld(map));
        _solution = solution.Select(step => step switch { 'L' => CodeCard.Left, 'R' => CodeCard.Right, _ => CodeCard.Forward }).ToArray();
        _slots = _solution.Length;
        Prompt = Round == 0
            ? "Robotten gentager sit program igen og igen. Den behøver kun ét kort for at nå batteriet!"
            : $"Robotten gentager programmet, til den er fremme. Brug kun {Danish.Number(_slots)} kort!";
    }

    /// <summary>Over and over. Gives up when a round ends the way an earlier one did, since it would go on forever.</summary>
    protected override IEnumerable<(CodeCard Card, int Place)> Plan()
    {
        var seen = new HashSet<RobotState>();
        while (seen.Add(Robot.Normalised))
            for (var place = 0; place < Program.Count; place++)
                yield return (Program[place], place);
    }
}
