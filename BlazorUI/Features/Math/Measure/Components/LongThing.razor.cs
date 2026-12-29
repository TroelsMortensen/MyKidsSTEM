using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Math.Measure.Components;

/// <summary>A worm, a pencil or a toothbrush, drawn exactly as many blocks long as asked.</summary>
public partial class LongThing
{
    [Parameter, EditorRequired] public string Kind { get; set; } = "";

    /// <summary>In blocks.</summary>
    [Parameter, EditorRequired] public int Length { get; set; }

    private int Width => Length * 100;
}
