using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.DanishVowels;

/// <summary>Listen for æ, ø or å, which may be anywhere in the word.</summary>
public partial class DanishVowelsPage
{
    private const string Vowels = "æøå";

    // Exactly one of the three letters in every word.
    private readonly Dictionary<char, Deck<(string Glyph, string Word)>> _words = new()
    {
        ['æ'] = new([("🌳", "træ"), ("🍎", "æble"), ("🥚", "æg"), ("🦊", "ræv"), ("🍐", "pære")]),
        ['ø'] = new([("🐸", "frø"), ("🦁", "løve"), ("👂", "øre"), ("🐻", "bjørn"), ("🔑", "nøgle"), ("🚪", "dør")]),
        ['å'] = new([("⛵", "båd"), ("🌙", "måne"), ("✋", "hånd"), ("🔒", "lås"), ("🦚", "påfugl")])
    };

    private char[] _plan = [];
    private char _answer;
    private string _glyph = "";
    private string _word = "";

    protected override string GameId => "letters/danish-vowels";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        // Each letter twice.
        if (Round == 0) _plan = Chance.Shuffled(Vowels + Vowels);
        _answer = _plan[Round];
        (_glyph, _word) = _words[_answer].Draw();
        Prompt = $"{_word}. Er der æ, ø eller å i {_word}?";
    }

    private Task PickAsync(char vowel) => vowel == _answer
        ? CorrectAsync($"Ja! Der er {_answer} i {_word}!")
        : WrongAsync(vowel.ToString());
}
