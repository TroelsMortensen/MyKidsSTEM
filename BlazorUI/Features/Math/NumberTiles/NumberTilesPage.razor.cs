namespace BlazorUI.Features.Math.NumberTiles;

public partial class NumberTilesPage
{
    private string[] _numbers = [];
    private int _play;

    protected override string GameId => "math/number-tiles";

    public override int TotalRounds => 2;

    protected override void SetupRound()
    {
        _play++;
        var (start, count) = Round == 0 ? (0, 11) : (11, 10);
        _numbers = Enumerable.Range(start, count).Select(number => number.ToString()).ToArray();
        Prompt = "Tryk på tallene!";
    }
}
