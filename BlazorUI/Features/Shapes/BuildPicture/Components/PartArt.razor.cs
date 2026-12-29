using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Shapes.BuildPicture.Components;

public partial class PartArt
{
    /// <summary>SVG path in a 100 × 100 box, stretched to the size of the part.</summary>
    [Parameter, EditorRequired] public string Path { get; set; } = "";

    /// <summary>Null draws a dashed outline.</summary>
    [Parameter] public string? Colour { get; set; }
}
