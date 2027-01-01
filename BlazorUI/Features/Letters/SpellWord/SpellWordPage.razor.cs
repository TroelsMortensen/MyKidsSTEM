using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.SpellWord;

/// <summary>Spell the whole word letter by letter. Unlike Byg ordet, no letter is given, and some tiles do not belong.</summary>
public partial class SpellWordPage
{
    private static readonly (string Glyph, string Word)[][] Words =
    [
        [("🍦", "is"), ("🐮", "ko"), ("🥚", "æg")],
        [("☀️", "sol"), ("🐱", "kat"), ("🏠", "hus"), ("🚗", "bil"), ("🐭", "mus"), ("⛵", "båd")],
        [("🐝", "bi"), ("🐸", "frø"), ("🧀", "ost"), ("🌳", "træ"), ("🦊", "ræv"), ("🎩", "hat")],
        [("🐶", "hund"), ("🐟", "fisk"), ("🐴", "hest"), ("🌙", "måne"), ("🐦", "fugl")],
        [("🍌", "banan"), ("🍎", "æble"), ("🤖", "robot"), ("🐯", "tiger"), ("🌹", "rose"), ("🍋", "citron")]
    ];

    private readonly HashSet<int> _used = [];
    private string _glyph = "";
    private string _word = "";
    private char[] _tiles = [];
    private int _spelled;

    protected override string GameId => "letters/spell-word";

    public override int TotalRounds => Words.Length;

    private int HintTile => ShowHint && _spelled < _word.Length
        ? Array.FindIndex(_tiles, 0, tile => tile == _word[_spelled]) is var first && _used.Contains(first)
            ? Array.FindLastIndex(_tiles, tile => tile == _word[_spelled])
            : first
        : -1;

    protected override void SetupRound()
    {
        _used.Clear();
        _spelled = 0;
        (_glyph, var word) = Chance.Shuffled(Words[Round])[0];
        _word = word.ToUpperInvariant();
        var extra = Chance.Shuffled(Danish.Alphabet.Select(letter => letter[0]).Except(_word)).Take(Round < 2 ? 2 : 3);
        _tiles = Chance.Shuffled(_word.Concat(extra));
        Prompt = $"Stav til {word}!";
    }

    private async Task PickAsync(int tile)
    {
        if (Locked || _used.Contains(tile)) return;
        if (_tiles[tile] != _word[_spelled])
        {
            await WrongAsync(tile.ToString());
            return;
        }

        _used.Add(tile);
        _spelled++;
        if (_spelled == _word.Length)
        {
            await CorrectAsync($"{_word.ToLowerInvariant()}! {Danish.Praise()}");
            return;
        }

        await Audio.PlayAsync(Sound.Drop);
        _ = Audio.SpeakAsync(Danish.Letter(_tiles[tile].ToString()));
    }
}
