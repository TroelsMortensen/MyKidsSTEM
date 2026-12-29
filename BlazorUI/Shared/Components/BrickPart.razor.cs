using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>One tower with its numeral; the building one can be dropped on, and tapped to remove a brick.</summary>
public partial class BrickPart
{
    [Parameter] public int Value { get; set; }
    [Parameter] public string Colour { get; set; } = "";
    [Parameter] public int FadeTop { get; set; }
    [Parameter] public bool Building { get; set; }
    [Parameter] public int Outline { get; set; }
    [Parameter] public string? StateClass { get; set; }
    [Parameter] public EventCallback OnRemove { get; set; }
}
