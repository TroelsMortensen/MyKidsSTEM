using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Math.DiceMatch.Components;

public partial class Die
{
    private static readonly (int X, int Y)[][] Faces =
    [
        [(50, 50)],
        [(26, 26), (74, 74)],
        [(26, 26), (50, 50), (74, 74)],
        [(26, 26), (74, 26), (26, 74), (74, 74)],
        [(26, 26), (74, 26), (50, 50), (26, 74), (74, 74)],
        [(26, 24), (74, 24), (26, 50), (74, 50), (26, 76), (74, 76)]
    ];

    /// <summary>1 to 6.</summary>
    [Parameter, EditorRequired] public int Dots { get; set; } = 1;
}
