using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.LastLetter;

/// <summary>Which letter does the word end with? The matching picture game for the first letter already exists.</summary>
public partial class LastLetterPage
{
    private static readonly (string Glyph, string Word)[] Words =
    [
        ("🐱", "kat"), ("🐭", "mus"), ("🏠", "hus"), ("☀️", "sol"), ("🚗", "bil"), ("🦊", "ræv"), ("🐸", "frø"), ("⛵", "båd"),
        ("🐶", "hund"), ("🐟", "fisk"), ("🐷", "gris"), ("🌙", "måne"), ("🦁", "løve"), ("🍌", "banan"), ("🤖", "robot"),
        ("🐯", "tiger"), ("🧀", "ost"), ("🎩", "hat"), ("🌳", "træ"), ("🍦", "is"), ("🐮", "ko"), ("🥚", "æg")
    ];

    private static readonly string[] SoundAlikes = ["CKSZQ", "VW", "BP", "DT", "GK", "IYJ", "EÆ", "OÅ"];

    private readonly Deck<(string Glyph, string Word)> _deck = new(Words);
    private string _glyph = "";
    private string _word = "";
    private string _answer = "";
    private string[] _options = [];

    protected override string GameId => "letters/last-letter";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        (_glyph, _word) = _deck.Draw();
        _answer = _word[^1].ToString().ToUpperInvariant();
        var pool = Danish.Alphabet.Where(letter => !SoundAlikes.Any(group => group.Contains(letter) && group.Contains(_answer)));
        _options = Chance.Options(_answer, pool, Round < 2 ? 3 : 4);
        Prompt = $"{_word}. Hvad slutter {_word} med?";
    }

    private Task SayWordAsync() => Audio.SpeakAsync(_word);

    private Task PickAsync(string option) => option == _answer
        ? CorrectAsync($"Ja! {Danish.Letter(_answer)}, {_word}!")
        : WrongAsync(option);
}
