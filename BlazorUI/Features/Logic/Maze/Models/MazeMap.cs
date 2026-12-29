using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.Maze.Models;

public readonly record struct MazeCell(int Row, int Column);

/// <summary>A wall between two grid corners.</summary>
public readonly record struct Wall(int FromRow, int FromColumn, int ToRow, int ToColumn);

/// <summary>A random maze with exactly one way between any two cells.</summary>
public sealed class MazeMap
{
    private static readonly (int Row, int Column)[] Directions = [(0, 1), (1, 0), (0, -1), (-1, 0)];

    private readonly HashSet<(MazeCell, MazeCell)> _openings = [];

    public MazeMap(int columns, int rows)
    {
        Columns = columns;
        Rows = rows;
        Carve();
        Walls = FindWalls().ToArray();
    }

    public int Columns { get; }
    public int Rows { get; }
    public MazeCell Cheese => new(Rows - 1, Columns - 1);
    public IReadOnlyList<Wall> Walls { get; }

    /// <summary>The cells walked through to reach the target in a straight line; empty when a wall or a corner is in the way.</summary>
    public IReadOnlyList<MazeCell> StraightWay(MazeCell from, MazeCell to)
    {
        if (from == to || !Contains(to) || (from.Row != to.Row && from.Column != to.Column)) return [];
        var (rowStep, columnStep) = (int.Sign(to.Row - from.Row), int.Sign(to.Column - from.Column));
        var way = new List<MazeCell>();
        for (var cell = from; cell != to;)
        {
            var next = new MazeCell(cell.Row + rowStep, cell.Column + columnStep);
            if (!IsOpen(cell, next)) return [];
            way.Add(next);
            cell = next;
        }

        return way;
    }

    /// <summary>The cells after <paramref name="start"/> on the way to the cheese.</summary>
    public IReadOnlyList<MazeCell> PathToCheese(MazeCell start)
    {
        var cameFrom = new Dictionary<MazeCell, MazeCell> { [Cheese] = Cheese };
        var queue = new Queue<MazeCell>([Cheese]);
        while (queue.TryDequeue(out var cell) && cell != start)
            foreach (var next in Neighbours(cell).Where(next => IsOpen(cell, next)))
                if (cameFrom.TryAdd(next, cell))
                    queue.Enqueue(next);

        var path = new List<MazeCell>();
        for (var cell = start; cell != Cheese; path.Add(cell)) cell = cameFrom[cell];
        return path;
    }

    private bool Contains(MazeCell cell) => cell.Row >= 0 && cell.Row < Rows && cell.Column >= 0 && cell.Column < Columns;

    private bool IsOpen(MazeCell a, MazeCell b) => _openings.Contains((a, b));

    private IEnumerable<MazeCell> Neighbours(MazeCell cell) =>
        Directions.Select(step => new MazeCell(cell.Row + step.Row, cell.Column + step.Column)).Where(Contains);

    /// <summary>Depth-first: walk to unvisited neighbours at random, backing up at dead ends.</summary>
    private void Carve()
    {
        var start = new MazeCell(0, 0);
        var visited = new HashSet<MazeCell> { start };
        var stack = new Stack<MazeCell>([start]);
        while (stack.TryPeek(out var cell))
        {
            var open = Neighbours(cell).Where(next => !visited.Contains(next)).ToArray();
            if (open.Length == 0)
            {
                stack.Pop();
                continue;
            }

            var chosen = open[Chance.Between(0, open.Length - 1)];
            _openings.Add((cell, chosen));
            _openings.Add((chosen, cell));
            visited.Add(chosen);
            stack.Push(chosen);
        }
    }

    private IEnumerable<Wall> FindWalls()
    {
        yield return new Wall(0, 0, 0, Columns);
        yield return new Wall(0, 0, Rows, 0);
        for (var row = 0; row < Rows; row++)
        for (var column = 0; column < Columns; column++)
        {
            var cell = new MazeCell(row, column);
            if (!IsOpen(cell, new MazeCell(row, column + 1))) yield return new Wall(row, column + 1, row + 1, column + 1);
            if (!IsOpen(cell, new MazeCell(row + 1, column))) yield return new Wall(row + 1, column, row + 1, column + 1);
        }
    }
}
