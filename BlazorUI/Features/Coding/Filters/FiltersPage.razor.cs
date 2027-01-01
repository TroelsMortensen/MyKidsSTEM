using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.Filters;

/// <summary>Gates in a row, each letting only some toys through. Which ones pass them all? This AND that, later also NOT.</summary>
public partial class FiltersPage
{
    // Toys on the floor, gates, and whether the last gate says "not".
    private static readonly (int Toys, int Gates, bool Not)[] Levels = [(6, 1, false), (6, 2, false), (8, 2, false), (6, 1, true), (8, 2, true)];

    private readonly HashSet<Toy> _picked = [];
    private ToyRule[] _rules = [];
    private Toy[] _toys = [];
    private int _play;

    protected override string GameId => "coding/filters";

    public override int TotalRounds => Levels.Length;

    private bool Passes(Toy toy) => _rules.All(rule => rule.Fits(toy));

    protected override void SetupRound()
    {
        _play++;
        _picked.Clear();
        var (count, gates, not) = Levels[Round];

        // One colour and one shape or size, so that the gates never contradict each other.
        var colour = Chance.Shuffled(ToyRule.All.Where(rule => rule.IsColour))[0];
        var other = Chance.Shuffled(ToyRule.All.Where(rule => !rule.IsColour))[0];
        _rules = gates == 1 ? [Chance.Between(0, 1) == 0 ? colour : other] : [colour, other];
        if (not) _rules[^1] = _rules[^1] with { Not = true };

        var passing = Chance.Between(2, 3);
        // Toys that pass some of the gates are the interesting ones to keep out.
        var stopped = Toy.All.Where(toy => !Passes(toy)).OrderByDescending(toy => _rules.Count(rule => rule.Fits(toy)) + Random.Shared.NextDouble() * 1.5);
        _toys = Chance.Shuffled(Chance.Shuffled(Toy.All.Where(Passes)).Take(passing).Concat(stopped.Take(count - passing)));

        Prompt = gates == 1
            ? $"Porten lukker kun dem ind, der er {_rules[0].Name}. Hvem kommer igennem?"
            : $"Man skal være {_rules[0].Name} og {_rules[1].Name} for at komme gennem begge porte. Hvem kommer igennem?";
    }

    private async Task ToggleAsync(Toy toy)
    {
        if (Locked) return;
        if (!_picked.Remove(toy)) _picked.Add(toy);
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync() => _toys.All(toy => _picked.Contains(toy) == Passes(toy)) ? CorrectAsync() : WrongAsync("gates");
}
