using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.WhereDoesItEnd;

/// <summary>Read a program and work out where the robot will stop. Then it drives, and shows whether that was right.</summary>
public partial class WhereDoesItEndPage
{
    private static readonly int[] Lengths = [2, 3, 4, 5, 6];
    private static readonly RobotWorld Floor = new("....", ".^..", "....", "....");
    private static readonly CodeCard[] Cards = [CodeCard.Forward, CodeCard.Forward, CodeCard.Left, CodeCard.Right];

    private CodeCard[] _program = [];
    private RobotState _start;
    private RobotState _robot;
    private (int Row, int Column) _answer;
    private bool _driving;
    private int _step = -1;
    private int _play;

    protected override string GameId => "coding/where-does-it-end";

    public override int TotalRounds => Lengths.Length;

    protected override void SetupRound()
    {
        _play++;
        _step = -1;
        _driving = false;
        do
        {
            _start = new RobotState(Chance.Between(0, Floor.Rows - 1), Chance.Between(0, Floor.Columns - 1), Chance.Between(0, 3), false);
            _program = Enumerable.Range(0, Lengths[Round]).Select(_ => Cards[Chance.Between(0, Cards.Length - 1)]).ToArray();
        } while (!IsInteresting());

        _robot = _start;
        Prompt = "Læs robottens program. Hvor ender den? Tryk på feltet!";
    }

    /// <summary>Stays on the floor, ends somewhere else, turns when it is long enough, and never turns twice in a row.</summary>
    private bool IsInteresting()
    {
        if (Floor.Walk(_start, _program.SelectMany(card => card.Steps)) is not { } way) return false;
        _answer = (way[^1].Row, way[^1].Column);
        bool IsTurn(CodeCard card) => card != CodeCard.Forward;
        return _answer != (_start.Row, _start.Column)
               && !IsTurn(_program[^1])
               && (_program.Length < 3 || _program.Any(IsTurn))
               && !_program.Zip(_program.Skip(1)).Any(two => IsTurn(two.First) && IsTurn(two.Second));
    }

    private string ClassOf((int Row, int Column) cell) => StateClass($"{cell.Row},{cell.Column}", cell == _answer);

    private async Task GuessAsync((int Row, int Column) cell)
    {
        if (Locked || _driving) return;
        if (cell != _answer)
        {
            await WrongAsync($"{cell.Row},{cell.Column}");
            return;
        }

        _driving = true;
        for (_step = 0; _step < _program.Length; _step++)
        {
            _robot = Floor.After(_robot, _program[_step].Steps[0])!.Value;
            StateHasChanged();
            await Audio.PlayAsync(Sound.Step);
            await PauseAsync(430);
            if (Lifetime.IsCancellationRequested) return;
        }

        await CorrectAsync("Ja! Du kan læse et program!");
    }
}
