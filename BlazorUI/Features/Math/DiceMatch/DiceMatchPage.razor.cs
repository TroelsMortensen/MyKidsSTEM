using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.DiceMatch;

public partial class DiceMatchPage
{
    // Highest face per die, and how many dice are thrown.
    private static readonly (int Dice, int Highest)[] Levels = [(1, 3), (1, 6), (1, 6), (2, 3), (2, 5), (2, 6)];

    private int[] _dice = [];
    private int[] _tilts = [];
    private int[] _options = [];
    private int _play;

    protected override string GameId => "math/dice-match";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        var (count, highest) = Levels[Round];
        var previous = _dice.Sum();
        do _dice = Enumerable.Range(0, count).Select(_ => Chance.Between(1, highest)).ToArray();
        while (_dice.Sum() == previous);

        _tilts = _dice.Select(_ => Chance.Between(-16, 16)).ToArray();
        var total = _dice.Sum();
        _options = Chance.Options(total, Enumerable.Range(int.Max(1, total - 2), 5).Where(n => n <= 12), Round < 2 ? 3 : 4);
        Prompt = "Hvor mange prikker er der?";
    }

    private Task PickAsync(int option) => option == _dice.Sum()
        ? CorrectAsync($"{Danish.Number(option)}! {Danish.Praise()}")
        : WrongAsync(option.ToString());
}
