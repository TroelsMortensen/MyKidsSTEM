using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.OrderLetters;

public partial class OrderLettersPage
{
    private static readonly int[] Lengths = [3, 4, 5, 5];

    private string[] _letters = [];
    private int _play;

    protected override string GameId => "letters/order-letters";

    public override int TotalRounds => Lengths.Length;

    protected override void SetupRound()
    {
        _play++;
        var length = Lengths[Round];
        // Always begin with ABC, then visit other parts of the alphabet.
        var start = Round == 0 ? 0 : Chance.Between(0, Danish.Alphabet.Count - length);
        _letters = Danish.Alphabet.Skip(start).Take(length).ToArray();
        Prompt = "Hjælp bogstavtoget! Sæt bogstaverne på plads!";
    }
}
