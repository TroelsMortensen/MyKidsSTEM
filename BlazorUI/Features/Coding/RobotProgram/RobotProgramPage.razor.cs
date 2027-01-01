using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Coding.RobotProgram;

/// <summary>
/// Write the whole program first, then run it. Unlike the arrows in Hjælp robotten, left and right are turns,
/// seen from the robot. The last rooms have a locked door.
/// </summary>
public partial class RobotProgramPage
{
    private static readonly string[][] Maps =
    [
        [">.G"],
        [">..", "..G"],
        [".G.", "#.#", ".<."],
        ["v#G", ".#.", "..."],
        ["K.>DG"],
        ["K#G", "v.D"],
        ["G#K.", "D#.^", "...."]
    ];

    private const int FirstRoomWithKey = 4;

    private static readonly CodeCard[] Simple = [CodeCard.Left, CodeCard.Forward, CodeCard.Right];

    private CodeCard[] _cards = Simple;
    private HashSet<(int, int)> _way = [];
    private int _play;

    protected override string GameId => "coding/robot-program";

    public override int TotalRounds => Maps.Length;

    private HashSet<(int, int)> Trail => ShowHint ? _way : [];

    protected override void SetupRound()
    {
        _play++;
        Enter(new RobotWorld(Maps[Round]));
        _cards = Round < 2 ? Simple : [.. Simple, CodeCard.Around];
        _way = RobotBoard.CellsOn(World, World.Start, World.Solve(World.Start, _cards));
        Prompt = Round < FirstRoomWithKey
            ? "Robotten mangler strøm! Lav et program, der fører den hen til batteriet, og tryk på start."
            : "Døren er låst! Robotten skal hente nøglen først, og så finde batteriet.";
    }
}
