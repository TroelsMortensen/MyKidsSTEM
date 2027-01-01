using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.PianoEcho;

/// <summary>The piano blinks two to four keys. Play the same pattern back to light the lanterns.</summary>
public partial class PianoEchoPage
{
    private static readonly int[] Lengths = [2, 2, 3, 3, 4];

    private int[] _tune = [];
    private int _heard;
    private int _lit = -1;
    private bool _playing;

    protected override string GameId => "music/piano-echo";

    public override int TotalRounds => Lengths.Length;

    protected override void SetupRound()
    {
        _heard = 0;
        _lit = -1;
        _tune = Enumerable.Range(0, Lengths[Round]).Select(_ => Chance.Between(0, 7)).ToArray();
        Prompt = "Klaveret blinker. Spil det samme mønster tilbage!";
    }

    protected override Task AfterPromptAsync() => ShowAsync();

    private async Task ShowAsync()
    {
        if (_playing || Locked) return;
        _playing = true;
        await Audio.StopSpeechAsync();
        foreach (var key in _tune)
        {
            _lit = key;
            StateHasChanged();
            await Audio.NoteAsync("piano", PianoKeys.All[key].Frequency, 420);
            await PauseAsync(160);
            _lit = -1;
            StateHasChanged();
            await PauseAsync(120);
        }

        _playing = false;
        StateHasChanged();
    }

    private async Task PlayAsync(int key)
    {
        if (Locked || _playing) return;
        _lit = key;
        await Audio.NoteAsync("piano", PianoKeys.All[key].Frequency, 400);
        if (key != _tune[_heard])
        {
            _heard = 0;
            await WrongAsync(key.ToString());
            return;
        }

        _heard++;
        if (_heard == _tune.Length) await CorrectAsync("Lanternerne lyser!");
    }
}
