using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>Everything around a game: speaker button, progress dots, mascot and the reward screen.</summary>
public partial class GameFrame : IDisposable
{
    [Inject] private AudioService Audio { get; set; } = null!;

    [Parameter, EditorRequired] public GamePageBase Game { get; set; } = null!;
    /// <summary>Question on the left, answers on the right. For games that would otherwise stack them.</summary>
    [Parameter] public bool SideBySide { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }

    protected override void OnInitialized() => Audio.Changed += OnAudioChanged;

    private bool IsDone(int round) => round < Game.Round || (round == Game.Round && Game.Locked);

    private string DotClass(int round) => IsDone(round) ? "dot done" : round == Game.Round ? "dot now" : "dot";

    private void OnAudioChanged() => InvokeAsync(StateHasChanged);

    public void Dispose() => Audio.Changed -= OnAudioChanged;
}
