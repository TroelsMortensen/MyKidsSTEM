using BlazorUI.Features.Logic.Maze.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.Maze;

/// <summary>Drag the mouse to the cheese. It cannot pass hedges, so there is no wrong move, only detours.</summary>
public partial class MazePage
{
    private const int CellSize = 20;
    private const int LiftsBeforeHint = 4;

    private static readonly (int Columns, int Rows)[] Sizes = [(5, 3), (6, 3), (7, 4), (8, 4), (9, 4)];

    private readonly List<MazeCell> _trail = [];
    private IReadOnlyList<MazeCell> _hint = [];
    private MazeMap _maze = new(4, 3);
    private DrawPoint _finger;
    private int _lifts;
    private int _play;

    protected override string GameId => "logic/maze";

    private MazeCell Mouse => _trail[^1];

    protected override void SetupRound()
    {
        _play++;
        _lifts = 0;
        _hint = [];
        _maze = new MazeMap(Sizes[Round].Columns, Sizes[Round].Rows);
        _trail.Clear();
        _trail.Add(new MazeCell(0, 0));
        Prompt = "Hjælp musen hen til osten! Træk den med fingeren.";
    }

    private static int Middle(int index) => index * CellSize + CellSize / 2;

    private static DrawPoint Centre(MazeCell cell) => new(Middle(cell.Column), Middle(cell.Row));

    private async Task MoveAsync(DrawEvent draw)
    {
        if (Locked) return;

        // Repeatedly letting go without arriving means the child is stuck: show the way from here.
        if (draw.Phase == DrawPhase.End && ++_lifts >= LiftsBeforeHint) _hint = _maze.PathToCheese(Mouse);

        var from = draw.Phase == DrawPhase.Start ? draw.Point : _finger;
        _finger = draw.Point;
        var before = Mouse;
        foreach (var point in from.StepsTo(draw.Point, CellSize / 4d))
        {
            var cell = new MazeCell((int)double.Floor(point.Y / CellSize), (int)double.Floor(point.X / CellSize));
            foreach (var step in _maze.StraightWay(Mouse, cell)) Step(step);
            if (Mouse == _maze.Cheese) break;
        }

        if (Mouse == _maze.Cheese)
            await CorrectAsync("Mums! Musen fandt osten!");
        else if (Mouse != before)
            await Audio.PlayAsync(Sound.Step);
    }

    private void Step(MazeCell cell)
    {
        // Going back over the trail rolls it up again.
        if (_trail.Count > 1 && _trail[^2] == cell) _trail.RemoveAt(_trail.Count - 1);
        else _trail.Add(cell);
    }
}
