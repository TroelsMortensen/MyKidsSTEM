using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.PitchPiano;

/// <summary>A bird sings a note. Tap the matching piano key. Later rounds play two notes in a row.</summary>
public partial class PitchPianoPage
{
    private static readonly int[] Lengths = [1, 1, 2, 2, 2];

    private int[] _tune = [];
    private int _heard;
    private int _lit = -1;
    private bool _playing;

    protected override string GameId => "music/pitch-piano";

    public override int TotalRounds => Lengths.Length;

    protected override void SetupRound()
    {
        _heard = 0;
        _lit = -1;
        _tune = Enumerable.Range(0, Lengths[Round]).Select(_ => Chance.Between(0, 7)).ToArray();
        Prompt = Lengths[Round] == 1
            ? "Fuglen synger en tone. Tryk på den tangent, der lyder ens!"
            : "Fuglen synger to toner. Spil dem tilbage på klaveret!";
    }

    protected override Task AfterPromptAsync() => SingAsync();

    private async Task SingAsync()
    {
        if (_playing || Locked) return;
        _playing = true;
        await Audio.StopSpeechAsync();
        foreach (var key in _tune)
        {
            _lit = key;
            StateHasChanged();
            await Audio.ToneAsync(PianoKeys.All[key].Frequency, 560);
            await PauseAsync(180);
        }

        _lit = -1;
        _playing = false;
        StateHasChanged();
    }

    private async Task PlayAsync(int key)
    {
        if (Locked || _playing) return;
        _lit = key;
        await Audio.NoteAsync("piano", PianoKeys.All[key].Frequency, 480);
        if (key != _tune[_heard])
        {
            _heard = 0;
            await WrongAsync(key.ToString());
            return;
        }

        _heard++;
        if (_heard == _tune.Length) await CorrectAsync("Ja! Du ramte tonen!");
    }
}
