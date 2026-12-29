using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.AnimalHomes;

public partial class AnimalHomesPage
{
    private static readonly SortBin[] Homes =
    [
        new("sea", "Havet", "🌊", "linear-gradient(#a9e4ff, #2f8fe0)"),
        new("farm", "Bondegården", "🚜", "linear-gradient(#ffeeb0, #e6b04a)"),
        new("forest", "Skoven", "🌲", "linear-gradient(#c9f0b2, #3f9a4b)")
    ];

    private readonly Deck<SortItem> _sea = Residents("sea", "i havet",
        ("🐟", "Fisken"), ("🐙", "Blæksprutten"), ("🐳", "Hvalen"), ("🦀", "Krabben"), ("🦈", "Hajen"), ("🐬", "Delfinen"));

    private readonly Deck<SortItem> _farm = Residents("farm", "på bondegården",
        ("🐮", "Koen"), ("🐷", "Grisen"), ("🐔", "Hønen"), ("🐴", "Hesten"), ("🐑", "Fåret"));

    private readonly Deck<SortItem> _forest = Residents("forest", "i skoven",
        ("🦊", "Ræven"), ("🐻", "Bjørnen"), ("🦌", "Hjorten"), ("🦉", "Uglen"), ("🦔", "Pindsvinet"), ("🐿️", "Egernet"));

    private SortItem[] _animals = [];
    private int _play;

    protected override string GameId => "nature/animal-homes";

    public override int TotalRounds => 3;

    protected override void SetupRound()
    {
        _play++;
        // Every home gets at least one visitor; later rounds add extras.
        var extras = Chance.Shuffled(new[] { _sea, _farm, _forest }).Take(Round).ToArray();
        _animals = Chance.Shuffled(new[] { _sea, _farm, _forest }.SelectMany(deck => deck.Draw(extras.Contains(deck) ? 2 : 1)));
        Prompt = "Hvor bor dyrene? Hjælp dem hjem!";
    }

    private static Deck<SortItem> Residents(string home, string where, params (string Glyph, string Name)[] animals) =>
        new(animals.Select(animal => new SortItem(animal.Glyph, animal.Name, home, $"{animal.Name} bor {where}!")));
}
