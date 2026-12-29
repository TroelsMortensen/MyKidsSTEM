using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.Seasons;

/// <summary>The Danish year: what belongs to spring, summer, autumn and winter?</summary>
public partial class SeasonsPage
{
    private static readonly SortBin[] Year =
    [
        new("spring", "Forår", "🌱", "linear-gradient(#e6f8c8, #9bd66b)"),
        new("summer", "Sommer", "☀️", "linear-gradient(#fff1a8, #ffc94d)"),
        new("autumn", "Efterår", "🍂", "linear-gradient(#ffd9a8, #e08a3c)"),
        new("winter", "Vinter", "❄️", "linear-gradient(#e9f6ff, #9cc9ee)")
    ];

    private readonly Deck<SortItem>[] _seasons =
    [
        Things("spring", "om foråret", ("🌷", "Tulipanerne kommer"), ("🐣", "Påskekyllingen kommer")),
        Things("summer", "om sommeren", ("🏖️", "Vi tager på stranden"), ("🍓", "Jordbærrene er modne"), ("🕶️", "Vi bruger solbriller")),
        Things("autumn", "om efteråret", ("🍁", "Bladene bliver røde"), ("🌰", "Vi samler kastanjer"), ("🎃", "Vi laver græskarmænd")),
        Things("winter", "om vinteren", ("⛄", "Vi bygger snemænd"), ("🎄", "Vi har juletræ"), ("🧤", "Vi bruger vanter"))
    ];

    private SortItem[] _things = [];
    private int _play;

    protected override string GameId => "nature/seasons";

    public override int TotalRounds => 3;

    protected override void SetupRound()
    {
        _play++;
        // One thing for each season, and one more to sort every round.
        var extras = Chance.Shuffled(_seasons).Take(Round).ToArray();
        _things = Chance.Shuffled(_seasons.SelectMany(deck => deck.Draw(extras.Contains(deck) ? 2 : 1)));
        Prompt = "Forår, sommer, efterår og vinter! Hvad hører til hvornår?";
    }

    private static Deck<SortItem> Things(string season, string when, params (string Glyph, string Line)[] things) =>
        new(things.Select(thing => new SortItem(thing.Glyph, thing.Line, season, $"{thing.Line} {when}!")));
}
