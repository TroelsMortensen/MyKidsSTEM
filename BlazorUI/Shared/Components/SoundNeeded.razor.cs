using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

public partial class SoundNeeded : IDisposable
{
    [Inject] private AudioService Audio { get; set; } = null!;
    [Inject] private ProgressStore Progress { get; set; } = null!;

    protected override void OnInitialized() => Audio.Changed += OnAudioChanged;

    private async Task TurnOnAsync()
    {
        await Audio.SetMutedAsync(false);
        await Progress.SetMutedAsync(false);
        await Audio.PlayAsync(Sound.Pop);
    }

    private void OnAudioChanged() => InvokeAsync(StateHasChanged);

    public void Dispose() => Audio.Changed -= OnAudioChanged;
}
