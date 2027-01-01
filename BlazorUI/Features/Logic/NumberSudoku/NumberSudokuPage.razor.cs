using BlazorUI.Features.Logic.NumberSudoku.Models;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.NumberSudoku;

/// <summary>A 4 × 4 sudoku with the numbers 1 to 4. Every row and column holds each number once.</summary>
public partial class NumberSudokuPage
{
    private static readonly int[] OpenCells = [4, 6, 8, 9, 10];

    private NumberGrid _grid = new(4);
    private int? _chosen;
    private int _play;

    protected override string GameId => "logic/number-sudoku";

    public override int TotalRounds => OpenCells.Length;

    private int? HintNumber => ShowHint && !_grid.IsComplete ? _grid.NumberAt(_grid.NextCell) : null;

    protected override void SetupRound()
    {
        _play++;
        _chosen = null;
        _grid = new NumberGrid(OpenCells[Round]);
        Prompt = "Hvert tal må kun stå én gang på hver linje, både på tværs og nedad. Hvad mangler?";
    }

    private async Task ChooseAsync(int number)
    {
        if (Locked) return;
        _chosen = number;
        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync(Danish.Number(number));
    }

    private async Task PlaceAsync(int cell)
    {
        if (Locked || _grid.IsFilled(cell) || _chosen is not { } number) return;
        if (number != _grid.NumberAt(cell))
        {
            await WrongAsync(cell.ToString());
            return;
        }

        _grid.Fill(cell);
        await Audio.PlayAsync(Sound.Drop);
        if (_grid.IsComplete) await CorrectAsync();
    }
}
