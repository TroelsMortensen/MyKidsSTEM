using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.UpDown;

/// <summary>Does the tune climb or fall? Long tunes first, then only two notes.</summary>
public partial class UpDownPage
{
    // C major, one octave.
    private static readonly double[] Scale = [261.63, 293.66, 329.63, 349.23, 392.00, 440.00, 493.88, 523.25];

    // Steps of the scale, going up.
    private static readonly int[][] Levels = [[0, 2, 4, 5, 7], [0, 1, 2, 3, 4], [1, 3, 5, 7], [2, 4, 6], [0, 4], [3, 5]];

    private int[] _notes = [];
    private int _sounding = -1;
    private bool _up;
    private bool _playing;

    protected override string GameId => "music/up-down";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _up = Chance.Between(0, 1) == 1;
        _notes = _up ? Levels[Round] : Levels[Round].Reverse().ToArray();
        _sounding = -1;
        _playing = false;
        Prompt = "Lyt! Går melodien op ad trappen eller ned ad trappen?";
    }

    protected override Task AfterPromptAsync() => PlayAsync();

    private async Task PlayAsync()
    {
        if (_playing || Locked) return;
        _playing = true;
        await Audio.StopSpeechAsync();
        for (var i = 0; i < _notes.Length && !Locked && !Lifetime.IsCancellationRequested; i++)
        {
            _sounding = i;
            StateHasChanged();
            await Audio.ToneAsync(Scale[_notes[i]], 420);
            await PauseAsync(460);
        }

        _sounding = -1;
        _playing = false;
        StateHasChanged();
    }

    private Task PickAsync(bool up) => up == _up
        ? CorrectAsync(_up ? "Ja! Melodien gik op!" : "Ja! Melodien gik ned!")
        : WrongAsync(up ? "up" : "down");
}
