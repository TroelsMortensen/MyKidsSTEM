using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.PictureSudoku.Models;

/// <summary>
/// A square where every row and column holds each symbol once, with some cells left open.
/// It can always be solved without guessing: at every step some cell has only one possible symbol.
/// </summary>
public sealed class FruitGrid
{
    private readonly int[] _solution;
    private readonly bool[] _filled;

    public FruitGrid(int size, int open)
    {
        Size = size;
        _solution = Solution(size);
        do
        {
            var holes = Chance.Shuffled(Enumerable.Range(0, size * size)).Take(open).ToHashSet();
            _filled = Enumerable.Range(0, size * size).Select(cell => !holes.Contains(cell)).ToArray();
        } while (!CanBeSolved());

        Given = [.. _filled];
    }

    public int Size { get; }

    /// <summary>The cells that were filled from the start.</summary>
    public IReadOnlyList<bool> Given { get; }

    public bool IsComplete => _filled.All(filled => filled);

    /// <summary>An open cell that can be worked out from what is there now, or -1 when none is open.</summary>
    public int NextCell => FindEasyCell(_filled);

    public bool IsFilled(int cell) => _filled[cell];

    /// <summary>The symbol that belongs in the cell, counted from 0.</summary>
    public int SymbolAt(int cell) => _solution[cell];

    public void Fill(int cell) => _filled[cell] = true;

    /// <summary>Each row is the one above moved along; then rows, columns and symbols are mixed.</summary>
    private static int[] Solution(int size)
    {
        var numbers = Enumerable.Range(0, size).ToArray();
        var (rows, columns, symbols) = (Chance.Shuffled(numbers), Chance.Shuffled(numbers), Chance.Shuffled(numbers));
        return (from row in rows from column in columns select symbols[(row + column) % size]).ToArray();
    }

    private bool CanBeSolved()
    {
        bool[] filled = [.. _filled];
        for (var cell = FindEasyCell(filled); cell >= 0; cell = FindEasyCell(filled)) filled[cell] = true;
        return filled.All(done => done);
    }

    private int FindEasyCell(bool[] filled) => Enumerable.Range(0, filled.Length)
        .FirstOrDefault(cell => !filled[cell] && SeenFrom(cell, filled) == Size - 1, -1);

    /// <summary>How many different symbols share a row or column with the cell.</summary>
    private int SeenFrom(int cell, bool[] filled) => Enumerable.Range(0, filled.Length)
        .Where(other => filled[other] && (other / Size == cell / Size || other % Size == cell % Size))
        .Select(other => _solution[other])
        .Distinct()
        .Count();
}
