using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Music.SoundMemory;

/// <summary>Pairs to be found by ear: two presents hold the same instrument. As in any memory game, no try is a mistake.</summary>
public partial class SoundMemoryPage
{
    /// <param name="Id">See AudioService.InstrumentAsync.</param>
    private sealed record Instrument(string Id, string Glyph, string Name);

    private const int SoundTime = 1500;

    private static readonly int[] Pairs = [2, 3, 4];

    private readonly Deck<Instrument> _instruments = new(
    [
        new("drum", "🥁", "trommen"), new("bell", "🔔", "klokken"), new("trumpet", "🎺", "trompeten"),
        new("guitar", "🎸", "guitaren"), new("violin", "🎻", "violinen")
    ]);

    private readonly HashSet<Instrument> _found = [];
    private Instrument[] _gifts = [];
    private int _first = -1;
    private int _second = -1;
    private int _sounding = -1;
    private int _play;

    protected override string GameId => "music/sound-memory";

    public override int TotalRounds => Pairs.Length;

    protected override void SetupRound()
    {
        _play++;
        _found.Clear();
        _first = _second = _sounding = -1;
        var chosen = _instruments.Draw(Pairs[Round]);
        _gifts = Chance.Shuffled(chosen.Concat(chosen));
        Prompt = "Der er musik i gaverne! Find to, der lyder ens.";
    }

    private async Task TapAsync(int index)
    {
        // One sound at a time, so that each can be heard.
        if (Locked || _sounding >= 0 || _second >= 0 || index == _first || _found.Contains(_gifts[index])) return;
        if (_first < 0) _first = index;
        else _second = index;

        _sounding = index;
        await Audio.StopSpeechAsync();
        await Audio.InstrumentAsync(_gifts[index].Id);
        await PauseAsync(SoundTime);
        if (Lifetime.IsCancellationRequested) return;
        _sounding = -1;
        if (_second < 0) return;

        var (one, two) = (_gifts[_first], _gifts[_second]);
        _first = _second = -1;
        if (one != two)
        {
            await Audio.PlayAsync(Sound.Drop);
            return;
        }

        _found.Add(one);
        if (_found.Count == Pairs[Round])
        {
            await CorrectAsync($"Ja! Det var {one.Name}! {Danish.Praise()}");
            return;
        }

        await Audio.PlayAsync(Sound.Correct);
        _ = Audio.SpeakAsync($"Det var {one.Name}!");
    }
}
