using BlazorUI.Features.Shapes.ShapeDetective.Models;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Shapes.ShapeDetective;

/// <summary>A shape hides behind the curtain and tells what it looks like. Which one is it?</summary>
public partial class ShapeDetectivePage
{
    private static readonly string[] Colours = ["#ff6b6b", "#ffc24d", "#45b94f", "#2f98ea", "#f2609f"];

    private Suspect[] _answers = [];
    private Suspect[] _options = [];
    private Suspect _answer = Suspect.Square;
    private string _colour = Colours[0];
    private int _play;

    protected override string GameId => "shapes/shape-detective";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        _play++;
        if (Round == 0)
        {
            var fourSided = Chance.Shuffled([Suspect.Square, Suspect.Rectangle]);
            var many = Chance.Shuffled([Suspect.Pentagon, Suspect.Hexagon]);
            _answers = [.. Chance.Shuffled(Suspect.Easy).Take(2), fourSided[0], many[0], fourSided[1], many[1]];
        }

        _answer = _answers[Round];
        _colour = Colours[Chance.Between(0, Colours.Length - 1)];

        // Each hard shape stands next to the one it is easily mistaken for.
        Suspect[] twins = Round < 2 ? [] : Round % 2 == 0 ? [Suspect.Square, Suspect.Rectangle] : [Suspect.Pentagon, Suspect.Hexagon];
        // A star also seems to have five corners.
        var others = Suspect.Easy.Where(easy => _answer != Suspect.Pentagon || easy != Suspect.Easy[2])
            .Concat(Round < 4 ? [] : [Suspect.Square, Suspect.Hexagon]).Except(twins).Where(other => other != _answer);
        var count = Round < 2 ? 3 : Round < 4 ? 4 : 5;
        _options = Chance.Shuffled(twins.Union([_answer]).Concat(Chance.Shuffled(others)).Take(count));

        Prompt = $"{_answer.Clue} Hvem er jeg?";
    }

    private Task PickAsync(Suspect option) => option == _answer
        ? CorrectAsync($"Ja! Jeg er {_answer.Name}!")
        : WrongAsync(option.Name);
}
