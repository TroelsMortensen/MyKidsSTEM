using BlazorUI.Features.Shapes.FittingPiece.Models;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Shapes.FittingPiece;

/// <summary>One puzzle piece, and several that nearly fit. Look at the shape, then at in or out, then at the height.</summary>
public partial class FittingPiecePage
{
    private const int Middle = 50;

    // What the pieces may differ in, besides the shape of the bump, and how many there are.
    private static readonly (bool InOrOut, bool Heights, int Options)[] Levels =
        [(false, false, 3), (true, false, 4), (false, true, 4), (true, false, 6), (true, true, 6)];

    private Edge _answer;
    private Edge[] _options = [];
    private int _play;

    protected override string GameId => "shapes/fitting-piece";

    protected override void SetupRound()
    {
        _play++;
        var (inOrOut, heights, count) = Levels[Round];
        var previous = _answer;
        do _answer = new Edge((Bump)Chance.Between(0, 3), heights ? Chance.Between(0, 1) == 0 ? 28 : 72 : Middle, Chance.Between(0, 1) == 0);
        while (_answer.Bump == previous.Bump);

        // The nearest mistakes always take part: the same bump turned the other way, or at another height.
        var near = new List<Edge>();
        if (inOrOut) near.Add(_answer with { Right = !_answer.Right });
        if (heights) near.Add(_answer with { Centre = 100 - _answer.Centre });
        var others = from bump in Enum.GetValues<Bump>()
                     from centre in heights ? new[] { 28, 72 } : [Middle]
                     from right in inOrOut ? new[] { true, false } : [_answer.Right]
                     let edge = new Edge(bump, centre, right)
                     where edge != _answer && !near.Contains(edge)
                     select edge;
        _options = Chance.Shuffled(near.Concat(Chance.Shuffled(others)).Take(count - 1).Append(_answer));
        Prompt = "Hvilken brik passer til den store brik?";
    }

    private Task PickAsync(Edge option, string key) => option == _answer ? CorrectAsync("Klik! Den passer!") : WrongAsync(key);
}
