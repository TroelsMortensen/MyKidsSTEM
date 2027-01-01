using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.DanceLoop;

/// <summary>A long dance from a short program: find the part that repeats, and how many times.</summary>
public partial class DanceLoopPage
{
    private static readonly CodeCard[] Moves =
        [new("clap", "Klap", "👏"), new("hop", "Hop", "🦘"), new("spin", "Snur rundt", "💫"), new("wave", "Vink", "👋")];

    private static readonly int[] Times = [2, 3, 4];

    // Different moves in the part that repeats, and how many times it does.
    private static readonly (int Length, int Times)[] Levels = [(1, 3), (2, 2), (2, 3), (3, 2), (2, 4), (3, 3)];

    private readonly List<CodeCard> _program = [];
    private CodeCard[] _part = [];
    private CodeCard[] _dance = [];
    private CodeCard? _move;
    private int _rightTimes;
    private int _times;
    private int _danced;
    private int _beat;
    private int _run;
    private int _step = -1;
    private bool _running;

    protected override string GameId => "coding/dance-loop";

    public override int TotalRounds => Levels.Length;

    private CodeCard? HintCard => ShowHint && _program.Count < _part.Length && _program.SequenceEqual(_part.Take(_program.Count))
        ? _part[_program.Count]
        : null;

    protected override void SetupRound()
    {
        (var length, _rightTimes) = Levels[Round];
        _part = Chance.Shuffled(Moves)[..length];
        _dance = Enumerable.Repeat(_part, _rightTimes).SelectMany(part => part).ToArray();
        _times = Times[0];
        _program.Clear();
        Rest();
        Prompt = "Lær robotten dansen! Hvilke trin bliver gentaget, og hvor mange gange?";
    }

    private void Rest()
    {
        _run++;
        _running = false;
        _danced = 0;
        _step = -1;
        _move = null;
    }

    private async Task ChooseAsync(int times)
    {
        if (Locked || _running) return;
        _times = times;
        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync($"{Danish.Number(times)} gange");
    }

    private async Task RunAsync()
    {
        if (Locked || _running || _program.Count == 0) return;
        Rest();
        var run = _run;
        _running = true;
        var steps = Enumerable.Repeat(_program.ToArray(), _times).SelectMany(part => part).ToArray();
        for (var i = 0; i < steps.Length; i++)
        {
            _step = i % _program.Count;
            _move = steps[i];
            _beat++;
            if (i >= _dance.Length || _dance[i] != _move) break;
            _danced = i + 1;
            StateHasChanged();
            await Audio.ToneAsync(330 + 90 * Array.IndexOf(Moves, _move), 260);
            await PauseAsync(480);
            if (run != _run || Lifetime.IsCancellationRequested) return;
        }

        if (_danced == _dance.Length && steps.Length == _dance.Length)
        {
            await CorrectAsync("Sikke en dans! Og programmet er helt kort!");
            return;
        }

        await WrongAsync("robot");
        await PauseAsync(500);
        if (run == _run) Rest();
    }

    private async Task ResetAsync()
    {
        if (Locked) return;
        Rest();
        _program.Clear();
        await Audio.PlayAsync(Sound.Drop);
    }
}
