using BlazorUI.Features.Logic.PictureSudoku.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.PictureSudoku;

public partial class PictureSudokuPage
{
    // Rows and columns, and how many cells are open.
    private static readonly (int Size, int Open)[] Levels = [(3, 1), (3, 3), (4, 3), (4, 5), (4, 7)];

    private readonly Deck<string> _allFruits = new(["🍎", "🍌", "🍇", "🍊", "🍓", "🥝", "🍉", "🍍"]);
    private FruitGrid _grid = new(3, 1);
    private string[] _fruits = [];
    private int _play;

    protected override string GameId => "logic/picture-sudoku";

    public override int TotalRounds => Levels.Length;

    private int? HintFruit => ShowHint && !_grid.IsComplete ? _grid.SymbolAt(_grid.NextCell) : null;

    protected override void SetupRound()
    {
        _play++;
        var (size, open) = Levels[Round];
        _grid = new FruitGrid(size, open);
        _fruits = _allFruits.Draw(size);
        Prompt = "Hver frugt må kun være der én gang på hver linje, både på tværs og nedad. Hvad mangler?";
    }

    private async Task PlaceAsync(DropResult drop)
    {
        var cell = int.Parse(drop.Target);
        if (Locked || _grid.IsFilled(cell)) return;
        if (int.Parse(drop.Item) != _grid.SymbolAt(cell))
        {
            await WrongAsync(drop.Target);
            return;
        }

        _grid.Fill(cell);
        await Audio.PlayAsync(Sound.Drop);
        if (_grid.IsComplete) await CorrectAsync();
    }
}
