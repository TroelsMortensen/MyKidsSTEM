using BlazorUI.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>The picture on a program card: an arrow for a robot step, or the card's own emoji.</summary>
public partial class CardArt
{
    [Parameter, EditorRequired] public CodeCard Card { get; set; } = null!;
}
