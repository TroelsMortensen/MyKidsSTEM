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

    private bool _rewardReady;
    private bool _disposed;
    private int _shownLevel;
    private bool _upgraded;

    private int ShownLevel => _shownLevel;
    private bool Upgraded => _upgraded;

    protected override void OnInitialized() => Audio.Changed += OnAudioChanged;

    protected override void OnParametersSet()
    {
        if (!Game.Finished)
        {
            _rewardReady = false;
            _shownLevel = 0;
            _upgraded = false;
            return;
        }

        if (Game.Reward is not { } reward || _rewardReady) return;

        _rewardReady = true;
        _shownLevel = reward.FromLevel;
        _upgraded = false;
        if (reward.ToLevel > reward.FromLevel)
            _ = MorphAsync(reward.ToLevel);
    }

    private async Task MorphAsync(int toLevel)
    {
        await Task.Delay(750);
        if (_disposed || !Game.Finished) return;
        _shownLevel = toLevel;
        _upgraded = true;
        await InvokeAsync(StateHasChanged);
    }

    private bool IsDone(int round) => round < Game.Round || (round == Game.Round && Game.Locked);

    private string DotClass(int round) => IsDone(round) ? "dot done" : round == Game.Round ? "dot now" : "dot";

    private void OnAudioChanged() => InvokeAsync(StateHasChanged);

    public void Dispose()
    {
        _disposed = true;
        Audio.Changed -= OnAudioChanged;
    }
}
