using BlazorUI.Features.Letters.WhichMonster.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Letters.WhichMonster.Components;

public partial class MonsterArt
{
    [Parameter, EditorRequired] public Monster Monster { get; set; }
    [Parameter] public string Colour { get; set; } = "#7ddb6f";

    /// <summary>Horns, feet and pattern.</summary>
    [Parameter] public string Dark { get; set; } = "#2f8f3c";
}
