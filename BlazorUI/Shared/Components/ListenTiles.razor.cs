using BlazorUI.Shared.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>Hear a symbol and tap the matching tile. Give it a <c>@key</c> per round.</summary>
public partial class ListenTiles
{
    private Dictionary<string, int> _fonts = [];

    [Parameter, EditorRequired] public GamePageBase Game { get; set; } = null!;
    [Parameter, EditorRequired] public IReadOnlyList<string> Options { get; set; } = [];
    [Parameter, EditorRequired] public string Answer { get; set; } = "";

    protected override void OnInitialized() => _fonts = Options.ToDictionary(option => option, _ => Chance.NextFont());

    private Task PickAsync(string option) => option == Answer ? Game.CorrectAsync() : Game.WrongAsync(option);
}
