using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.HighLow;

public partial class HighLowPage
{
    // Low and high tone per round; they move closer together. Below about 200 Hz a tablet speaker gets too quiet.
    private static readonly (double Low, double High)[] Levels =
        [(196, 1568), (220, 1319), (220, 1175), (247, 988), (262, 880), (294, 784)];

    private bool _high;
    private bool _playing;

    protected override string GameId => "music/high-low";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _high = Chance.Between(0, 1) == 1;
        _playing = false;
        Prompt = "Bjørnen synger lavt, og musen synger højt. Hvem synger nu?";
    }

    protected override Task AfterPromptAsync() => PlayAsync();

    private async Task PlayAsync()
    {
        if (_playing || Locked) return;
        _playing = true;
        await Audio.StopSpeechAsync();
        StateHasChanged();
        var (low, high) = Levels[Round];
        for (var i = 0; i < 2 && !Locked && !Lifetime.IsCancellationRequested; i++)
        {
            await Audio.ToneAsync(_high ? high : low, 600);
            await PauseAsync(700);
        }

        _playing = false;
        StateHasChanged();
    }

    private Task PickAsync(bool high) => high == _high
        ? CorrectAsync(_high ? "Ja! Det var en høj tone!" : "Ja! Det var en lav tone!")
        : WrongAsync(high ? "high" : "low");
}
