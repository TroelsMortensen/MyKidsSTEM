using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.LetterGrid;

/// <summary>
/// Hear a letter and find it among many. The letter is never shown, unlike in Bogstavjagt.
/// Only fonts with ordinary letter shapes are used, so the child meets variation and not decoration.
/// </summary>
public partial class LetterGridPage
{
    private const int Calls = 3; // letters to find in each grid

    // Round, handwritten, with serifs, and typewriter. The display fonts in app.css are left out on purpose.
    private static readonly int[] PlainFonts = [0, 1, 3, 5];

    // Hard to tell apart by ear or by eye, so only one of each group is in a grid.
    private static readonly string[] Alike = ["BP", "DT", "MN", "OQ", "VW", "IJ"];

    private static readonly (int Letters, int Columns, bool Lower)[] Levels = [(8, 4, false), (12, 4, false), (15, 5, false), (12, 4, true), (18, 6, false)];

    private readonly HashSet<string> _found = [];
    private Dictionary<string, int> _fonts = [];
    private string[] _letters = [];
    private string[] _calls = [];
    private int _columns = 1;
    private int _misses;
    private bool _lower;
    private int _play;

    protected override string GameId => "letters/letter-grid";

    public override int TotalRounds => Levels.Length;

    private string Wanted => _calls[int.Min(_found.Count, Calls - 1)];

    protected override void SetupRound()
    {
        _play++;
        _misses = 0;
        _found.Clear();
        (var count, _columns, _lower) = Levels[Round];
        var left = Alike.Select(group => group[Chance.Between(0, 1)].ToString());
        _letters = Chance.Shuffled(Danish.Alphabet.Except(left))[..count];
        _fonts = _letters.ToDictionary(letter => letter, _ => PlainFonts[Chance.Between(0, PlainFonts.Length - 1)]);
        _calls = Chance.Shuffled(_letters)[..Calls];
        Prompt = Call;
    }

    private string Call => $"Find bogstavet {Danish.Letter(Wanted)}!";

    private async Task PickAsync(string letter)
    {
        if (Locked || _found.Contains(letter)) return;
        if (letter != Wanted)
        {
            _misses++;
            await WrongAsync(letter);
            return;
        }

        _misses = 0;
        _found.Add(letter);
        if (_found.Count == Calls)
        {
            await CorrectAsync();
            return;
        }

        Prompt = Call;
        await Audio.PlayAsync(Sound.Drop);
        _ = SayPromptAsync();
    }
}
