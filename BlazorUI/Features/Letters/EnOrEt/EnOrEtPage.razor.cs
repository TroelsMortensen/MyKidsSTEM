using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.EnOrEt;

/// <summary>The two Danish genders: "en kat", but "et hus".</summary>
public partial class EnOrEtPage
{
    private static readonly SortBin[] Boxes =
    [
        new("en", "en", "en", "linear-gradient(#b3d8ff, #5a9be6)"),
        new("et", "et", "et", "linear-gradient(#ffc9c9, #f07a7a)")
    ];

    private readonly Deck<SortItem> _en = Things("en",
        ("🐱", "kat"), ("🚗", "bil"), ("⚽", "bold"), ("🍌", "banan"), ("🐶", "hund"), ("🐟", "fisk"), ("🐷", "gris"),
        ("🍦", "is"), ("🎩", "hat"));

    private readonly Deck<SortItem> _et = Things("et",
        ("🏠", "hus"), ("🍎", "æble"), ("🌳", "træ"), ("🚂", "tog"), ("🥚", "æg"), ("❤️", "hjerte"), ("🐑", "får"),
        ("🍓", "jordbær"));

    private SortItem[] _things = [];
    private int _play;

    protected override string GameId => "letters/en-or-et";

    public override int TotalRounds => 3;

    protected override void SetupRound()
    {
        _play++;
        // One of each, then three and four things that are not always split evenly.
        var extra = Chance.Between(0, Round);
        _things = Chance.Shuffled(_en.Draw(1 + extra).Concat(_et.Draw(1 + Round - extra)));
        Prompt = "Hedder det en, eller hedder det et? Læg tingene det rigtige sted!";
    }

    private static Deck<SortItem> Things(string article, params (string Glyph, string Name)[] things) =>
        new(things.Select(thing => new SortItem(thing.Glyph, thing.Name, article, $"{article} {thing.Name}!")));
}
