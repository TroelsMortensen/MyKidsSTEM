using BlazorUI.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>The picture of one game: the SVG named after that game's page.</summary>
public partial class GameIcon
{
    [Parameter, EditorRequired] public GameInfo Game { get; set; } = null!;
}
