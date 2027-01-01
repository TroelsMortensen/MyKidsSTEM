using BlazorUI.Features.Shapes.MagicBoard.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Shapes.MagicBoard.Components;

public partial class MarkArt
{
    private static readonly string[] Once = ["translate(0 0)"];
    private static readonly string[] Both = ["translate(0 0)", "translate(160 0) scale(-1 1)"];

    private int _drawn = -1;

    [Parameter, EditorRequired] public Mark Mark { get; set; } = null!;

    /// <summary>A full board has thousands of points; only the stroke being drawn is rendered again.</summary>
    protected override bool ShouldRender()
    {
        if (_drawn == Mark.Version) return false;
        _drawn = Mark.Version;
        return true;
    }
}
