using BlazorUI.Features.Shapes.Jigsaw.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Shapes.Jigsaw.Components;

/// <summary>One square cut out of a scene: the whole scene, moved behind a window. The parent sets <c>--tile</c>, the side of a piece.</summary>
public partial class PieceArt
{
    [Parameter, EditorRequired] public Scene Scene { get; set; } = null!;
    [Parameter, EditorRequired] public int Columns { get; set; }
    [Parameter, EditorRequired] public int Rows { get; set; }

    /// <summary>Counted along the rows, from the top left.</summary>
    [Parameter, EditorRequired] public int Index { get; set; }

    private string SceneStyle =>
        $"--rows:{Rows};--columns:{Columns};--row:{Index / Columns};--column:{Index % Columns};background:{Scene.Background}";
}
