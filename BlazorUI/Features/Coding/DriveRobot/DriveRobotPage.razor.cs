using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace BlazorUI.Features.Coding.DriveRobot;

/// <summary>Drive the robot directly, one button at a time. The arrow keys work too.</summary>
public partial class DriveRobotPage
{
    private static readonly string[][] Maps =
    [
        ["..G", "...", ">.."],
        ["#..G", ".#.#", "....", "^##."],
        [">..#G", ".#...", "...#."],
        ["K.#.G", "..D..", ">.#.."],
        ["..#K.", ".#...", "....#", "#.D##", "^#..G"],
        ["K.#...G", "..#.###", "#.#D#..", "v......"]
    ];

    private RobotWorld _world = new(Maps[0]);
    private RobotState _robot;
    private ElementReference _layout;
    private bool _crashed;
    private int _steps;
    private int _patience;
    private int _play;

    protected override string GameId => "coding/drive-robot";

    public override int TotalRounds => Maps.Length;

    /// <summary>The rest of the way, after two bumps or a lot of driving about.</summary>
    private IReadOnlyCollection<(int, int)> Trail => !Locked && (ShowHint || _steps > _patience)
        ? RobotBoard.CellsOn(_world, _robot, Solve())
        : [];

    protected override void SetupRound()
    {
        _play++;
        _world = new RobotWorld(Maps[Round]);
        _robot = _world.Start;
        _crashed = false;
        _steps = 0;
        _patience = 3 * Solve().Count;
        Prompt = Maps[Round].Any(row => row.Contains('D'))
            ? "Hent nøglen, så døren kan låses op, og kør robotten hen til batteriet!"
            : "Styr robotten hen til batteriet!";
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender) await _layout.FocusAsync(preventScroll: true);
    }

    private IReadOnlyList<CodeCard> Solve() => _world.Solve(_robot, [CodeCard.Forward, CodeCard.Left, CodeCard.Right]);

    private Task PressAsync(KeyboardEventArgs key) => key.Key switch
    {
        "ArrowUp" => DriveAsync(CodeCard.Forward),
        "ArrowDown" => DriveAsync(CodeCard.Back),
        "ArrowLeft" => DriveAsync(CodeCard.Left),
        "ArrowRight" => DriveAsync(CodeCard.Right),
        _ => Task.CompletedTask
    };

    private async Task DriveAsync(CodeCard card)
    {
        if (Locked || _crashed) return;
        _steps++;
        if (_world.After(_robot, card.Steps[0]) is not { } next)
        {
            _crashed = true;
            await WrongAsync("board");
            _crashed = false;
            return;
        }

        var foundKey = next.HasKey && !_robot.HasKey;
        _robot = next;
        if (_world.IsGoal(_robot))
        {
            await CorrectAsync("Bip bop! Nu har robotten strøm!");
            return;
        }

        await Audio.PlayAsync(foundKey ? Sound.Pop : Sound.Step);
        if (foundKey) _ = Audio.SpeakAsync("Nøglen! Nu kan du låse døren op!");
    }
}
