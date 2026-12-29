using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.Recycling;

/// <summary>Sort rubbish the way Danish homes do. The bins have about the colours of the Danish waste labels.</summary>
public partial class RecyclingPage
{
    private static readonly SortBin[] Bins =
    [
        new("food", "Madaffald", "🍽️", "linear-gradient(#b9e59b, #4f9e3f)"),
        new("paper", "Papir", "📰", "linear-gradient(#b3d8ff, #3f7fd0)"),
        new("metal", "Metal", "🥫", "linear-gradient(#e2e6ec, #8d97a6)")
    ];

    private readonly Deck<SortItem> _food = Rubbish("food", "madaffald",
        ("🍌", "Bananen"), ("🍎", "Æblet"), ("🥚", "Æggeskallen"), ("🍞", "Brødet"), ("🥕", "Guleroden"));

    private readonly Deck<SortItem> _paper = Rubbish("paper", "papir",
        ("✉️", "Brevet"), ("📄", "Papiret"), ("🎫", "Billetten"), ("📅", "Kalenderen"));

    private readonly Deck<SortItem> _metal = Rubbish("metal", "metal",
        ("🔩", "Skruen"), ("🥄", "Skeen"), ("🔑", "Nøglen"), ("📎", "Clipsen"));

    private SortItem[] _rubbish = [];
    private int _play;

    protected override string GameId => "nature/recycling";

    public override int TotalRounds => 3;

    protected override void SetupRound()
    {
        _play++;
        // One of each, then one extra, then two of each.
        Deck<SortItem>[] decks = [_food, _paper, _metal];
        var extras = Chance.Shuffled(decks).Take(Round == 2 ? 3 : Round).ToArray();
        _rubbish = Chance.Shuffled(decks.SelectMany(deck => deck.Draw(extras.Contains(deck) ? 2 : 1)));
        Prompt = "Hjælp med at sortere skraldet! Hvad er mad, hvad er papir, og hvad er metal?";
    }

    private static Deck<SortItem> Rubbish(string bin, string kind, params (string Glyph, string Name)[] things) =>
        new(things.Select(thing => new SortItem(thing.Glyph, thing.Name, bin, $"{thing.Name} er {kind}!")));
}
