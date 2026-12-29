using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Math.FeedTheMonster.Components;

public partial class Monster
{
    [Parameter] public bool Happy { get; set; }

    /// <summary>Each change makes the monster take a bite.</summary>
    [Parameter] public int Bites { get; set; }
}
