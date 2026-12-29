using BlazorUI.Features.Letters.WhereIsIt.Models;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.WhereIsIt;

/// <summary>Small words for places: on, under, beside, in, in front of and behind.</summary>
public partial class WhereIsItPage
{
    private static readonly Spot[][] Levels =
    [
        [Spot.OnTable, Spot.UnderTable],
        [Spot.OnTable, Spot.UnderTable, Spot.BesideTable],
        [Spot.InBox, Spot.InFrontOfBox, Spot.BesideBox],
        [Spot.UpTree, Spot.BehindTree, Spot.InFrontOfTree],
        [Spot.UpTree, Spot.BehindTree, Spot.InFrontOfTree, Spot.BesideTree]
    ];

    private Spot[] _spots = [];
    private Spot _answer = Spot.OnTable;
    private int _play;

    protected override string GameId => "letters/where-is-it";

    protected override void SetupRound()
    {
        _play++;
        _spots = Chance.Shuffled(Levels[Round]);
        // Not the same words twice in a row, although the pictures can repeat.
        var possible = _spots.Where(spot => spot != _answer).ToArray();
        _answer = possible[Chance.Between(0, possible.Length - 1)];
        Prompt = $"Musen er {_answer.Words}. Hvor er musen?";
    }

    private Task PickAsync(Spot spot) => spot == _answer
        ? CorrectAsync($"Ja! Musen er {spot.Words}!")
        : WrongAsync(spot.Words);
}
