using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.BrickMissingAddend;

public partial class BrickMissingAddendPage
{
    private static readonly (int Min, int Max)[] Sums = [(2, 3), (3, 4), (4, 5), (5, 7), (6, 9)];

    private int _known;
    private int _sum;
    private int _play;

    protected override string GameId => "math/brick-missing-addend";

    protected override void SetupRound()
    {
        _play++;
        var (min, max) = Sums[Round];
        _sum = Chance.Between(min, max);
        _known = Chance.Between(1, _sum - 1);
        Prompt = $"Der er {Danish.Number(_known)}. Hvor mange mangler, før der er {Danish.Number(_sum)}?";
    }

    private Task AnswerAsync(int built) => built == _sum - _known
        ? CorrectAsync($"{Danish.Number(_known)} plus {Danish.Number(built)} er {Danish.Number(_sum)}!")
        : WrongAsync("build");
}
