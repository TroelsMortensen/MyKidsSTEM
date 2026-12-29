using BlazorUI.Features.Logic.RobotPath.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.RobotPath;

public partial class RobotPathPage
{
    private const int MaxMoves = 12;

    private readonly List<Move> _program = [];
    private Level _level = Level.All[0];
    private HashSet<Cell> _hintPath = [];
    private Cell _robot;
    private int _step = -1;
    private bool _running;
    private bool _crashed;

    protected override string GameId => "logic/robot-path";

    public override int TotalRounds => Level.All.Count;

    protected override void SetupRound()
    {
        _level = Level.All[Round];
        _hintPath = [.. _level.ShortestPath()];
        _program.Clear();
        _running = false;
        ResetRobot();
        Prompt = "Vis robotten vej til stjernen! Tryk på pilene, og så på start.";
    }

    private async Task AddAsync(Move move)
    {
        if (Locked || _running || _program.Count >= MaxMoves) return;
        _program.Add(move);
        await Audio.PlayAsync(Sound.Pop);
    }

    private async Task RemoveAsync(int index)
    {
        if (Locked || _running) return;
        _program.RemoveAt(index);
        await Audio.PlayAsync(Sound.Drop);
    }

    /// <summary>Runs the whole plan. A plan that misses is kept, so the child can fix it instead of starting over.</summary>
    private async Task RunAsync()
    {
        if (Locked || _running) return;
        _running = true;

        for (_step = 0; _step < _program.Count; _step++)
        {
            var next = _program[_step].From(_robot);
            if (!_level.CanEnter(next))
            {
                _crashed = true;
                break;
            }

            _robot = next;
            StateHasChanged();
            await Audio.PlayAsync(Sound.Step);
            await PauseAsync(480);
            if (Lifetime.IsCancellationRequested) return;
            if (_robot == _level.Goal) break;
        }

        if (_robot == _level.Goal)
        {
            await CorrectAsync("Bip bop! Robotten fandt stjernen!");
            return;
        }

        await WrongAsync("board");
        await PauseAsync(400);
        ResetRobot();
        _running = false;
    }

    private void ResetRobot()
    {
        _robot = _level.Start;
        _step = -1;
        _crashed = false;
    }
}
