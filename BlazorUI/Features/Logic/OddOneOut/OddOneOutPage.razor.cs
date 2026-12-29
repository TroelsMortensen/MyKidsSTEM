using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.OddOneOut;

public partial class OddOneOutPage
{
    /// <param name="Reason">Said about the three that belong together.</param>
    private sealed record Puzzle(string Reason, string[] Same, string[] Odd);

    private static readonly string[] Animals = ["🐶", "🐱", "🐮", "🐷", "🐸", "🦁", "🐘"];
    private static readonly string[] Food = ["🍎", "🍌", "🍓", "🍕", "🧀", "🥕"];
    private static readonly string[] Vehicles = ["🚗", "🚂", "🚌", "🚜", "🚲", "🚒"];
    private static readonly string[] Clothes = ["👕", "👖", "🧦", "👟", "🧢"];

    private readonly Deck<Puzzle> _easy = new(
    [
        new("De andre er dyr!", Animals, [.. Food, .. Vehicles]),
        new("De andre er mad!", Food, [.. Vehicles, .. Clothes, .. Animals]),
        new("De andre kan køre!", Vehicles, [.. Food, .. Animals]),
        new("De andre er tøj!", Clothes, [.. Vehicles, .. Food])
    ]);

    // Here the odd one is nearly the same kind of thing.
    private readonly Deck<Puzzle> _hard = new(
    [
        new("De andre bor i vandet!", ["🐟", "🐙", "🐳", "🦈"], ["🐮", "🐱", "🐵"]),
        new("De andre kan flyve!", ["🦋", "🐝", "🦉", "🦇"], ["🐷", "🐘", "🐶"]),
        new("De andre er frugt!", ["🍎", "🍌", "🍐", "🍓", "🍇"], ["🍕", "🧀", "🍔"]),
        new("De andre flyver!", ["✈️", "🚁", "🚀"], ["🚗", "🚂", "🚜"]),
        new("De andre spiller musik!", ["🎸", "🎺", "🥁", "🎻"], ["🔨", "⚽", "📖"])
    ]);

    private string[] _items = [];
    private string _odd = "";
    private string _reason = "";
    private int _play;

    protected override string GameId => "logic/odd-one-out";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        _play++;
        var puzzle = (Round < 3 ? _easy : _hard).Draw();
        _reason = puzzle.Reason;
        _odd = puzzle.Odd[Chance.Between(0, puzzle.Odd.Length - 1)];
        _items = Chance.Shuffled(Chance.Shuffled(puzzle.Same).Take(3).Append(_odd));
        Prompt = "Hvem passer ikke sammen med de andre?";
    }

    private Task PickAsync(string item) => item == _odd ? CorrectAsync($"Ja! {_reason}") : WrongAsync(item);
}
