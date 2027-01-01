using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <param name="Pair">Two cards with the same value belong together.</param>
/// <param name="Say">Spoken when the card is turned. Shown as text when the child cannot hear it.</param>
/// <param name="Class"><c>many</c> for a face with several small things.</param>
public sealed record PairCard(string Pair, string Face, string? Say = null, string? Class = null);

/// <summary>
/// Turn over two cards at a time and find the pairs. Two different cards are part of the game, never a mistake.
/// Give it a <c>@key</c> per round.
/// </summary>
public partial class PairBoard
{
    private readonly List<int> _open = [];
    private readonly HashSet<int> _matched = [];
    private bool _comparing;

    [Inject] private AudioService Audio { get; set; } = null!;

    [Parameter, EditorRequired] public GamePageBase Game { get; set; } = null!;
    [Parameter, EditorRequired] public IReadOnlyList<PairCard> Cards { get; set; } = [];

    /// <summary>Every card lies face up, and none can be turned.</summary>
    [Parameter] public bool ShowAll { get; set; }

    [Parameter] public EventCallback OnMiss { get; set; }

    private int Columns => Cards.Count switch { <= 6 => 3, <= 8 => 4, 10 => 5, 12 => 4, _ => 6 };

    private async Task FlipAsync(int index)
    {
        if (Game.Locked || ShowAll || _comparing || _open.Contains(index) || _matched.Contains(index)) return;
        _open.Add(index);
        _comparing = _open.Count == 2;
        StateHasChanged();
        await Audio.PlayAsync(Sound.Pop);
        if (Cards[index].Say is { } line) await Audio.SpeakAsync(line);
        if (_open.Count < 2 || _open[1] != index) return;

        var pair = Cards[_open[0]].Pair == Cards[index].Pair;
        await Task.Delay(pair ? 350 : 1100);
        if (pair)
        {
            _matched.UnionWith(_open);
            await Audio.PlayAsync(Sound.Drop);
        }

        _open.Clear();
        _comparing = false;
        if (!pair) await OnMiss.InvokeAsync();
        if (_matched.Count == Cards.Count) await Game.CorrectAsync();
    }
}
