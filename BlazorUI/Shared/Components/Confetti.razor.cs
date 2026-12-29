using BlazorUI.Shared.Models;

namespace BlazorUI.Shared.Components;

public partial class Confetti
{
    private static readonly string[] Colours = ["#ffd93b", "#ff7eb6", "#8a63f0", "#35c46a", "#2f98ea", "#ff8f3d"];

    private readonly string[] _pieces = Enumerable.Range(0, 36)
        .Select(i => $"left:{Chance.Between(0, 99)}%;background:{Colours[i % Colours.Length]};" +
                     $"animation-delay:{Chance.Between(0, 450)}ms;animation-duration:{Chance.Between(1100, 1900)}ms;" +
                     $"border-radius:{(i % 3 == 0 ? 50 : 15)}%")
        .ToArray();
}
