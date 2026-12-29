using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Layout;

public partial class MainLayout : IDisposable
{
    [Inject] private AudioService Audio { get; set; } = null!;
    [Inject] private ProgressStore Progress { get; set; } = null!;

    // Sound can also be turned on from inside a game (SoundNeeded).
    protected override void OnInitialized() => Audio.Changed += OnAudioChanged;

    private async Task ToggleSoundAsync()
    {
        var muted = !Audio.Muted;
        await Audio.SetMutedAsync(muted);
        await Progress.SetMutedAsync(muted);
        await Audio.PlayAsync(Sound.Pop);
    }

    private void OnAudioChanged() => InvokeAsync(StateHasChanged);

    public void Dispose() => Audio.Changed -= OnAudioChanged;
}
