using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.BigMaze;

/// <summary>
/// A larger maze than <c>Labyrint</c>. Dragging from a cell already on the trail
/// cuts the trail back to that cell, so a wrong turn can be taken back.
/// </summary>
public partial class BigMazePage
{
    private const int CellSize = 16;
    private const int LiftsBeforeHint = 4;

    private static readonly (int Columns, int Rows)[] Sizes = [(8, 5), (9, 5), (10, 6), (11, 6), (12, 6)];

    private readonly List<MazeCell> _trail = [];
    private IReadOnlyList<MazeCell> _hint = [];
    private MazeMap _maze = new(8, 5);
    private DrawPoint _finger;
    private string _walls = "";
    private int _lifts;
    private int _play;

    protected override string GameId => "logic/big-maze";

    public override int TotalRounds => Sizes.Length;

    private MazeCell Rabbit => _trail[^1];

    protected override void SetupRound()
    {
        _play++;
        _lifts = 0;
        _hint = [];
        _maze = new MazeMap(Sizes[Round].Columns, Sizes[Round].Rows);
        _trail.Clear();
        _trail.Add(new MazeCell(0, 0));
        _walls = string.Join(" ", _maze.Walls.Select(wall =>
            $"M{wall.FromColumn * CellSize} {wall.FromRow * CellSize}L{wall.ToColumn * CellSize} {wall.ToRow * CellSize}"));
        Prompt = "Hjælp kaninen hen til guleroden! Træk den med fingeren. Træk fra midten af stien for at gå tilbage.";
    }

    private static int Middle(int index) => index * CellSize + CellSize / 2;

    private static DrawPoint Centre(MazeCell cell) => new(Middle(cell.Column), Middle(cell.Row));

    private MazeCell CellAt(DrawPoint point) =>
        new(int.Clamp((int)double.Floor(point.Y / CellSize), 0, _maze.Rows - 1),
            int.Clamp((int)double.Floor(point.X / CellSize), 0, _maze.Columns - 1));

    private async Task MoveAsync(DrawEvent draw)
    {
        if (Locked) return;

        // Starting on a cell the trail has already visited cuts the trail back to that cell.
        if (draw.Phase == DrawPhase.Start)
        {
            var start = CellAt(draw.Point);
            var at = _trail.LastIndexOf(start);
            if (at >= 0 && at < _trail.Count - 1)
                _trail.RemoveRange(at + 1, _trail.Count - at - 1);
        }

        if (draw.Phase == DrawPhase.End && ++_lifts >= LiftsBeforeHint) _hint = _maze.PathToCheese(Rabbit);

        var from = draw.Phase == DrawPhase.Start ? draw.Point : _finger;
        _finger = draw.Point;
        var before = Rabbit;
        foreach (var point in from.StepsTo(draw.Point, CellSize / 4d))
        {
            var cell = CellAt(point);
            foreach (var step in _maze.StraightWay(Rabbit, cell)) Step(step);
            if (Rabbit == _maze.Cheese) break;
        }

        if (Rabbit == _maze.Cheese)
            await CorrectAsync("Mums! Kaninen fandt guleroden!");
        else if (Rabbit != before)
            await Audio.PlayAsync(Sound.Step);
    }

    private void Step(MazeCell cell)
    {
        if (_trail.Count > 1 && _trail[^2] == cell) _trail.RemoveAt(_trail.Count - 1);
        else _trail.Add(cell);
    }
}
