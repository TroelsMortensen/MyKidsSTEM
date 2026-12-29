using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.Patterns;

public partial class PatternsPage
{
    // The repeating unit and how many beads are shown before the missing one.
    private static readonly (string Unit, int Shown)[] Levels = [("AB", 5), ("AB", 4), ("AAB", 5), ("ABC", 5), ("ABB", 7)];

    private static readonly string[][] Families =
    [
        ["🔴", "🔵", "🟡", "🟢"], ["🍎", "🍌", "🍇", "🍓"], ["🐸", "🐷", "🐥", "🐭"],
        ["🌞", "🌙", "⭐", "☁️"], ["🚗", "🚀", "⛵", "🚂"], ["💜", "💚", "🧡", "💙"]
    ];

    private readonly Deck<string[]> _families = new(Families);
    private string[] _sequence = [];
    private bool[] _group = [];
    private string[] _options = [];
    private string _answer = "";
    private int _play;

    protected override string GameId => "logic/patterns";

    protected override void SetupRound()
    {
        _play++;
        var (unit, shown) = Levels[Round];
        var beads = Chance.Shuffled(_families.Draw());
        string BeadAt(int position) => beads[unit[position % unit.Length] - 'A'];

        _sequence = Enumerable.Range(0, shown).Select(BeadAt).ToArray();
        // The hint marks every other repeat, so the building block becomes visible.
        _group = Enumerable.Range(0, shown).Select(position => position / unit.Length % 2 == 0).ToArray();
        _answer = BeadAt(shown);
        _options = Chance.Shuffled(beads.Take(3));
        Prompt = "Hvad kommer nu?";
    }

    private Task PickAsync(string option) => option == _answer ? CorrectAsync() : WrongAsync(option);
}
