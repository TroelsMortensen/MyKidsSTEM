using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.FastSlow;

/// <summary>Footsteps behind a tree: is it the slow tortoise or the quick hare?</summary>
public partial class FastSlowPage
{
    private const int WalkLength = 3200; // milliseconds

    // Milliseconds between steps, for the hare and the tortoise. They come closer together.
    private static readonly (int Fast, int Slow)[] Levels = [(200, 950), (220, 850), (240, 760), (260, 680), (280, 600)];

    private bool _fast;
    private bool _walking;

    protected override string GameId => "music/fast-slow";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _fast = Chance.Between(0, 1) == 1;
        _walking = false;
        Prompt = "Skildpadden går langsomt, og haren løber hurtigt. Lyt! Hvem kommer her?";
    }

    protected override Task AfterPromptAsync() => WalkAsync();

    private async Task WalkAsync()
    {
        if (_walking || Locked) return;
        _walking = true;
        await Audio.StopSpeechAsync();
        StateHasChanged();
        var gap = _fast ? Levels[Round].Fast : Levels[Round].Slow;
        for (var time = 0; time < WalkLength && !Locked && !Lifetime.IsCancellationRequested; time += gap)
        {
            await Audio.DrumAsync();
            await PauseAsync(gap);
        }

        _walking = false;
        StateHasChanged();
    }

    private Task PickAsync(bool fast) => fast == _fast
        ? CorrectAsync(_fast ? "Ja! Det er haren. Den løber hurtigt!" : "Ja! Det er skildpadden. Den går langsomt!")
        : WrongAsync(fast ? "fast" : "slow");
}
