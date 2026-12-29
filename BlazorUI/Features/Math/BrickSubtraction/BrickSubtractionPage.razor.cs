using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.BrickSubtraction;

public partial class BrickSubtractionPage
{
    private static readonly (int Min, int Max)[] Wholes = [(2, 3), (3, 4), (4, 5), (5, 7), (6, 9)];

    private int _whole;
    private int _taken;
    private int _play;

    protected override string GameId => "math/brick-subtraction";

    protected override void SetupRound()
    {
        _play++;
        var (min, max) = Wholes[Round];
        _whole = Chance.Between(min, max);
        _taken = Chance.Between(1, _whole - 1);
        Prompt = $"Hvad er {Danish.Number(_whole)} minus {Danish.Number(_taken)}? Byg tårnet!";
    }

    private Task AnswerAsync(int built) => built == _whole - _taken
        ? CorrectAsync($"{Danish.Number(_whole)} minus {Danish.Number(_taken)} er {Danish.Number(built)}!")
        : WrongAsync("build");
}
