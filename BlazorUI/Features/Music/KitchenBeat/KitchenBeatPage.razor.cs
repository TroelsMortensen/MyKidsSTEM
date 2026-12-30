using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Music.KitchenBeat;

/// <summary>Copy the cook's rhythm for pot, spoon and hands. The pattern can be seen, so it also works without sound.</summary>
public partial class KitchenBeatPage
{
    private const int Beats = 4;
    private const int BeatLength = 430; // milliseconds

    private static readonly (string Glyph, string Name)[] Things = [("🥘", "Gryde"), ("🥄", "Ske"), ("👏", "Klap")];

    // How many of the things are used, and how many times something is hit.
    private static readonly (int Things, int Hits)[] Levels = [(1, 2), (2, 3), (2, 4), (3, 4), (3, 5)];

    // One row of beats for each thing, after each other.
    private bool[] _chef = [];
    private bool[] _mine = [];
    private bool[]? _heard; // the pattern that is playing
    private int _beat;
    private int _run;
    private int _play;

    protected override string GameId => "music/kitchen-beat";

    private bool IsEmpty => !_mine.Any(on => on);

    protected override void SetupRound()
    {
        _play++;
        _run++;
        _heard = null;
        var (things, hits) = Levels[Round];
        _mine = new bool[things * Beats];
        _chef = new bool[things * Beats];
        // Every thing is heard at least once.
        var cells = Enumerable.Range(0, things).Select(thing => thing * Beats + Chance.Between(0, Beats - 1)).ToArray();
        foreach (var cell in cells.Concat(Chance.Shuffled(Enumerable.Range(0, _chef.Length).Except(cells))).Take(hits)) _chef[cell] = true;
        Prompt = Round == 0 ? "Hør kokkens rytme! Kan du lave den samme?" : "Lav den samme rytme som kokken!";
    }

    protected override Task AfterPromptAsync() => IsEmpty ? PlayAsync(_chef) : Task.CompletedTask;

    private bool IsHeard(bool[] pattern, int cell) => _heard == pattern && cell % Beats == _beat;

    private static Task HitAsync(AudioService audio, int thing) => thing switch
    {
        0 => audio.DrumAsync(),
        1 => audio.PlayAsync(Sound.Step),
        _ => audio.PlayAsync(Sound.Pop)
    };

    private async Task ToggleAsync(int cell)
    {
        if (Locked) return;
        _mine[cell] = !_mine[cell];
        if (_mine[cell] && _heard is null) await HitAsync(Audio, cell / Beats);
    }

    private async Task PlayAsync(bool[] pattern)
    {
        if (Locked) return;
        var run = ++_run;
        await Audio.StopSpeechAsync();
        _heard = pattern;
        for (_beat = 0; _beat < Beats; _beat++)
        {
            StateHasChanged();
            for (var thing = 0; thing * Beats < pattern.Length; thing++)
                if (pattern[thing * Beats + _beat]) _ = HitAsync(Audio, thing);
            await PauseAsync(BeatLength);
            if (run != _run || Lifetime.IsCancellationRequested) return;
        }

        _heard = null;
        StateHasChanged();
    }

    private async Task CheckAsync()
    {
        if (Locked) return;
        _run++;
        _heard = null;
        if (_mine.SequenceEqual(_chef)) await CorrectAsync("Ja! Det var den samme rytme!");
        else await WrongAsync("mine");
    }
}
