using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Shapes.SortColours;

public partial class SortColoursPage
{
    private sealed record Colour(SortBin Basket, Deck<SortItem> Things);

    private readonly Colour[] _colours =
    [
        Of("red", "Rød", "linear-gradient(#ff9d95, #ea3d3d)", ("🍎", "æble"), ("🍓", "jordbær"), ("🌹", "rose"), ("🍒", "kirsebær")),
        Of("yellow", "Gul", "linear-gradient(#fff2a0, #f7c81e)", ("🍌", "banan"), ("🍋", "citron"), ("🐥", "kylling"), ("🧀", "ost")),
        Of("green", "Grøn", "linear-gradient(#c3f0a6, #3fae49)", ("🐸", "frø"), ("🥦", "broccoli"), ("🥒", "agurk"), ("🍀", "kløver")),
        Of("blue", "Blå", "linear-gradient(#b5dcff, #2e7ee0)", ("🐳", "hval"), ("👖", "bukser"), ("💧", "dråbe"), ("🧢", "kasket"))
    ];

    private SortBin[] _baskets = [];
    private SortItem[] _things = [];
    private int _play;

    protected override string GameId => "shapes/sort-colours";

    public override int TotalRounds => 3;

    protected override void SetupRound()
    {
        _play++;
        var chosen = Chance.Shuffled(_colours).Take(Round == 0 ? 2 : 3).ToArray();
        _baskets = chosen.Select(colour => colour.Basket).ToArray();
        _things = Chance.Shuffled(chosen.SelectMany(colour => colour.Things.Draw(2)));
        Prompt = "Læg tingene i kurven med samme farve!";
    }

    private static Colour Of(string id, string name, string background, params (string Glyph, string Name)[] things) =>
        new(new SortBin(id, name, "🧺", background),
            new Deck<SortItem>(things.Select(thing => new SortItem(thing.Glyph, thing.Name, id, $"{name}!"))));
}
