using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.LetterHunt;

/// <summary>Find every copy of one letter, in all sorts of fonts and later in both cases.</summary>
public partial class LetterHuntPage
{
    private sealed record Letter(string Shown, int Font, int Turn, bool IsAnswer)
    {
        public bool Found { get; set; }
    }

    // Letters on the field, how many of them to find, columns, and whether lower case is mixed in.
    private static readonly (int Total, int Answers, int Columns, bool MixCase)[] Levels =
        [(6, 2, 3, false), (8, 3, 4, false), (12, 4, 4, false), (12, 4, 4, true), (15, 5, 5, true)];

    // Cannot be told apart in some of the fonts (a lower-case l is a capital I), so never on the same field.
    private static readonly string[] LookAlikes = ["IL", "OQ"];

    private readonly Deck<string> _deck = new(Danish.Alphabet);
    private Letter[] _letters = [];
    private string _answer = "";
    private int _count;
    private int _columns;
    private int _play;

    protected override string GameId => "letters/letter-hunt";

    public override int TotalRounds => Levels.Length;

    private int Found => _letters.Count(letter => letter.Found);

    protected override void SetupRound()
    {
        _play++;
        (var total, _count, _columns, var mixCase) = Levels[Round];
        _answer = _deck.Draw();

        var others = new Deck<string>(Danish.Alphabet.Where(letter =>
            letter != _answer && !LookAlikes.Any(group => group.Contains(letter) && group.Contains(_answer))));
        _letters = Chance.Shuffled(Enumerable.Repeat(_answer, _count).Concat(others.Draw(total - _count)))
            .Select(letter => new Letter(
                mixCase && Chance.Between(0, 1) == 1 ? letter.ToLowerInvariant() : letter,
                Chance.NextFont(), Chance.Between(-12, 12), letter == _answer))
            .ToArray();
        Prompt = $"Find bogstavet {Danish.Letter(_answer)}! Der er {Danish.Number(_count)}.";
    }

    private async Task PickAsync(int index)
    {
        var letter = _letters[index];
        if (Locked || letter.Found) return;
        if (!letter.IsAnswer)
        {
            await WrongAsync(index.ToString());
            return;
        }

        letter.Found = true;
        if (Found == _count)
        {
            await CorrectAsync();
            return;
        }

        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync(Danish.Letter(_answer));
    }
}
