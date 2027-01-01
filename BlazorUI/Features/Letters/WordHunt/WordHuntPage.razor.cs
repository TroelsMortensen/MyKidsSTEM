using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.WordHunt;

/// <summary>Several words hide in one square. Pull the finger from the first letter to the last, across or down.</summary>
public partial class WordHuntPage
{
    private const int Cell = 20;

    // Side of the square, and how many words of up to how many letters.
    private static readonly (int Size, int Words, int Longest)[] Levels = [(4, 2, 3), (5, 2, 3), (5, 3, 4), (6, 3, 5)];

    private static readonly (string Glyph, string Word)[] All =
    [
        ("🍦", "is"), ("🐮", "ko"), ("☀️", "sol"), ("🐱", "kat"), ("🐭", "mus"), ("🏠", "hus"), ("🚗", "bil"), ("🚂", "tog"), ("📖", "bog"), ("🎩", "hat"),
        ("⛵", "båd"), ("🦊", "ræv"), ("🐸", "frø"), ("🐶", "hund"), ("🐟", "fisk"), ("🐴", "hest"), ("🐷", "gris"), ("🍎", "æble"), ("🍌", "banan"), ("🤖", "robot")
    ];

    private readonly List<string> _foundWords = [];
    private readonly List<int[]> _foundLines = [];
    private readonly Dictionary<string, int> _starts = []; // the cell where each word begins
    private (string Glyph, string Word)[] _words = [];
    private char[] _grid = [];
    private int[] _marked = [];
    private int _from = -1;
    private int _size = 1;
    private int _play;

    protected override string GameId => "letters/word-hunt";

    public override int TotalRounds => Levels.Length;

    /// <summary>The first letter of a word that is still hidden.</summary>
    private int HintCell => ShowHint && _words.FirstOrDefault(entry => !_foundWords.Contains(entry.Word)) is { Word: { } word } ? _starts[word] : -1;

    protected override void SetupRound()
    {
        _play++;
        _foundWords.Clear();
        _foundLines.Clear();
        _marked = [];
        _from = -1;
        (_size, var count, var longest) = Levels[Round];
        do _words = Chance.Shuffled(All.Where(entry => entry.Word.Length <= longest))[..count];
        while (!TryHide());
        Prompt = $"Find {Danish.Number(count)} ord! Træk fingeren hen over bogstaverne.";
    }

    /// <summary>Puts each word in a random free place. Words never cross. False when one of them did not fit.</summary>
    private bool TryHide()
    {
        _grid = new char[_size * _size];
        _starts.Clear();
        foreach (var (_, word) in _words)
        {
            var places = from start in Enumerable.Range(0, _grid.Length)
                         from step in new[] { 1, _size }
                         where step == 1 ? start % _size + word.Length <= _size : start / _size + word.Length <= _size
                         let cells = Enumerable.Range(0, word.Length).Select(i => start + i * step).ToArray()
                         where cells.All(cell => _grid[cell] == default)
                         select cells;
            if (Chance.Shuffled(places).FirstOrDefault() is not { } chosen) return false;
            for (var i = 0; i < chosen.Length; i++) _grid[chosen[i]] = char.ToUpperInvariant(word[i]);
            _starts[word] = chosen[0];
        }

        for (var i = 0; i < _grid.Length; i++)
            if (_grid[i] == default) _grid[i] = Danish.Alphabet[Chance.Between(0, Danish.Alphabet.Count - 1)][0];
        return true;
    }

    private DrawPoint Centre(int cell) => new(cell % _size * Cell + Cell / 2, cell / _size * Cell + Cell / 2);

    private async Task MarkAsync(DrawEvent draw)
    {
        if (Locked) return;
        var (column, row) = (int.Clamp((int)(draw.Point.X / Cell), 0, _size - 1), int.Clamp((int)(draw.Point.Y / Cell), 0, _size - 1));
        if (draw.Phase == DrawPhase.Start) _from = row * _size + column;
        if (_from < 0) return;

        // Keep to a straight line, the way the finger has moved the most.
        var (fromColumn, fromRow) = (_from % _size, _from / _size);
        if (int.Abs(column - fromColumn) >= int.Abs(row - fromRow)) row = fromRow;
        else column = fromColumn;
        var length = int.Max(int.Abs(column - fromColumn), int.Abs(row - fromRow));
        var step = int.Sign(row - fromRow) * _size + int.Sign(column - fromColumn);
        _marked = Enumerable.Range(0, length + 1).Select(i => _from + i * step).ToArray();

        if (draw.Phase != DrawPhase.End) return;
        var line = _marked;
        _marked = [];
        _from = -1;
        if (line.Length > 1) await TryWordAsync(line);
    }

    private async Task TryWordAsync(int[] line)
    {
        var text = string.Concat(line.Select(cell => _grid[cell])).ToLowerInvariant();
        var backwards = string.Concat(text.Reverse());
        var word = _words.Select(entry => entry.Word).FirstOrDefault(word => !_foundWords.Contains(word) && (word == text || word == backwards));
        if (word is null)
        {
            await WrongAsync("grid");
            return;
        }

        _foundWords.Add(word);
        _foundLines.Add(line);
        if (_foundWords.Count == _words.Length)
        {
            await CorrectAsync($"{word}! {Danish.Praise()}");
            return;
        }

        await Audio.PlayAsync(Sound.Drop);
        _ = Audio.SpeakAsync(word);
    }
}
