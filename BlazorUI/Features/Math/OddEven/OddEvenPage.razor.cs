using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.OddEven;

/// <summary>Can two frogs share the strawberries fairly, or is one left over? A first look at even and odd numbers.</summary>
public partial class OddEvenPage
{
    // How many each frog can get.
    private static readonly (int Min, int Max)[] Levels = [(1, 1), (2, 2), (2, 3), (3, 4), (3, 4)];

    private int[] _leftOvers = [];
    private int _each;
    private int _left;
    private int _count;
    private int _play;

    protected override string GameId => "math/odd-even";

    private bool IsEven => _left == 0;

    /// <summary>The strawberries are dealt out, to show the answer or as the hint.</summary>
    private bool Shared => Locked || ShowHint;

    protected override void SetupRound()
    {
        _play++;
        if (Round == 0) _leftOvers = Chance.Shuffled([0, 0, 1, 1, Chance.Between(0, 1)]);
        var (min, max) = Levels[Round];
        _each = Chance.Between(min, max);
        _left = _leftOvers[Round];
        _count = 2 * _each + _left;
        Prompt = $"Der er {Danish.Number(_count)} jordbær til to frøer. Kan de få lige mange?";
    }

    private string OnPlate => Shared ? string.Concat(Enumerable.Repeat("🍓", _each)) : "";

    private Task AnswerAsync(bool even)
    {
        if (even != IsEven) return WrongAsync(even ? "yes" : "no");
        var number = Danish.Number(_count);
        return CorrectAsync(IsEven
            ? $"Ja! De får {Danish.Number(_each)} hver. {number} er et lige tal!"
            : $"Nej! Der er en til overs. {number} er et ulige tal!");
    }
}
