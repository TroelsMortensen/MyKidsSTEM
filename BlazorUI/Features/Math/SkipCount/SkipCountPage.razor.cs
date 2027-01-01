using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.SkipCount;

/// <summary>Hop along chalk squares that skip by 2, then 5, then 10. Tap the missing number.</summary>
public partial class SkipCountPage
{
    private static readonly int[] Steps = [2, 2, 5, 5, 10];

    private int[] _shown = [];
    private int _missing;
    private int _answer;
    private int[] _options = [];

    protected override string GameId => "math/skip-count";

    public override int TotalRounds => Steps.Length;

    protected override void SetupRound()
    {
        var step = Steps[Round];
        var start = step == 10 ? 0 : Chance.Between(0, 2) * step;
        var numbers = Enumerable.Range(0, 5).Select(i => start + i * step).ToArray();
        _missing = Chance.Between(1, 3);
        _answer = numbers[_missing];
        _shown = numbers;
        _options = Chance.TenNumbers(_answer, step == 10 ? 40 : 20);
        Prompt = $"Hop med {Danish.Number(step)} ad gangen. Hvilket tal mangler?";
    }

    private Task PickAsync(int number) => number == _answer
        ? CorrectAsync($"Ja! Der skal stå {Danish.Number(_answer)}!")
        : WrongAsync(number.ToString());
}
