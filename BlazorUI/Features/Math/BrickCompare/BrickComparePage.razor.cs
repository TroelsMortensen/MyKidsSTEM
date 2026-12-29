using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.BrickCompare;

public partial class BrickComparePage
{
    private int _left;
    private int _right;
    private int _equalRound;
    private int _play;

    protected override string GameId => "math/brick-compare";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        _play++;
        // Exactly one round per game is a tie, never the first, so "=" is worth remembering.
        if (Round == 0) _equalRound = Chance.Between(1, TotalRounds - 1);

        _left = Chance.Between(1, 5 + Round);
        // The difference shrinks as the rounds go on: easy to see first, counting needed later.
        var gap = Round < 2 ? Chance.Between(3, 4) : Round < 4 ? 2 : 1;
        _right = Round == _equalRound ? _left : _left - gap >= 1 && Chance.Between(0, 1) == 0 ? _left - gap : _left + gap;
        if (_right > 10) _right = _left - gap;

        Prompt = "Hvilket tårn er størst? Eller er de lige store?";
    }

    private Task PickAsync(string key, bool right) => right
        ? CorrectAsync(key == "same" ? "Ja! De er lige store!" : null)
        : WrongAsync(key);
}
