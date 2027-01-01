namespace BlazorUI.Features.Nature.Breathe;

/// <summary>Breathe with a bubble: grow, hold a little, then shrink. Nothing to get wrong.</summary>
public partial class BreathePage
{
    private string _phase = "klar";
    private int _breath;
    private int _play;

    protected override string GameId => "nature/breathe";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _play++;
        _breath = 0;
        _phase = "klar";
        Prompt = "Træk vejret med boblen. Tryk, når du er klar.";
    }

    private async Task BreatheAsync()
    {
        if (Locked || _phase is "ind" or "hold" or "ud") return;
        _phase = "ind";
        Prompt = "Træk vejret ind...";
        _ = Audio.SpeakAsync(Prompt);
        StateHasChanged();
        await PauseAsync(3500);
        if (Lifetime.IsCancellationRequested) return;

        _phase = "hold";
        Prompt = "Hold vejret...";
        StateHasChanged();
        await PauseAsync(1200);
        if (Lifetime.IsCancellationRequested) return;

        _phase = "ud";
        Prompt = "Pust ud...";
        _ = Audio.SpeakAsync(Prompt);
        StateHasChanged();
        await PauseAsync(3500);
        if (Lifetime.IsCancellationRequested) return;

        _breath++;
        _phase = "klar";
        if (_breath >= 3)
        {
            await CorrectAsync("Sådan. Nu er kroppen rolig.");
            return;
        }

        Prompt = "En gang til, når du er klar.";
        StateHasChanged();
    }
}
