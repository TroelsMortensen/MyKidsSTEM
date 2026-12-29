namespace BlazorUI.Features.Logic.TrafficJam.Models;

public sealed class Car(char id, int row, int column, int length, bool horizontal)
{
    public char Id { get; } = id;
    public int Length { get; } = length;
    public bool Horizontal { get; } = horizontal;

    /// <summary>The row of a car that drives sideways, the column of one that drives up and down.</summary>
    public int Lane { get; } = horizontal ? row : column;

    /// <summary>First square along the lane. The only thing about a car that changes.</summary>
    public int At { get; set; } = horizontal ? column : row;

    public int Row => Horizontal ? Lane : At;
    public int Column => Horizontal ? At : Lane;
}

/// <summary>A square drawn as text: R is the fire engine, other letters are cars, and . is free. The way out is on the right.</summary>
public sealed class CarPark
{
    private const char FireEngine = 'R';

    private static readonly string[][] Levels =
    [
        ["..A.",
         "RRA.",
         "....",
         "...."],
        ["....",
         "RRA.",
         "..A.",
         "..BB"],
        ["..A.",
         "RRAB",
         "...B",
         ".CC."],
        ["..AA.",
         "..B..",
         "RRB.C",
         "....C",
         "..DD."],
        ["A.BB.",
         "A.C.D",
         "RRC.D",
         "..EE.",
         "....."]
    ];

    public CarPark(int level)
    {
        var map = Levels[level];
        Size = map.Length;
        Cars = map.SelectMany(line => line).Where(id => id != '.').Distinct().Order().Select(id =>
        {
            var row = Array.FindIndex(map, line => line.Contains(id));
            var column = map[row].IndexOf(id);
            return new Car(id, row, column, map.Sum(line => line.Count(square => square == id)),
                column + 1 < Size && map[row][column + 1] == id);
        }).ToArray();
        Engine = Cars.First(car => car.Id == FireEngine);
    }

    public static int Count => Levels.Length;

    public int Size { get; }
    public IReadOnlyList<Car> Cars { get; }
    public Car Engine { get; }

    public bool IsOut => Engine.At + Engine.Length == Size;

    public Car? CarAt(int row, int column) => Cars.FirstOrDefault(car => Covers(car, car.At, row, column));

    /// <summary>How many squares the car can drive back and forward.</summary>
    public (int Back, int Forward) Room(Car car) => Room(Cars.IndexOf(car), Cars.Select(other => other.At).ToArray());

    /// <summary>The car to move first on the shortest way out. Breadth-first search over where the cars are.</summary>
    public Car? NextCar()
    {
        var start = Cars.Select(car => car.At).ToArray();
        var engine = Cars.IndexOf(Engine);
        var seen = new HashSet<string> { string.Join(',', start) };
        var queue = new Queue<(int[] At, int First)>([(start, -1)]);
        while (queue.TryDequeue(out var state))
        {
            if (state.At[engine] + Engine.Length == Size) return state.First < 0 ? null : Cars[state.First];
            for (var car = 0; car < Cars.Count; car++)
            {
                var (back, forward) = Room(car, state.At);
                for (var step = -back; step <= forward; step++)
                {
                    var next = state.At.ToArray();
                    next[car] += step;
                    if (seen.Add(string.Join(',', next))) queue.Enqueue((next, state.First < 0 ? car : state.First));
                }
            }
        }

        return null;
    }

    private (int Back, int Forward) Room(int index, int[] at)
    {
        var car = Cars[index];
        bool IsFree(int square) => square >= 0 && square < Size && !Cars.Where((other, i) =>
            i != index && Covers(other, at[i], car.Horizontal ? car.Lane : square, car.Horizontal ? square : car.Lane)).Any();

        var (back, forward) = (0, 0);
        while (IsFree(at[index] - back - 1)) back++;
        while (IsFree(at[index] + car.Length + forward)) forward++;
        return (back, forward);
    }

    private static bool Covers(Car car, int at, int row, int column)
    {
        var (lane, square) = car.Horizontal ? (row, column) : (column, row);
        return lane == car.Lane && square >= at && square < at + car.Length;
    }
}

internal static class ListExtensions
{
    public static int IndexOf<T>(this IReadOnlyList<T> items, T item) where T : class
    {
        for (var i = 0; i < items.Count; i++)
            if (ReferenceEquals(items[i], item)) return i;
        return -1;
    }
}
