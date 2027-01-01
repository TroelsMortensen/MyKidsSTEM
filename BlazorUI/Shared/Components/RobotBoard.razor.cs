using BlazorUI.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>The room of a <see cref="RobotWorld"/>, seen from above, with the robot in it.</summary>
public partial class RobotBoard
{
    [Parameter, EditorRequired] public RobotWorld World { get; set; } = null!;
    [Parameter, EditorRequired] public RobotState Robot { get; set; }
    [Parameter] public bool Crashed { get; set; }
    [Parameter] public string? Class { get; set; }

    /// <summary>Cells to mark with a dot, as a hint.</summary>
    [Parameter] public IReadOnlyCollection<(int Row, int Column)> Trail { get; set; } = [];

    /// <summary>Set to make the cells tappable.</summary>
    [Parameter] public EventCallback<(int Row, int Column)> OnCell { get; set; }

    [Parameter] public Func<(int Row, int Column), string>? CellClass { get; set; }

    /// <summary>The cells a plan passes, for <see cref="Trail"/>.</summary>
    public static HashSet<(int Row, int Column)> CellsOn(RobotWorld world, RobotState from, IEnumerable<CodeCard> plan) =>
        [.. (world.Walk(from, plan.SelectMany(card => card.Steps)) ?? []).Select(robot => (robot.Row, robot.Column))];
}
