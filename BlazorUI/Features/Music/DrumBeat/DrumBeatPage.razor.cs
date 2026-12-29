using System.Diagnostics;

namespace BlazorUI.Features.Music.DrumBeat;

/// <summary>Drum along with a steady beat. Hits on the beat fill the notes; other hits just make noise.</summary>
public partial class DrumBeatPage
{
    private const int Goal = 8;

    // How far from a beat a hit may be, as a share of the time between beats. Generous on purpose.
    private const double Tolerance = 0.3;

    private static readonly int[] Intervals = [1000, 820, 680];

    private readonly Stopwatch _sinceBeat = new();
    private int _beat;
    private int _lastHitBeat;
    private int _hits;
    private int _run;
    private bool _justHit;

    protected override string GameId => "music/drum-beat";

    public override int TotalRounds => Intervals.Length;

    private int Interval => Intervals[Round];

    protected override void SetupRound()
    {
        _hits = 0;
        _lastHitBeat = -1;
        _sinceBeat.Reset();
        _run++;
        Prompt = "Slå på trommen, hver gang den hopper!";
    }

    protected override async Task AfterPromptAsync()
    {
        var run = _run;
        while (run == _run && !Locked && !Lifetime.IsCancellationRequested)
        {
            _beat++;
            _sinceBeat.Restart();
            StateHasChanged();
            await Audio.ToneAsync(880, 90);
            await PauseAsync(Interval);
        }
    }

    private async Task HitAsync()
    {
        if (Locked) return;
        var elapsed = _sinceBeat.Elapsed.TotalMilliseconds;
        var nearest = elapsed < Interval / 2d ? _beat : _beat + 1;
        var distance = double.Min(elapsed, double.Abs(Interval - elapsed));
        var onBeat = _sinceBeat.IsRunning && distance <= Interval * Tolerance && nearest != _lastHitBeat;

        if (onBeat)
        {
            _lastHitBeat = nearest;
            _hits++;
            _justHit = true;
        }

        await Audio.DrumAsync();
        if (_hits == Goal)
        {
            _justHit = false;
            await CorrectAsync("Sikke en god rytme!");
            return;
        }

        if (!onBeat) return;
        await PauseAsync(140);
        _justHit = false;
    }
}
