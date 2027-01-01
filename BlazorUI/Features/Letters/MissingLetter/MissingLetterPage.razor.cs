using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.MissingLetter;

/// <summary>A written word with a hole in it. Vowels are missing first, since they are the easiest to hear.</summary>
public partial class MissingLetterPage
{
    private const string Vowels = "AEIOUYÆØÅ";

    // Hard to tell apart by ear inside a word, so never offered together.
    private static readonly string[] SoundAlikes = ["EÆIA", "OÅU", "YØ", "BP", "DT", "GK", "CSZ", "VW", "KQC", "MN"];

    private readonly Deck<(string Glyph, string Word)> _words = new(
    [
        ("🐱", "kat"), ("🐭", "mus"), ("🏠", "hus"), ("☀️", "sol"), ("🚗", "bil"), ("🦊", "ræv"), ("🐸", "frø"), ("⛵", "båd"),
        ("🐶", "hund"), ("🐟", "fisk"), ("🐷", "gris"), ("🌙", "måne"), ("🦁", "løve"), ("🍌", "banan"), ("🤖", "robot"), ("🐯", "tiger"), ("🧀", "ost")
    ]);

    private string[] _options = [];
    private string _glyph = "";
    private string _word = " ";
    private int _gap;

    protected override string GameId => "letters/missing-letter";

    public override int TotalRounds => 6;

    private string Answer => _word[_gap].ToString();

    protected override void SetupRound()
    {
        (_glyph, var word) = _words.Draw();
        _word = word.ToUpperInvariant();
        var places = Enumerable.Range(0, _word.Length).ToArray();
        _gap = Chance.Shuffled(places.Where(place => Vowels.Contains(_word[place]) == Round < 3))[0];
        var pool = Danish.Alphabet.Where(letter => !SoundAlikes.Any(group => group.Contains(letter) && group.Contains(Answer)));
        _options = Chance.Options(Answer, pool, Round < 2 ? 3 : Round < 4 ? 4 : 6);
        Prompt = $"{word}. Hvilket bogstav mangler i {word}?";
    }

    private Task PickAsync(string option) => option == Answer
        ? CorrectAsync($"Ja! {Danish.Letter(Answer)}. Der står {_word.ToLowerInvariant()}!")
        : WrongAsync(option);
}
