using BlazorUI.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

public partial class StickerBadge
{
    [Parameter, EditorRequired] public GameInfo Game { get; set; } = null!;
    /// <summary>0 shows a question mark. 1 to 5 are bronze, silver, gold, glitter and shimmer.</summary>
    [Parameter] public int Level { get; set; }
    [Parameter] public bool Large { get; set; }
}
