using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.Syllables;

/// <summary>Clap once for every syllable. Tapping the picture says the word slowly, one syllable at a time.</summary>
public partial class SyllablesPage
{
    private const int MaxClaps = 6;

    private sealed record Word(string Glyph, params string[] Parts)
    {
        public string Name => string.Concat(Parts);
    }

    private readonly Deck<Word> _short = new(
    [
        new("🐱", "kat"), new("☀️", "sol"), new("🐭", "mus"), new("🏠", "hus"),
        new("🍌", "ba", "nan"), new("🦒", "gi", "raf"), new("🍅", "to", "mat"), new("🤖", "ro", "bot")
    ]);

    private readonly Deck<Word> _medium = new(
    [
        new("🐧", "ping", "vin"), new("🐥", "kyl", "ling"), new("🍓", "jord", "bær"),
        new("🐘", "e", "le", "fant"), new("🍍", "a", "na", "nas"), new("🕷️", "ed", "der", "kop"), new("🦇", "fla", "ger", "mus")
    ]);

    private readonly Deck<Word> _long = new(
    [
        new("🦋", "som", "mer", "fugl"), new("🐢", "skild", "pad", "de"), new("🥕", "gu", "le", "rod"),
        new("🐊", "kro", "ko", "dil", "le"), new("🚁", "he", "li", "kop", "ter")
    ]);

    private Word _word = null!;
    private int _claps;

    protected override string GameId => "letters/syllables";

    protected override void SetupRound()
    {
        _claps = 0;
        _word = (Round < 2 ? _short : Round < 4 ? _medium : _long).Draw();
        Prompt = $"{_word.Name}! Klap en gang for hver stavelse i {_word.Name}.";
    }

    private Task SaySlowlyAsync() => Audio.SpeakAsync(string.Join(", ", _word.Parts));

    private async Task ClapAsync()
    {
        if (Locked || _claps >= MaxClaps) return;
        _claps++;
        await Audio.DrumAsync();
    }

    private async Task TakeBackAsync()
    {
        if (Locked || _claps == 0) return;
        _claps--;
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync() => _claps == _word.Parts.Length
        ? CorrectAsync($"{string.Join(", ", _word.Parts)}. {_word.Name}! {Danish.Praise()}")
        : WrongAsync("claps");
}
