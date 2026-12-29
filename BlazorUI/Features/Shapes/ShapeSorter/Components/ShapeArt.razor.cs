using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Shapes.ShapeSorter.Components;

public partial class ShapeArt
{
    [Parameter, EditorRequired] public string Path { get; set; } = "";
    [Parameter, EditorRequired] public string Colour { get; set; } = "";
    [Parameter] public bool Face { get; set; }
}
