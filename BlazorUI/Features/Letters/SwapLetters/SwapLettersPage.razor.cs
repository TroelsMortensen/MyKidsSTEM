using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.SwapLetters;

public partial class SwapLettersPage
{
    private static readonly int[] Lengths = [3, 3, 4, 5];

    private string[] _letters = [];
    private int _play;

    protected override string GameId => "letters/swap-letters";

    public override int TotalRounds => Lengths.Length;

    protected override void SetupRound()
    {
        _play++;
        var length = Lengths[Round];
        var start = Round == 0 ? 0 : Chance.Between(0, Danish.Alphabet.Count - length);
        _letters = Danish.Alphabet.Skip(start).Take(length).ToArray();
        Prompt = "Ups! Bogstaverne er blandet. Byt dem, så de står rigtigt!";
    }
}
