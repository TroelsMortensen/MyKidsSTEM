using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.CompoundWords;

/// <summary>Danish glues words together. Hear the long word, then find the half that is missing.</summary>
public partial class CompoundWordsPage
{
    private sealed record Part(string Glyph, string Name);

    private sealed record Compound(string Glyph, string Name, Part First, Part Second);

    private static readonly Compound[] Words =
    [
        new("🕶️", "solbriller", new("☀️", "sol"), new("👓", "briller")),
        new("⛄", "snemand", new("❄️", "sne"), new("👨", "mand")),
        new("⚽", "fodbold", new("🦶", "fod"), new("🏐", "bold")),
        new("🚒", "brandbil", new("🔥", "brand"), new("🚗", "bil")),
        new("🌈", "regnbue", new("🌧️", "regn"), new("🏹", "bue")),
        new("👜", "håndtaske", new("✋", "hånd"), new("🎒", "taske")),
        new("🍉", "vandmelon", new("💧", "vand"), new("🍈", "melon")),
        new("🥞", "pandekage", new("🍳", "pande"), new("🎂", "kage"))
    ];

    private readonly Deck<Compound> _words = new(Words);
    private Compound _word = Words[0];
    private Part[] _options = [];
    private bool _missingFirst;
    private int _play;

    protected override string GameId => "letters/compound-words";

    private Part Answer => _missingFirst ? _word.First : _word.Second;

    protected override void SetupRound()
    {
        _play++;
        _word = _words.Draw();
        // The end of a word is easier to hear than its beginning.
        _missingFirst = Round >= 3;
        _options = Chance.Options(Answer, Words.Select(word => _missingFirst ? word.First : word.Second), Round == 0 ? 2 : 3);
        Prompt = _missingFirst
            ? $"{_word.Name}! Hvad mangler foran {_word.Second.Name}?"
            : $"{_word.Name}! {_word.First.Name} og hvad?";
    }

    private Task PickAsync(Part option) => option == Answer
        ? CorrectAsync($"{_word.First.Name} og {_word.Second.Name} bliver til {_word.Name}!")
        : WrongAsync(option.Name);
}
