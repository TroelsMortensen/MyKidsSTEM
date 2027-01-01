using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>Where a program is written: the cards chosen so far, the cards to choose from, clear and run.</summary>
public partial class ProgramPanel
{
    private const int LongestProgram = 16;

    [Inject] private AudioService Audio { get; set; } = null!;

    /// <summary>The page's own list. The panel adds to it and removes from it.</summary>
    [Parameter, EditorRequired] public List<CodeCard> Program { get; set; } = [];

    [Parameter, EditorRequired] public IReadOnlyList<CodeCard> Cards { get; set; } = [];

    /// <summary>How many cards there is room for, shown as empty places. 0 for a program without a tight limit.</summary>
    [Parameter] public int Slots { get; set; }

    /// <summary>Draws the program as one that is repeated.</summary>
    [Parameter] public bool Loop { get; set; }

    [Parameter] public int Step { get; set; } = -1;
    [Parameter] public bool Busy { get; set; }
    [Parameter] public CodeCard? HintCard { get; set; }

    /// <summary>Shown above the program.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    [Parameter] public EventCallback OnChanged { get; set; }
    [Parameter] public EventCallback OnRun { get; set; }
    [Parameter] public EventCallback OnReset { get; set; }

    private int Limit => Slots > 0 ? Slots : LongestProgram;

    private async Task AddAsync(CodeCard card)
    {
        if (Busy || Program.Count >= Limit) return;
        Program.Add(card);
        await OnChanged.InvokeAsync();
        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync(card.Name);
    }

    private async Task RemoveAsync(int place)
    {
        if (Busy) return;
        Program.RemoveAt(place);
        await OnChanged.InvokeAsync();
        await Audio.PlayAsync(Sound.Drop);
    }
}
