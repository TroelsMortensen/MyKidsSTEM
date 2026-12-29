namespace BlazorUI.Features.Logic.RobotPath.Models;

public readonly record struct Cell(int Row, int Column);

public sealed record Move(string Id, string Name, int Degrees, int RowStep, int ColumnStep)
{
    public static IReadOnlyList<Move> All { get; } =
    [
        new("up", "Op", 0, -1, 0),
        new("right", "Højre", 90, 0, 1),
        new("down", "Ned", 180, 1, 0),
        new("left", "Venstre", 270, 0, -1)
    ];

    public Cell From(Cell cell) => new(cell.Row + RowStep, cell.Column + ColumnStep);
}

/// <summary>A board drawn as text: R robot, G goal, # obstacle, . free.</summary>
public sealed class Level
{
    private readonly string[] _map;

    private Level(params string[] map)
    {
        _map = map;
        Start = Find('R');
        Goal = Find('G');
    }

    public static IReadOnlyList<Level> All { get; } =
    [
        new("....",
            "R.G.",
            "...."),
        new("R...",
            "....",
            "..G."),
        new("R#..",
            "....",
            "..#G"),
        new("R.#.",
            "..#G",
            "...."),
        new("R#..G",
            "..#..",
            "#....")
    ];

    public Cell Start { get; }
    public Cell Goal { get; }
    public int Rows => _map.Length;
    public int Columns => _map[0].Length;

    public bool IsRock(Cell cell) => _map[cell.Row][cell.Column] == '#';

    public bool CanEnter(Cell cell) =>
        cell.Row >= 0 && cell.Row < Rows && cell.Column >= 0 && cell.Column < Columns && !IsRock(cell);

    /// <summary>Breadth-first search; the cells from start to goal.</summary>
    public IReadOnlyList<Cell> ShortestPath()
    {
        var cameFrom = new Dictionary<Cell, Cell> { [Start] = Start };
        var queue = new Queue<Cell>([Start]);
        while (queue.TryDequeue(out var cell) && cell != Goal)
        {
            foreach (var next in Move.All.Select(move => move.From(cell)))
                if (CanEnter(next) && cameFrom.TryAdd(next, cell))
                    queue.Enqueue(next);
        }

        var path = new List<Cell> { Goal };
        while (path[^1] != Start) path.Add(cameFrom[path[^1]]);
        path.Reverse();
        return path;
    }

    private Cell Find(char symbol)
    {
        var row = Array.FindIndex(_map, line => line.Contains(symbol));
        return new Cell(row, _map[row].IndexOf(symbol));
    }
}
