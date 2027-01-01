using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.Nonogram;

/// <summary>A small picture hidden in a grid. The numbers say how many squares in a row belong to it.</summary>
public partial class NonogramPage
{
    private sealed record Puzzle(string Name, string[] Rows)
    {
        public int Size => Rows.Length;
        public bool Filled(int row, int column) => Rows[row][column] == '#';
    }

    private static readonly Puzzle[] Puzzles =
    [
        new("et hjerte", ["..#.#", ".###.", ".###.", "..#..", "....."]),
        new("en kop", [".###.", ".#.#.", ".###.", "..#..", ".###."]),
        new("et anker", ["..#..", ".###.", "..#..", "#.#.#", ".###."]),
        new("et hus", ["..#..", ".###.", "#####", ".#.#.", ".###."]),
        new("en and", ["..##.", ".###.", "..#..", ".###.", "..##."])
    ];

    private Puzzle _puzzle = Puzzles[0];
    private bool[] _paint = [];
    private int _play;

    protected override string GameId => "logic/nonogram";

    public override int TotalRounds => Puzzles.Length;

    protected override void SetupRound()
    {
        _play++;
        _puzzle = Puzzles[Round];
        _paint = new bool[_puzzle.Size * _puzzle.Size];
        Prompt = $"Mal felterne, så billedet bliver {_puzzle.Name}. Tallene siger hvor mange felter der hører til.";
    }

    private int RowCount(int row) => _puzzle.Rows[row].Count(cell => cell == '#');

    private int ColumnCount(int column) => Enumerable.Range(0, _puzzle.Size).Count(row => _puzzle.Filled(row, column));

    private async Task ToggleAsync(int cell)
    {
        if (Locked) return;
        _paint[cell] = !_paint[cell];
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync()
    {
        var right = Enumerable.Range(0, _paint.Length).All(cell => _paint[cell] == _puzzle.Filled(cell / _puzzle.Size, cell % _puzzle.Size));
        return right ? CorrectAsync($"Ja! Det er {_puzzle.Name}!") : WrongAsync("grid");
    }
}
