using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>
/// Drag one card onto another to swap them until the row is in order. There is no wrong swap;
/// after a few tries the cards that already sit right turn green. Give it a <c>@key</c> per round.
/// </summary>
public partial class SwapBoard
{
    private int[] _order = [];
    private int _swaps;

    [Inject] private AudioService Audio { get; set; } = null!;

    /// <summary>Distinct items in the correct order.</summary>
    [Parameter, EditorRequired] public IReadOnlyList<string> Items { get; set; } = [];

    [Parameter] public bool Solved { get; set; }
    [Parameter] public EventCallback OnComplete { get; set; }

    private bool ShowPlaced => Solved || _swaps >= Items.Count - 1;

    protected override void OnInitialized() =>
        _order = Chance.Scrambled(Enumerable.Range(0, Items.Count).ToArray());

    private async Task SwapAsync(DropResult drop)
    {
        if (Solved) return;
        var from = int.Parse(drop.Item);
        var to = int.Parse(drop.Target);
        (_order[from], _order[to]) = (_order[to], _order[from]);
        _swaps++;
        await Audio.PlayAsync(Sound.Drop);

        if (_order.Select((item, position) => item == position).All(right => right))
            await OnComplete.InvokeAsync();
    }
}
