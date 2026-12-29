using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Music.SongMaker;

/// <summary>Place notes on a grid and hear them as a song. Nothing to solve; the child decides when it is done.</summary>
public partial class SongMakerPage
{
    private const int Steps = 8;
    private const int StepLength = 330; // milliseconds

    // Highest first. These five notes sound good together in any order.
    private static readonly (string Name, string Colour, double Frequency)[] Notes =
    [
        ("A", "#8a63f0", 440.00), ("G", "#2f98ea", 392.00), ("E", "#35c46a", 329.63), ("D", "#ffc53d", 293.66), ("C", "#ff5d5d", 261.63)
    ];

    private readonly bool[,] _song = new bool[Notes.Length, Steps];
    private int _playing = -1; // the step being heard, or -1
    private int _run;
    private bool _heard;

    protected override string GameId => "music/song-maker";

    public override int TotalRounds => 1;

    private bool IsEmpty => !_song.Cast<bool>().Any(on => on);

    protected override void SetupRound()
    {
        Array.Clear(_song);
        _run++;
        _playing = -1;
        _heard = false;
        Prompt = "Lav din egen sang! Sæt toner på pladen, og tryk på pilen for at høre den.";
    }

    private async Task ToggleAsync(int note, int step)
    {
        if (Locked) return;
        _song[note, step] = !_song[note, step];
        // While the song plays, a new note is heard when its turn comes.
        if (_song[note, step] && _playing < 0) await Audio.ToneAsync(Notes[note].Frequency, StepLength);
    }

    private async Task PlayOrStopAsync()
    {
        if (Locked) return;
        var run = ++_run;
        if (_playing >= 0)
        {
            _playing = -1;
            return;
        }

        await Audio.StopSpeechAsync();
        for (var step = 0; step < Steps; step++)
        {
            if (run != _run || Locked || Lifetime.IsCancellationRequested) return;
            _playing = step;
            StateHasChanged();
            for (var note = 0; note < Notes.Length; note++)
                if (_song[note, step]) _ = Audio.ToneAsync(Notes[note].Frequency, StepLength + 120);
            await PauseAsync(StepLength);
        }

        if (run != _run) return;
        _playing = -1;
        _heard = true;
    }

    private async Task ClearAsync()
    {
        if (Locked) return;
        Array.Clear(_song);
        _run++;
        _playing = -1;
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task FinishSongAsync()
    {
        _run++;
        _playing = -1;
        return CorrectAsync("Sikke en flot sang!");
    }
}
