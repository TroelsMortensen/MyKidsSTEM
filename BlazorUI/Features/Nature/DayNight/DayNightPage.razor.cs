using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.DayNight;

public partial class DayNightPage
{
    private static readonly SortBin[] Skies =
    [
        new("day", "Dag", "☀️", "linear-gradient(#8fd8ff, #d6f3ff 70%, #9fe082 70%)"),
        new("night", "Nat", "🌙", "linear-gradient(#2a2f6b, #565fae 70%, #35584a 70%)")
    ];

    private readonly Deck<SortItem> _day = Awake("day", "om dagen",
        ("🐝", "Bien"), ("🐔", "Hønen"), ("🦋", "Sommerfuglen"), ("🐿️", "Egernet"), ("🐵", "Aben"));

    private readonly Deck<SortItem> _night = Awake("night", "om natten",
        ("🦉", "Uglen"), ("🦇", "Flagermusen"), ("🦔", "Pindsvinet"), ("🦝", "Vaskebjørnen"), ("🦡", "Grævlingen"));

    private SortItem[] _animals = [];
    private int _play;

    protected override string GameId => "nature/day-night";

    public override int TotalRounds => 3;

    protected override void SetupRound()
    {
        _play++;
        var each = Round == 0 ? 1 : 2;
        _animals = Chance.Shuffled(_day.Draw(each).Concat(_night.Draw(each)));
        Prompt = "Hvem er vågen om dagen, og hvem er vågen om natten?";
    }

    private static Deck<SortItem> Awake(string sky, string when, params (string Glyph, string Name)[] animals) =>
        new(animals.Select(animal => new SortItem(animal.Glyph, animal.Name, sky, $"{animal.Name} er vågen {when}!")));
}
