using BlazorUI.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

public partial class GameTile
{
    [Parameter, EditorRequired] public GameInfo Game { get; set; } = null!;
    [Parameter] public int Stars { get; set; }
}
