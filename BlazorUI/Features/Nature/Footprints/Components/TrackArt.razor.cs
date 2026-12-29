using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Nature.Footprints.Components;

/// <summary>A trail in the snow, from left to right.</summary>
public partial class TrackArt
{
    private const int Steps = 5;
    private const string Ink = "#6f8fb3";

    /// <summary>paw, bird, web, hoof, foot, snake or car.</summary>
    [Parameter, EditorRequired] public string Kind { get; set; } = "";
}
