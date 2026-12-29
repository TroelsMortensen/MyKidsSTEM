using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.SwapNumbers;

public partial class SwapNumbersPage
{
    private static readonly (int MaxStart, int Count)[] Levels = [(1, 3), (2, 3), (3, 4), (6, 5)];

    private string[] _numbers = [];
    private int _play;

    protected override string GameId => "math/swap-numbers";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        var (maxStart, count) = Levels[Round];
        _numbers = Enumerable.Range(Chance.Between(1, maxStart), count).Select(number => number.ToString()).ToArray();
        Prompt = "Ups! Tallene er blandet. Byt dem, så de står rigtigt!";
    }
}
