using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.NumberPairs;

/// <summary>A memory game where a number belongs with a card that shows that many things.</summary>
public partial class NumberPairsPage
{
    // Pairs, and the highest number.
    private static readonly (int Pairs, int Highest)[] Levels = [(3, 4), (4, 6), (5, 8), (6, 10)];

    private readonly Deck<string> _things = new(["🍎", "🐞", "⭐", "🐟", "🍓", "🎈"]);
    private PairCard[] _cards = [];
    private int _play;

    protected override string GameId => "math/number-pairs";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        var (pairs, highest) = Levels[Round];
        var thing = _things.Draw();
        _cards = Chance.Shuffled(Chance.Shuffled(Enumerable.Range(1, highest)).Take(pairs).SelectMany(number => new[]
        {
            new PairCard(number.ToString(), number.ToString(), Danish.Number(number)),
            new PairCard(number.ToString(), string.Concat(Enumerable.Repeat(thing, number)), Class: "many")
        }));
        Prompt = "Find tallet og det kort, der har lige så mange ting!";
    }
}
