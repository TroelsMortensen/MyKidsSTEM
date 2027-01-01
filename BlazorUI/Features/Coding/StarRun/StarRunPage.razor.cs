using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.StarRun;

/// <summary>Collect every star, then reach the battery. A first taste of visiting more than one place.</summary>
public partial class StarRunPage
{
    private static readonly string[][] Maps =
    [
        [">S.G"],
        [">S.", "..G"],
        [">.S", "..#", "..G"],
        ["S>.", ".#.", "..G"],
        [">S.#", "...S", "#..G"]
    ];

    private static readonly CodeCard[] Cards = [CodeCard.Left, CodeCard.Forward, CodeCard.Right];

    private readonly List<CodeCard> _program = [];
    private readonly HashSet<(int, int)> _stars = [];
    private RobotWorld _world = new(">G");
    private RobotState _robot;
    private HashSet<(int, int)> _taken = [];
    private bool _running;
    private int _run;
    private int _step = -1;
    private int _play;

    protected override string GameId => "coding/star-run";

    public override int TotalRounds => Maps.Length;

    protected override void SetupRound()
    {
        _play++;
        _run++;
        _program.Clear();
        var map = Maps[Round];
        _world = new RobotWorld(map.Select(row => row.Replace('S', '.')).ToArray());
        _stars.Clear();
        for (var row = 0; row < map.Length; row++)
        for (var column = 0; column < map[row].Length; column++)
            if (map[row][column] == 'S') _stars.Add((row, column));
        ResetRobot();
        Prompt = "Hent alle stjernerne, og kør så hen til batteriet!";
    }

    private void ResetRobot()
    {
        _robot = _world.Start;
        _taken = [];
        if (_stars.Contains((_robot.Row, _robot.Column))) _taken.Add((_robot.Row, _robot.Column));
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
                if (_stars.Contains((_robot.Row, _robot.Column))) _taken.Add((_robot.Row, _robot.Column));
                StateHasChanged();
                await Audio.PlayAsync(_taken.Contains((_robot.Row, _robot.Column)) ? Sound.Pop : Sound.Step);
                await PauseAsync(380);
                if (run != _run || Lifetime.IsCancellationRequested) return;
            }
        }

        if (_world.IsGoal(_robot) && _taken.Count == _stars.Count)
        {
            await CorrectAsync("Alle stjernerne er med!");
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
