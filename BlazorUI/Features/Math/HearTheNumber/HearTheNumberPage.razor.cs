using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.HearTheNumber;

public partial class HearTheNumberPage
{
    private static readonly (int Max, int Options)[] Levels = [(5, 3), (5, 3), (10, 4), (10, 4), (10, 6), (10, 6)];

    private string[] _options = [];
    private string _answer = "";
    private int _play;

    protected override string GameId => "math/hear-the-number";

    public override int TotalRounds => Levels.Length;

    protected override TimeSpan? RepeatPromptEvery => TimeSpan.FromSeconds(3);

    protected override void SetupRound()
    {
        _play++;
        var (max, count) = Levels[Round];
        var pool = Enumerable.Range(0, max + 1).Select(number => number.ToString()).ToArray();
        _answer = pool.Where(number => number != _answer).ElementAt(Random.Shared.Next(pool.Contains(_answer) ? max : max + 1));
        _options = Chance.Options(_answer, pool, count);
        Prompt = Danish.Number(int.Parse(_answer));
    }
}
