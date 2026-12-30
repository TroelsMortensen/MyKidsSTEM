using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.Opposites;

/// <summary>Hear a word and find the picture of its opposite.</summary>
public partial class OppositesPage
{
    /// <param name="Small">Drawn small, because that is what the picture is about.</param>
    private sealed record Side(string Glyph, string Word, bool Small = false);

    /// <param name="Unlike">
    /// Pairs whose pictures may be offered as wrong answers. Others could be right as well: a baby is also small.
    /// </param>
    private sealed record Pair(string Id, Side First, Side Second, params string[] Unlike);

    private static readonly Pair[] Pairs =
    [
        new("size", new("🐘", "stor"), new("🐘", "lille", Small: true), "heat", "mood", "way", "noise", "light"),
        new("heat", new("🔥", "varm"), new("❄️", "kold"), "size", "speed", "mood", "age", "way", "noise"),
        new("speed", new("🚀", "hurtig"), new("🐌", "langsom"), "heat", "mood", "noise", "light"),
        new("mood", new("😀", "glad"), new("😢", "ked af det"), "size", "heat", "speed", "way", "light"),
        new("age", new("👶", "ung"), new("👵", "gammel"), "heat", "way", "light"),
        new("way", new("⬆️", "op"), new("⬇️", "ned"), "size", "heat", "mood", "age", "noise"),
        new("noise", new("📢", "høj"), new("🤫", "stille"), "heat", "speed", "way", "light"),
        new("light", new("☀️", "dag"), new("🌙", "nat"), "size", "speed", "mood", "age", "way")
    ];

    private readonly Deck<Pair> _pairs = new(Pairs);
    private Side _word = Pairs[0].First;
    private Side _answer = Pairs[0].Second;
    private Side[] _options = [];
    private int _play;

    protected override string GameId => "letters/opposites";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        _play++;
        var pair = _pairs.Draw();
        (_word, _answer) = Chance.Between(0, 1) == 0 ? (pair.First, pair.Second) : (pair.Second, pair.First);
        // One side of each other pair, so that no two options belong together.
        var others = Pairs.Where(other => pair.Unlike.Contains(other.Id))
            .Select(other => Chance.Between(0, 1) == 0 ? other.First : other.Second);
        _options = Chance.Options(_answer, others, Round < 2 ? 2 : Round < 4 ? 3 : 4);
        Prompt = $"{char.ToUpperInvariant(_word.Word[0])}{_word.Word[1..]}! Hvad er det modsatte af {_word.Word}?";
    }

    private Task PickAsync(Side option) => option == _answer
        ? CorrectAsync($"Ja! {_word.Word} og {_answer.Word}!")
        : WrongAsync(option.Word);
}
