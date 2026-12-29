using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.BuildWord;

public partial class BuildWordPage
{
    // No word may repeat a letter: OrderBoard needs distinct items.
    private readonly Deck<(string Glyph, string Word)> _short = new(
    [
        ("🐱", "kat"), ("🐭", "mus"), ("🏠", "hus"), ("☀️", "sol"), ("🚗", "bil"), ("🚂", "tog"),
        ("📖", "bog"), ("🎩", "hat"), ("🌳", "træ"), ("⛵", "båd"), ("🦊", "ræv"), ("🐸", "frø")
    ]);

    private readonly Deck<(string Glyph, string Word)> _long = new(
    [
        ("🐶", "hund"), ("🐟", "fisk"), ("🐴", "hest"), ("🐷", "gris"), ("🌙", "måne"),
        ("🦁", "løve"), ("🐦", "fugl"), ("👑", "krone")
    ]);

    private string[] _letters = [];
    private string _glyph = "";
    private string _word = "";
    private int _play;

    protected override string GameId => "letters/build-word";

    public override int TotalRounds => 4;

    protected override void SetupRound()
    {
        _play++;
        (_glyph, _word) = (Round < 2 ? _short : _long).Draw();
        _letters = _word.ToUpperInvariant().Select(letter => letter.ToString()).ToArray();
        Prompt = $"Byg ordet {_word}!";
    }

    private Task SpellAsync() => CorrectAsync($"{_word}! {Danish.Praise()}");
}
