using BlazorUI.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>A cauldron with room for many drops of paint, and the jars to pour from.</summary>
public partial class PaintBench
{
    /// <summary>What is in the cauldron, as paint codes; see <see cref="PaintMixer"/>.</summary>
    [Parameter, EditorRequired] public string Drops { get; set; } = "";

    [Parameter, EditorRequired] public int Room { get; set; }

    /// <summary>A mixture to give away on the jars, as a hint.</summary>
    [Parameter] public string Recipe { get; set; } = "";

    [Parameter] public string? Class { get; set; }
    [Parameter] public EventCallback<Paint> OnPour { get; set; }
    [Parameter] public EventCallback<int> OnRemove { get; set; }
    [Parameter] public EventCallback OnEmpty { get; set; }
}
