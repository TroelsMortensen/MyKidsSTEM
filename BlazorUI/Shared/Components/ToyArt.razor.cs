using BlazorUI.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>Draws a <see cref="Models.Toy"/>, or the sign for a <see cref="ToyRule"/>.</summary>
public partial class ToyArt
{
    [Parameter] public Toy? Toy { get; set; }
    [Parameter] public ToyRule? Rule { get; set; }

    private static string Outline(string shape) => shape switch
    {
        "circle" => "M8 50a42 42 0 1 0 84 0a42 42 0 1 0 -84 0Z",
        "square" => "M12 12H88V88H12Z",
        _ => "M50 8L94 88H6Z"
    };
}
