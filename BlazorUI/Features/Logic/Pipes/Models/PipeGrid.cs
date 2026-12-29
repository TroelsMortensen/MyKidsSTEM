using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.Pipes.Models;

/// <summary>Sides count clockwise: 0 up, 1 right, 2 down, 3 left.</summary>
public sealed class Pipe(bool bend)
{
    public bool Bend { get; } = bend;

    /// <summary>Quarter turns clockwise. Only ever grows, so that the picture always turns the same way.</summary>
    public int Turns { get; set; }

    /// <summary>Unturned, a straight pipe runs left to right, and a bend joins up and right.</summary>
    public bool Opens(int side) => Bend
        ? side == Turns % 4 || side == (Turns + 1) % 4
        : side % 2 == (Turns + 1) % 2;
}

/// <summary>Water comes in from the left and must leave on the right. There is always a way through.</summary>
public sealed class PipeGrid
{
    private static readonly (int Row, int Column)[] Steps = [(-1, 0), (0, 1), (1, 0), (0, -1)];

    private readonly Pipe?[,] _pipes;
    private readonly List<(int Row, int Column, int In, int Out)> _route = [];

    /// <param name="spares">Fill the unused places with pipes that lead nowhere.</param>
    public PipeGrid(int rows, int columns, bool spares)
    {
        (Rows, Columns) = (rows, columns);
        do LayRoute();
        while (_route.Count < columns + 2);

        _pipes = new Pipe?[rows, columns];
        foreach (var (row, column, side, exit) in _route)
            _pipes[row, column] = new Pipe(side % 2 != exit % 2);
        if (spares)
            for (var row = 0; row < rows; row++)
                for (var column = 0; column < columns; column++)
                    _pipes[row, column] ??= new Pipe(Chance.Between(0, 1) == 0);

        do
            foreach (var pipe in _pipes)
                if (pipe is not null) pipe.Turns = Chance.Between(0, 3);
        while (_route.Count(IsRight) > _route.Count / 2);
    }

    public int Rows { get; }
    public int Columns { get; }
    public int StartRow => _route[0].Row;
    public int EndRow => _route[^1].Row;

    public Pipe? this[int row, int column] => _pipes[row, column];

    /// <summary>The first pipe on the way that points wrong, or null.</summary>
    public (int Row, int Column)? NextWrong
    {
        get
        {
            var index = _route.FindIndex(step => !IsRight(step));
            return index < 0 ? null : (_route[index].Row, _route[index].Column);
        }
    }

    /// <summary>Every pipe the water reaches, and whether it gets out on the right.</summary>
    public (HashSet<(int Row, int Column)> Wet, bool Arrives) Flow()
    {
        var wet = new HashSet<(int Row, int Column)>();
        var queue = new Queue<(int Row, int Column)>();
        if (_pipes[StartRow, 0]!.Opens(3))
        {
            wet.Add((StartRow, 0));
            queue.Enqueue((StartRow, 0));
        }

        while (queue.TryDequeue(out var at))
            for (var side = 0; side < 4; side++)
            {
                if (!_pipes[at.Row, at.Column]!.Opens(side)) continue;
                (int Row, int Column) next = (at.Row + Steps[side].Row, at.Column + Steps[side].Column);
                if (next.Row < 0 || next.Row >= Rows || next.Column < 0 || next.Column >= Columns) continue;
                if (_pipes[next.Row, next.Column]?.Opens((side + 2) % 4) == true && wet.Add(next)) queue.Enqueue(next);
            }

        return (wet, wet.Contains((EndRow, Columns - 1)) && _pipes[EndRow, Columns - 1]!.Opens(1));
    }

    private bool IsRight((int Row, int Column, int In, int Out) step) =>
        _pipes[step.Row, step.Column]!.Opens(step.In) && _pipes[step.Row, step.Column]!.Opens(step.Out);

    /// <summary>From left to right, going up or down a random way in each column.</summary>
    private void LayRoute()
    {
        _route.Clear();
        var row = Chance.Between(0, Rows - 1);
        for (var column = 0; column < Columns; column++)
        {
            var target = Chance.Between(0, Rows - 1);
            var side = 3;
            while (row != target)
            {
                var down = target > row;
                _route.Add((row, column, side, down ? 2 : 0));
                row += down ? 1 : -1;
                side = down ? 0 : 2;
            }

            _route.Add((row, column, side, 1));
        }
    }
}
