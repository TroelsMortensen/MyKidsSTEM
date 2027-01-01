using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.ComputerNumbers;

/// <summary>Binary numbers as cards with 1, 2, 4 and 8 dots. Turn the right ones so that the dots make the number.</summary>
public partial class ComputerNumbersPage
{
    private static readonly (int Cards, int Least, int Most)[] Levels = [(2, 2, 3), (3, 3, 5), (3, 5, 7), (4, 6, 10), (4, 11, 15)];

    private bool[] _up = [];
    private int _goal;

    protected override string GameId => "coding/computer-numbers";

    public override int TotalRounds => Levels.Length;

    private int Total => Enumerable.Range(0, _up.Length).Sum(bit => _up[bit] ? 1 << bit : 0);

    protected override void SetupRound()
    {
        var (cards, least, most) = Levels[Round];
        _up = new bool[cards];
        _goal = Chance.Between(least, most);
        Prompt = $"Computeren tæller med prikker. Vend kortene, så der er {Danish.Number(_goal)} prikker i alt!";
    }

    private async Task TurnAsync(int bit)
    {
        if (Locked) return;
        _up[bit] = !_up[bit];
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync() => Total == _goal
        ? CorrectAsync($"Ja! {string.Join(" og ", Enumerable.Range(0, _up.Length).Reverse().Where(bit => _up[bit]).Select(bit => Danish.Number(1 << bit)))} er {Danish.Number(_goal)}!")
        : WrongAsync("cards");
}
