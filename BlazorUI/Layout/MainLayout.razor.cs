using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace BlazorUI.Layout;

public partial class MainLayout : IDisposable
{
    [Inject] private AudioService Audio { get; set; } = null!;
    [Inject] private ProgressStore Progress { get; set; } = null!;
    [Inject] private NavigationManager Nav { get; set; } = null!;

    private GameInfo? CurrentGame { get; set; }

    // Sound can also be turned on from inside a game (SoundNeeded).
    protected override void OnInitialized()
    {
        Audio.Changed += OnAudioChanged;
        Nav.LocationChanged += OnLocationChanged;
        RefreshGame();
    }

    private async Task ToggleSoundAsync()
    {
        var muted = !Audio.Muted;
        await Audio.SetMutedAsync(muted);
        await Progress.SetMutedAsync(muted);
        await Audio.PlayAsync(Sound.Pop);
    }

    private void OnAudioChanged() => InvokeAsync(StateHasChanged);

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e) =>
        InvokeAsync(() =>
        {
            RefreshGame();
            StateHasChanged();
        });

    private void RefreshGame() =>
        CurrentGame = GameCatalog.FindByRoute(Nav.ToBaseRelativePath(Nav.Uri));

    public void Dispose()
    {
        Audio.Changed -= OnAudioChanged;
        Nav.LocationChanged -= OnLocationChanged;
    }
}
