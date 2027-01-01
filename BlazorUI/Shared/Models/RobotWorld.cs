namespace BlazorUI.Shared.Models;

public enum RobotCommand { Forward, Back, Left, Right, Around }

/// <summary>A card in a program: one robot step, several steps under one name, or only a picture (a dance move).</summary>
/// <param name="Name">Danish, spoken when the card is chosen.</param>
/// <param name="Glyph">Shown instead of the arrow.</param>
public sealed record CodeCard(string Id, string Name, string? Glyph, params RobotCommand[] Steps)
{
    public static CodeCard Forward { get; } = new("forward", "Frem", null, RobotCommand.Forward);
    public static CodeCard Back { get; } = new("back", "Tilbage", null, RobotCommand.Back);
    public static CodeCard Left { get; } = new("left", "Drej til venstre", null, RobotCommand.Left);
    public static CodeCard Right { get; } = new("right", "Drej til højre", null, RobotCommand.Right);
    public static CodeCard Around { get; } = new("around", "Vend om", null, RobotCommand.Around);
}

/// <param name="Turns">Quarter turns clockwise from facing up. Not limited to 0–3, so the picture always turns the short way.</param>
public readonly record struct RobotState(int Row, int Column, int Turns, bool HasKey)
{
    /// <summary>0 up, 1 right, 2 down, 3 left.</summary>
    public int Facing => Turns & 3;

    public RobotState Normalised => this with { Turns = Facing };
}

/// <summary>
/// A room for a robot that moves forward and turns. Drawn as text: ^ &gt; v &lt; the robot and the way it faces,
/// G goal, # wall, K key, D door, . floor.
/// </summary>
public sealed class RobotWorld
{
    private const string Facings = "^>v<";

    private static readonly (int Row, int Column)[] Ahead = [(-1, 0), (0, 1), (1, 0), (0, -1)];

    private readonly string[] _map;

    public RobotWorld(params string[] map)
    {
        _map = map;
        var row = Array.FindIndex(map, line => line.Any(Facings.Contains));
        var column = map[row].IndexOfAny(Facings.ToCharArray());
        Start = new RobotState(row, column, Facings.IndexOf(map[row][column]), false);
    }

    public RobotState Start { get; }
    public int Rows => _map.Length;
    public int Columns => _map[0].Length;

    public bool IsWall(int row, int column) => At(row, column) == '#';
    public bool IsKey(int row, int column) => At(row, column) == 'K';
    public bool IsDoor(int row, int column) => At(row, column) == 'D';
    public bool IsGoal(int row, int column) => At(row, column) == 'G';
    public bool IsGoal(RobotState robot) => IsGoal(robot.Row, robot.Column);

    /// <summary>The robot after one step, or null when it bumps into a wall, the edge or a locked door.</summary>
    public RobotState? After(RobotState robot, RobotCommand command)
    {
        switch (command)
        {
            case RobotCommand.Left: return robot with { Turns = robot.Turns - 1 };
            case RobotCommand.Right: return robot with { Turns = robot.Turns + 1 };
            case RobotCommand.Around: return robot with { Turns = robot.Turns + 2 };
        }

        var (rowStep, columnStep) = Ahead[robot.Facing];
        var direction = command == RobotCommand.Back ? -1 : 1;
        var (row, column) = (robot.Row + direction * rowStep, robot.Column + direction * columnStep);
        if (At(row, column) == '#' || (IsDoor(row, column) && !robot.HasKey)) return null;
        return robot with { Row = row, Column = column, HasKey = robot.HasKey || IsKey(row, column) };
    }

    /// <summary>Every position along the way, or null when the robot bumps. Stops at the goal.</summary>
    public IReadOnlyList<RobotState>? Walk(RobotState from, IEnumerable<RobotCommand> steps)
    {
        var way = new List<RobotState> { from };
        foreach (var step in steps)
        {
            if (After(way[^1], step) is not { } next) return null;
            way.Add(next);
            if (IsGoal(next)) break;
        }

        return way;
    }

    /// <summary>The fewest cards that lead to the goal; empty when there is no way.</summary>
    public IReadOnlyList<CodeCard> Solve(RobotState from, IReadOnlyList<CodeCard> cards)
    {
        var start = from.Normalised;
        var cameFrom = new Dictionary<RobotState, (RobotState Before, CodeCard Card)?> { [start] = null };
        var queue = new Queue<RobotState>([start]);
        while (queue.TryDequeue(out var state))
        {
            foreach (var card in cards)
            {
                if (Walk(state, card.Steps) is not { } way) continue;
                var next = way[^1].Normalised;
                if (!cameFrom.TryAdd(next, (state, card))) continue;
                if (IsGoal(next)) return Trace(next, cameFrom);
                queue.Enqueue(next);
            }
        }

        return [];
    }

    private static CodeCard[] Trace(RobotState end, Dictionary<RobotState, (RobotState Before, CodeCard Card)?> cameFrom)
    {
        var plan = new List<CodeCard>();
        for (var state = end; cameFrom[state] is { } step; state = step.Before) plan.Add(step.Card);
        plan.Reverse();
        return [.. plan];
    }

    /// <summary>Everything outside the map is wall.</summary>
    private char At(int row, int column) =>
        row >= 0 && row < Rows && column >= 0 && column < Columns ? _map[row][column] : '#';
}
