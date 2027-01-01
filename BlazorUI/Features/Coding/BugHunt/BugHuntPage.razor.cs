using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.BugHunt;

/// <summary>A finished program with one wrong card. Run it, see where it goes wrong, and tap the card to change it.</summary>
public partial class BugHuntPage
{
    private static readonly string[][] Maps =
    [
        [">...G"],
        [">..", "..G", "..."],
        ["...", "#.#", ">.#", "###"],
        ["v#G", ".#.", "..."],
        [">..#", "##.#", "#...", "#G##"]
    ];

    private static readonly CodeCard[] Cards = [CodeCard.Left, CodeCard.Forward, CodeCard.Right];

    private int _bug;
    private int _play;

    protected override string GameId => "coding/bug-hunt";

    public override int TotalRounds => Maps.Length;

    protected override void SetupRound()
    {
        _play++;
        var map = Maps[Round];
        // The third room has its battery at either end of the corridor.
        if (Round == 2) map = [Chance.Between(0, 1) == 0 ? "G.." : "..G", .. map[1..]];
        Enter(new RobotWorld(map));

        var solution = World.Solve(World.Start, Cards);
        var bugs = from place in Enumerable.Range(0, solution.Count)
                   from card in Cards
                   where card != solution[place] && !Arrives([.. solution.Take(place), card, .. solution.Skip(place + 1)])
                   select (place, card);
        (_bug, var wrong) = Chance.Shuffled(bugs)[0];
        Program.AddRange(solution);
        Program[_bug] = wrong;
        Prompt = "Der er en fejl i programmet! Tryk på start, og se hvad der går galt. Tryk så på det forkerte kort for at bytte det.";
    }

    private bool Arrives(IEnumerable<CodeCard> program) =>
        World.Walk(World.Start, program.SelectMany(card => card.Steps)) is { } way && World.IsGoal(way[^1]);

    private async Task ChangeAsync(int place)
    {
        if (Locked || Running) return;
        Program[place] = Cards[(Array.IndexOf(Cards, Program[place]) + 1) % Cards.Length];
        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync(Program[place].Name);
    }
}
