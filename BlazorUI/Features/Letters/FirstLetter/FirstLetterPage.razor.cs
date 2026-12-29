using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.FirstLetter;

public partial class FirstLetterPage
{
    private static readonly (string Glyph, string Word)[] Words =
    [
        ("🐒", "abe"), ("🍍", "ananas"), ("🚗", "bil"), ("🍌", "banan"), ("🐻", "bjørn"), ("🚲", "cykel"), ("🍋", "citron"),
        ("🐬", "delfin"), ("🚪", "dør"), ("🐘", "elefant"), ("🐟", "fisk"), ("🐸", "frø"), ("🐷", "gris"), ("🎁", "gave"),
        ("🐶", "hund"), ("🏠", "hus"), ("🍦", "is"), ("🎅", "julemand"), ("🐱", "kat"), ("🐮", "ko"), ("🦁", "løve"),
        ("🐭", "mus"), ("🌙", "måne"), ("🔑", "nøgle"), ("🧀", "ost"), ("🐧", "pingvin"), ("🍐", "pære"), ("🦊", "ræv"),
        ("🤖", "robot"), ("☀️", "sol"), ("🐍", "slange"), ("🚂", "tog"), ("🐯", "tiger"), ("🦉", "ugle"), ("🌋", "vulkan"),
        ("🦓", "zebra"), ("🍎", "æble"), ("🥚", "æg"), ("👂", "øre"), ("👁️", "øje")
    ];

    // Hard to tell apart by ear for a beginner, so never offered together.
    private static readonly string[] SoundAlikes = ["CKSZQ", "VW", "BP", "DT", "GK", "IYJ", "EÆ", "OÅ"];

    private readonly Deck<(string Glyph, string Word)> _deck = new(Words);
    private string _glyph = "";
    private string _word = "";
    private string _answer = "";
    private string[] _options = [];

    protected override string GameId => "letters/first-letter";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        (_glyph, _word) = _deck.Draw();
        _answer = _word[..1].ToUpperInvariant();
        var pool = Danish.Alphabet.Where(letter => !SoundAlikes.Any(group => group.Contains(letter) && group.Contains(_answer)));
        _options = Chance.Options(_answer, pool, Round < 2 ? 3 : 4);
        Prompt = $"{_word}. Hvad begynder {_word} med?";
    }

    private Task SayWordAsync() => Audio.SpeakAsync(_word);

    private Task PickAsync(string option) => option == _answer
        ? CorrectAsync($"Ja! {Danish.Letter(_answer)}, {_word}!")
        : WrongAsync(option);
}
