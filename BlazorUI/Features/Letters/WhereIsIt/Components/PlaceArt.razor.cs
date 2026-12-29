using BlazorUI.Features.Letters.WhereIsIt.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Letters.WhereIsIt.Components;

/// <summary>The mouse at one spot. The page sets --picture, the side of the square.</summary>
public partial class PlaceArt
{
    [Parameter, EditorRequired] public Spot Spot { get; set; } = null!;
}
