using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.WordSearch;

/// <summary>A short word hides in a square of letters, across at first and later also downwards.</summary>
public partial class WordSearchPage
{
    // The side of the square, whether the word runs downwards, and whether it has four letters.
    private static readonly (int Size, bool Down, bool Long)[] Levels =
        [(3, false, false), (4, false, false), (4, true, false), (4, false, true), (5, true, true)];

    private readonly Deck<(string Glyph, string Word)> _short = new(
    [
        ("🐱", "kat"), ("🐭", "mus"), ("🏠", "hus"), ("☀️", "sol"), ("🚗", "bil"), ("🚂", "tog"),
        ("📖", "bog"), ("🎩", "hat"), ("🌳", "træ"), ("⛵", "båd"), ("🦊", "ræv"), ("🐸", "frø")
    ]);

    private readonly Deck<(string Glyph, string Word)> _long = new(
    [
        ("🐶", "hund"), ("🐟", "fisk"), ("🐴", "hest"), ("🐷", "gris"), ("🌙", "måne"), ("🦁", "løve"), ("🐦", "fugl")
    ]);

    private readonly HashSet<int> _found = [];
    private string[] _grid = [];
    private int[] _cells = []; // where the letters of the word are
    private string _glyph = "";
    private string _word = "";
    private int _size;
    private int _play;

    protected override string GameId => "letters/word-search";

    /// <summary>The first letter that is still missing, or -1.</summary>
    private int Next => _cells.Where(cell => !_found.Contains(cell)).DefaultIfEmpty(-1).First();

    protected override void SetupRound()
    {
        _play++;
        _found.Clear();
        (_size, var down, var isLong) = Levels[Round];
        (_glyph, var word) = (isLong ? _long : _short).Draw();
        _word = word.ToUpperInvariant();

        var lane = Chance.Between(0, _size - 1);
        var start = Chance.Between(0, _size - _word.Length);
        _cells = Enumerable.Range(start, _word.Length).Select(at => down ? at * _size + lane : lane * _size + at).ToArray();

        // No letter of the word anywhere else, so that each of them has only one right place.
        var others = Danish.Alphabet.Where(letter => !_word.Contains(letter)).ToArray();
        _grid = Enumerable.Range(0, _size * _size).Select(_ => others[Chance.Between(0, others.Length - 1)]).ToArray();
        for (var i = 0; i < _word.Length; i++) _grid[_cells[i]] = _word[i].ToString();

        Prompt = $"Find ordet {word}! Tryk på bogstaverne.";
    }

    private async Task TapAsync(int cell)
    {
        if (Locked || _found.Contains(cell)) return;
        if (!_cells.Contains(cell))
        {
            await WrongAsync(cell.ToString());
            return;
        }

        _found.Add(cell);
        if (Next < 0)
        {
            await CorrectAsync($"{_word.ToLowerInvariant()}! {Danish.Praise()}");
            return;
        }

        await Audio.PlayAsync(Sound.Drop);
        _ = Audio.SpeakAsync(Danish.Letter(_grid[cell]));
    }
}
