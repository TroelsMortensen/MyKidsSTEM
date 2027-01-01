using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.PaintRobot;

/// <summary>The robot lights every tile it stands on. Write a program that lights them all.</summary>
public partial class PaintRobotPage
{
    private static readonly string[][] Maps =
    [
        [">.", ".G"],
        [">..", "...", "..G"],
        [">.#", "...", "#.G"],
        [">...", "###.", "G..."],
        [">..#.", ".##..", "...#G"]
    ];

    private static readonly CodeCard[] Cards = [CodeCard.Left, CodeCard.Forward, CodeCard.Right];

    private readonly List<CodeCard> _program = [];
    private RobotWorld _world = new(">G");
    private RobotState _robot;
    private HashSet<(int, int)> _lit = [];
    private HashSet<(int, int)> _need = [];
    private bool _running;
    private int _run;
    private int _step = -1;
    private int _play;

    protected override string GameId => "coding/paint-robot";

    public override int TotalRounds => Maps.Length;

    protected override void SetupRound()
    {
        _play++;
        _run++;
        _program.Clear();
        _world = new RobotWorld(Maps[Round]);
        ResetRobot();
        _need = [];
        for (var row = 0; row < _world.Rows; row++)
        for (var column = 0; column < _world.Columns; column++)
            if (!_world.IsWall(row, column)) _need.Add((row, column));
        Prompt = "Robotten tænder de felter, den står på. Lav et program, så alle felterne lyser!";
    }

    private void ResetRobot()
    {
        _robot = _world.Start;
        _lit = [(_robot.Row, _robot.Column)];
        _running = false;
        _step = -1;
    }

    private async Task AddAsync(CodeCard card)
    {
        if (Locked || _running || _program.Count >= 16) return;
        _program.Add(card);
        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync(card.Name);
    }

    private async Task RemoveAsync(int place)
    {
        if (Locked || _running) return;
        _program.RemoveAt(place);
        await Audio.PlayAsync(Sound.Drop);
    }

    private async Task RunAsync()
    {
        if (Locked || _running || _program.Count == 0) return;
        var run = ++_run;
        ResetRobot();
        _running = true;
        for (_step = 0; _step < _program.Count; _step++)
        {
            foreach (var command in _program[_step].Steps)
            {
                if (_world.After(_robot, command) is not { } next)
                {
                    await WrongAsync("board");
                    await PauseAsync(500);
                    if (run == _run) ResetRobot();
                    return;
                }

                _robot = next;
                _lit.Add((_robot.Row, _robot.Column));
                StateHasChanged();
                await Audio.PlayAsync(Sound.Step);
                await PauseAsync(380);
                if (run != _run || Lifetime.IsCancellationRequested) return;
            }
        }

        if (_need.IsSubsetOf(_lit))
        {
            await CorrectAsync("Alle felterne lyser!");
            return;
        }

        await WrongAsync("board");
        await PauseAsync(600);
        if (run == _run) ResetRobot();
    }

    private async Task ClearAsync()
    {
        if (Locked) return;
        _run++;
        _program.Clear();
        ResetRobot();
        await Audio.PlayAsync(Sound.Drop);
    }
}
