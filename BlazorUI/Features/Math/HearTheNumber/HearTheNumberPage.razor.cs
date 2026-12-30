using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.HearTheNumber;

public partial class HearTheNumberPage
{
    private const int OptionCount = 10;

    // The highest number that is asked for. The options always go up to ten.
    private static readonly int[] Levels = [5, 5, 10, 10, 10, 10];

    private static readonly string[] Numbers = Enumerable.Range(0, 11).Select(number => number.ToString()).ToArray();

    private string[] _options = [];
    private string _answer = "";
    private int _play;

    protected override string GameId => "math/hear-the-number";

    public override int TotalRounds => Levels.Length;

    protected override TimeSpan? RepeatPromptEvery => TimeSpan.FromSeconds(3);

    protected override void SetupRound()
    {
        _play++;
        _answer = Chance.Shuffled(Numbers.Take(Levels[Round] + 1)).First(number => number != _answer);
        _options = Chance.Options(_answer, Numbers, OptionCount);
        Prompt = Danish.Number(int.Parse(_answer));
    }
}
