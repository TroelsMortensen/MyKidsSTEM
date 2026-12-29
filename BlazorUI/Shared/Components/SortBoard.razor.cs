using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>Drag every item to the bin it belongs in. Give it a <c>@key</c> per round.</summary>
public partial class SortBoard
{
    private readonly List<SortItem> _sorted = [];

    [Inject] private AudioService Audio { get; set; } = null!;

    [Parameter, EditorRequired] public GamePageBase Game { get; set; } = null!;
    [Parameter, EditorRequired] public IReadOnlyList<SortBin> Bins { get; set; } = [];
    [Parameter, EditorRequired] public IReadOnlyList<SortItem> Items { get; set; } = [];

    private SortItem? Waiting => Items.FirstOrDefault(item => !_sorted.Contains(item));

    private async Task SortAsync(DropResult drop)
    {
        var item = Items.First(i => i.Glyph == drop.Item);
        if (Game.Locked || _sorted.Contains(item)) return;

        if (item.BinId != drop.Target)
        {
            await Game.WrongAsync(drop.Target);
            return;
        }

        _sorted.Add(item);
        await Audio.PlayAsync(Sound.Drop);
        if (_sorted.Count == Items.Count)
            await Game.CorrectAsync($"{item.Line} {Danish.Praise()}");
        else
            _ = Audio.SpeakAsync(item.Line);
    }
}
