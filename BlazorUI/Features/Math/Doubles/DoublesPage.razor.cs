using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.Doubles;

/// <summary>A ladybird has the same dots on both wings, but only one wing is shown. How many dots in all?</summary>
public partial class DoublesPage
{
    private static readonly (int Min, int Max)[] Levels = [(1, 2), (2, 3), (3, 4), (4, 5), (5, 6)];

    // Where the dots sit on the left wing, for one to six dots. The right wing is the mirror image.
    private static readonly (int X, int Y)[][] Dots =
    [
        [(58, 116)],
        [(60, 88), (60, 144)],
        [(70, 82), (70, 150), (40, 116)],
        [(74, 88), (74, 146), (40, 88), (40, 146)],
        [(76, 82), (76, 150), (40, 90), (40, 142), (58, 116)],
        [(76, 78), (76, 116), (76, 154), (42, 84), (42, 116), (42, 148)]
    ];

    private int[] _options = [];
    private int _dots = 1;
    private int _play;

    protected override string GameId => "math/doubles";

    private bool Revealed => Locked || ShowHint;

    protected override void SetupRound()
    {
        _play++;
        var (min, max) = Levels[Round];
        var previous = _dots;
        do _dots = Chance.Between(min, max);
        while (Round > 0 && _dots == previous);

        var answer = 2 * _dots;
        _options = Chance.Options(answer, Enumerable.Range(int.Max(1, answer - 3), 6), Round < 2 ? 3 : 4);
        Prompt = $"Mariehønen har {Danish.Number(_dots)} {(_dots == 1 ? "prik" : "prikker")} på den ene vinge. "
                 + "Den anden vinge er magen til! Hvor mange prikker har den i alt?";
    }

    private Task PickAsync(int option) => option == 2 * _dots
        ? CorrectAsync($"Ja! {Danish.Number(_dots)} og {Danish.Number(_dots)} er {Danish.Number(2 * _dots)}!")
        : WrongAsync(option.ToString());
}
