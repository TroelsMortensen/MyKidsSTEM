using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.NumberSudoku.Models;

/// <summary>A 4 × 4 square where every row and column holds 1, 2, 3 and 4 once.</summary>
public sealed class NumberGrid
{
    public const int Size = 4;

    private readonly int[] _solution;
    private readonly bool[] _filled;

    public NumberGrid(int open)
    {
        _solution = Solution();
        do
        {
            var holes = Chance.Shuffled(Enumerable.Range(0, Size * Size)).Take(open).ToHashSet();
            _filled = Enumerable.Range(0, Size * Size).Select(cell => !holes.Contains(cell)).ToArray();
        } while (!CanBeSolved());

        Given = [.. _filled];
    }

    public IReadOnlyList<bool> Given { get; }

    public bool IsComplete => _filled.All(filled => filled);

    public int NextCell => FindEasyCell(_filled);

    public bool IsFilled(int cell) => _filled[cell];

    /// <summary>The number that belongs in the cell, from 1 to 4.</summary>
    public int NumberAt(int cell) => _solution[cell] + 1;

    public void Fill(int cell) => _filled[cell] = true;

    private static int[] Solution()
    {
        var numbers = Enumerable.Range(0, Size).ToArray();
        var (rows, columns, symbols) = (Chance.Shuffled(numbers), Chance.Shuffled(numbers), Chance.Shuffled(numbers));
        return (from row in rows from column in columns select symbols[(row + column) % Size]).ToArray();
    }

    private bool CanBeSolved()
    {
        bool[] filled = [.. _filled];
        for (var cell = FindEasyCell(filled); cell >= 0; cell = FindEasyCell(filled)) filled[cell] = true;
        return filled.All(done => done);
    }

    private int FindEasyCell(bool[] filled) => Enumerable.Range(0, filled.Length)
        .FirstOrDefault(cell => !filled[cell] && SeenFrom(cell, filled) == Size - 1, -1);

    private int SeenFrom(int cell, bool[] filled) => Enumerable.Range(0, filled.Length)
        .Where(other => filled[other] && (other / Size == cell / Size || other % Size == cell % Size))
        .Select(other => _solution[other])
        .Distinct()
        .Count();
}
