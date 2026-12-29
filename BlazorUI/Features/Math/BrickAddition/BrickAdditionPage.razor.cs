using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.BrickAddition;

public partial class BrickAdditionPage
{
    private static readonly (int Min, int Max)[] Sums = [(2, 3), (3, 4), (4, 5), (5, 7), (6, 10)];

    private int _left;
    private int _right;
    private int _play;

    protected override string GameId => "math/brick-addition";

    protected override void SetupRound()
    {
        _play++;
        var (min, max) = Sums[Round];
        var sum = Chance.Between(min, max);
        _left = Chance.Between(1, sum - 1);
        _right = sum - _left;
        Prompt = $"Hvad er {Danish.Number(_left)} plus {Danish.Number(_right)}? Byg tårnet!";
    }

    private Task AnswerAsync(int built) => built == _left + _right
        ? CorrectAsync($"{Danish.Number(_left)} plus {Danish.Number(_right)} er {Danish.Number(built)}!")
        : WrongAsync("build");
}
