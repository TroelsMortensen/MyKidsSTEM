using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.TreasureMap;

/// <summary>Two clues give one square: pictures along the edges first, then letters and numbers.</summary>
public partial class TreasureMapPage
{
    /// <param name="Spoken">Danish, as it is said in the clue.</param>
    private sealed record Head(string Sign, string Spoken);

    private const int PictureRounds = 3;

    private static readonly int[] Sizes = [2, 3, 4, 3, 4];

    private readonly Deck<Head> _animals = new(
        [new("🐸", "frøen"), new("🐷", "grisen"), new("🐱", "katten"), new("🐘", "elefanten"), new("🐥", "kyllingen")]);

    private readonly Deck<Head> _fruits = new(
        [new("🍎", "æblet"), new("🍌", "bananen"), new("🍓", "jordbærret"), new("🍇", "vindruerne"), new("🍐", "pæren")]);

    private readonly HashSet<(int Row, int Column)> _dug = [];
    private Head[] _columns = [];
    private Head[] _rows = [];
    private (int Row, int Column) _treasure;
    private int _play;

    protected override string GameId => "logic/treasure-map";

    protected override void SetupRound()
    {
        _play++;
        _dug.Clear();
        var size = Sizes[Round];
        _treasure = (Chance.Between(0, size - 1), Chance.Between(0, size - 1));
        if (Round < PictureRounds)
        {
            _columns = _animals.Draw(size);
            _rows = _fruits.Draw(size);
            Prompt = $"Find skatten! Den ligger under {_columns[_treasure.Column].Spoken}, ud for {_rows[_treasure.Row].Spoken}.";
        }
        else
        {
            _columns = Danish.Alphabet.Take(size).Select(letter => new Head(letter, Danish.Letter(letter))).ToArray();
            _rows = Enumerable.Range(1, size).Select(number => new Head(number.ToString(), Danish.Number(number))).ToArray();
            Prompt = $"Find skatten! Den ligger på {_columns[_treasure.Column].Spoken}, {_rows[_treasure.Row].Spoken}.";
        }
    }

    private static string Key((int Row, int Column) place) => $"{place.Row}-{place.Column}";

    private Task DigAsync((int Row, int Column) place)
    {
        if (Locked || _dug.Contains(place)) return Task.CompletedTask;
        if (place == _treasure) return CorrectAsync("Hurra! Du fandt skatten!");
        _dug.Add(place);
        return WrongAsync(Key(place));
    }
}
