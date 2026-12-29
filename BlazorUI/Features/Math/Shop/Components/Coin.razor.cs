using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Math.Shop.Components;

/// <summary>A silver coin that grows with its value, like the Danish 1, 2 and 5 kroner.</summary>
public partial class Coin
{
    [Parameter, EditorRequired] public int Value { get; set; }
    [Parameter] public bool Small { get; set; }
}
