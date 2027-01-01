using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.DrawingRobot;

/// <summary>The robot draws a line wherever it drives. Write the program that draws the dotted figure.</summary>
public partial class DrawingRobotPage
{
    /// <summary>A line between two neighbouring dots, always written from the upper left one.</summary>
    private readonly record struct Line(int Row, int Column, bool Down);

    private const int Columns = 4, Rows = 4, Gap = 40;

    // The robot starts at the lower left, one dot up, facing up.
    private static readonly string[] Figures = ["FF", "FRF", "FRFLFRF", "FRFRFRF", "FFRFRFFRF", "FFRFFRFRF"];
    private static readonly string[] Names = ["en streg", "et hjørne", "en trappe", "en firkant", "en dør", "en snegl"];

    private static readonly CodeCard[] Cards = [CodeCard.Left, CodeCard.Forward, CodeCard.Right];

    private readonly List<CodeCard> _program = [];
    private readonly HashSet<Line> _goal = [];
    private readonly HashSet<Line> _drawn = [];
    private CodeCard[] _solution = [];
    private int _row, _column, _turns;
    private bool _running;
    private int _run;
    private int _step = -1;
    private int _play;

    protected override string GameId => "coding/drawing-robot";

    public override int TotalRounds => Figures.Length;

    private CodeCard? HintCard => ShowHint && _program.Count < _solution.Length && _program.SequenceEqual(_solution.Take(_program.Count))
        ? _solution[_program.Count]
        : null;

    protected override void SetupRound()
    {
        _play++;
        _run++;
        _program.Clear();
        _solution = Figures[Round].Select(step => step switch { 'L' => CodeCard.Left, 'R' => CodeCard.Right, _ => CodeCard.Forward }).ToArray();

        PutBack();
        foreach (var card in _solution) Move(card);
        _goal.Clear();
        _goal.UnionWith(_drawn);
        PutBack();
        Prompt = $"Robotten tegner, når den kører. Lav et program, så den tegner {Names[Round]}!";
    }

    private static int Middle(int index) => index * Gap + Gap / 2;

    private static string PathOf(Line line) =>
        $"M{Middle(line.Column)} {Middle(line.Row)}{(line.Down ? "v" : "h")}{Gap}";

    private void PutBack()
    {
        (_row, _column, _turns, _step, _running) = (Rows - 1, 0, 0, -1, false);
        _drawn.Clear();
    }

    /// <summary>False when the robot would leave the paper.</summary>
    private bool Move(CodeCard card)
    {
        if (card == CodeCard.Left) _turns--;
        else if (card == CodeCard.Right) _turns++;
        else
        {
            var (down, right) = (_turns & 3) switch { 0 => (-1, 0), 1 => (0, 1), 2 => (1, 0), _ => (0, -1) };
            var (row, column) = (_row + down, _column + right);
            if (row is < 0 or >= Rows || column is < 0 or >= Columns) return false;
            _drawn.Add(new Line(int.Min(row, _row), int.Min(column, _column), down != 0));
            (_row, _column) = (row, column);
        }

        return true;
    }

    private async Task RunAsync()
    {
        if (Locked || _running || _program.Count == 0) return;
        var run = ++_run;
        PutBack();
        _running = true;
        for (_step = 0; _step < _program.Count; _step++)
        {
            if (!Move(_program[_step])) break;
            StateHasChanged();
            await Audio.PlayAsync(Sound.Step);
            await PauseAsync(430);
            if (run != _run || Lifetime.IsCancellationRequested) return;
        }

        if (_drawn.SetEquals(_goal))
        {
            await CorrectAsync($"Flot! Robotten tegnede {Names[Round]}!");
            return;
        }

        await WrongAsync("paper");
        await PauseAsync(900);
        if (run == _run) PutBack();
    }

    private async Task ResetAsync()
    {
        if (Locked) return;
        _run++;
        _program.Clear();
        PutBack();
        await Audio.PlayAsync(Sound.Drop);
    }
}
