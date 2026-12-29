using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.OrderNumbers;

public partial class OrderNumbersPage
{
    private static readonly (int MaxStart, int Count)[] Levels = [(1, 3), (1, 4), (3, 5), (5, 6)];

    private string[] _numbers = [];
    private int _play;

    protected override string GameId => "math/order-numbers";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        var (maxStart, count) = Levels[Round];
        _numbers = Enumerable.Range(Chance.Between(1, maxStart), count).Select(number => number.ToString()).ToArray();
        Prompt = "Sæt tallene på plads!";
    }
}
