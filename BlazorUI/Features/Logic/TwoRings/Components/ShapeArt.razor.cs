using BlazorUI.Features.Logic.TwoRings.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Logic.TwoRings.Components;

public partial class ShapeArt
{
    [Parameter, EditorRequired] public Form Form { get; set; } = null!;

    /// <summary>None when only the shape matters; it is then drawn as an outline.</summary>
    [Parameter] public Hue? Hue { get; set; }
}
