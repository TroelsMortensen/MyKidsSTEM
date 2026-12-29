using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.PizzaSlices;

/// <summary>A first look at halves, thirds and quarters: one slice each, and all of them the same size.</summary>
public partial class PizzaSlicesPage
{
    // The first pizza is the fair one. The others have unequal slices or the wrong number of them.
    private static readonly int[][][] Levels =
    [
        [[180, 180], [90, 270]],
        [[180, 180], [110, 250], [120, 120, 120]],
        [[120, 120, 120], [60, 90, 210], [180, 180]],
        [[90, 90, 90, 90], [40, 140, 50, 130], [120, 120, 120]],
        [[120, 120, 120], [70, 200, 90], [90, 90, 90, 90]]
    ];

    private readonly Deck<string> _faces = new(["🐻", "🐰", "🐱", "🐶", "🐼", "🦊", "🐵", "🐸"]);
    private string[] _friends = [];
    private int[][] _pizzas = [];
    private int[] _turns = [];
    private int _play;

    protected override string GameId => "math/pizza-slices";

    protected override void SetupRound()
    {
        _play++;
        var level = Levels[Round];
        _friends = _faces.Draw(level[0].Length);
        _pizzas = Chance.Shuffled(level);
        _turns = _pizzas.Select(_ => Chance.Between(0, 11) * 30).ToArray();
        Prompt = $"De {Danish.Number(_friends.Length)} venner skal have et stykke pizza hver, og stykkerne skal være lige store! Hvilken pizza passer?";
    }

    private bool IsFair(int[] pizza) => pizza.Length == _friends.Length && pizza.Distinct().Count() == 1;

    private Task PickAsync(int[] pizza, string key) => IsFair(pizza)
        ? CorrectAsync("Ja! Alle får lige meget!")
        : WrongAsync(key);
}
