using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.BrickMissingSubtrahend;

public partial class BrickMissingSubtrahendPage
{
    private static readonly (int Min, int Max)[] Wholes = [(2, 3), (3, 4), (4, 5), (5, 7), (6, 9)];

    private int _whole;
    private int _rest;
    private int _play;

    protected override string GameId => "math/brick-missing-subtrahend";

    protected override void SetupRound()
    {
        _play++;
        var (min, max) = Wholes[Round];
        _whole = Chance.Between(min, max);
        _rest = Chance.Between(1, _whole - 1);
        Prompt = $"Der var {Danish.Number(_whole)}. Nu er der {Danish.Number(_rest)}. Hvor mange forsvandt?";
    }

    private Task AnswerAsync(int built) => built == _whole - _rest
        ? CorrectAsync($"{Danish.Number(_whole)} minus {Danish.Number(built)} er {Danish.Number(_rest)}!")
        : WrongAsync("build");
}
