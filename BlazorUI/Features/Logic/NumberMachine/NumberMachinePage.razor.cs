using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.NumberMachine;

/// <summary>The machine always does the same to a number. See it happen twice, then guess the third.</summary>
public partial class NumberMachinePage
{
    private const int Highest = 12;

    /// <param name="Sign">What the machine does, shown as a hint.</param>
    private sealed record Rule(string Sign, Func<int, int> Apply, int From, int To);

    private static readonly Rule[] Rules =
    [
        new("+1", number => number + 1, 1, 8),
        new("−1", number => number - 1, 2, 9),
        new("+2", number => number + 2, 1, 8),
        new("×2", number => number * 2, 1, 5),
        new("+3", number => number + 3, 1, 8),
        new("−2", number => number - 2, 3, 10)
    ];

    private Rule _rule = Rules[0];
    private int[] _inputs = [];
    private int[] _options = [];
    private int _play;

    protected override string GameId => "logic/number-machine";

    private int Answer => _rule.Apply(_inputs[^1]);

    protected override void SetupRound()
    {
        _play++;
        _rule = Rules[Round < 4 ? Round : Chance.Between(4, 5)];
        var numbers = Chance.Shuffled(Enumerable.Range(_rule.From, _rule.To - _rule.From + 1)).Take(3).ToArray();
        _inputs = [.. numbers.Take(2).Order(), numbers[2]];

        // What the other machines would make of the number, and the number itself.
        var near = Rules.Where(rule => rule != _rule).Select(rule => rule.Apply(_inputs[^1])).Append(_inputs[^1])
            .Where(number => number is >= 1 and <= Highest && number != Answer).Distinct();
        _options = Chance.Options(Answer, near, Round < 2 ? 3 : 4);

        string Example(int input) => $"{Danish.Number(input)} bliver til {Danish.Number(_rule.Apply(input))}.";
        Prompt = $"{Example(_inputs[0])} {Example(_inputs[1])} Hvad bliver {Danish.Number(_inputs[^1])} til?";
        Prompt = char.ToUpperInvariant(Prompt[0]) + Prompt[1..];
    }

    private Task PickAsync(int option) => option == Answer
        ? CorrectAsync($"Ja! {Danish.Number(_inputs[^1])} bliver til {Danish.Number(Answer)}!")
        : WrongAsync(option.ToString());
}
