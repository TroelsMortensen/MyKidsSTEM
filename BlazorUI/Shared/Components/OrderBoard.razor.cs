using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>Drag scrambled pieces onto slots in the right order. Give it a <c>@key</c> per round.</summary>
public partial class OrderBoard
{
    private bool[] _placed = [];
    private int[] _tray = [];

    [Inject] private AudioService Audio { get; set; } = null!;

    /// <summary>Distinct items in the correct order. The first one is placed as a starting point.</summary>
    [Parameter, EditorRequired] public IReadOnlyList<string> Items { get; set; } = [];

    [Parameter, EditorRequired] public Func<string, string> Speak { get; set; } = null!;
    [Parameter] public bool Hint { get; set; }
    [Parameter] public string? WobbleKey { get; set; }
    [Parameter] public EventCallback<string> OnWrong { get; set; }
    [Parameter] public EventCallback OnComplete { get; set; }

    private int NextSlot => Array.IndexOf(_placed, false);

    protected override void OnInitialized()
    {
        _placed = new bool[Items.Count];
        _placed[0] = true;
        _tray = Chance.Scrambled(Enumerable.Range(1, Items.Count - 1).ToArray());
    }

    private async Task PlaceAsync(DropResult drop)
    {
        var item = int.Parse(drop.Item);
        var slot = int.Parse(drop.Target);
        if (_placed[slot] || _placed[item]) return;

        if (item != slot)
        {
            await OnWrong.InvokeAsync(drop.Target);
            return;
        }

        _placed[slot] = true;
        await Audio.PlayAsync(Sound.Drop);
        if (_placed.All(placed => placed))
            await OnComplete.InvokeAsync();
        else
            _ = Audio.SpeakAsync(Speak(Items[slot]));
    }
}
