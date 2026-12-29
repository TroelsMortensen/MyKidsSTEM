using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>A quantity shown as stacked building bricks.</summary>
public partial class BrickTower
{
    [Parameter] public int Count { get; set; }
    [Parameter] public string Colour { get; set; } = "#ff5d5d";

    /// <summary>Greys out this many bricks from the top, to show them being taken away.</summary>
    [Parameter] public int FadeTop { get; set; }
}
