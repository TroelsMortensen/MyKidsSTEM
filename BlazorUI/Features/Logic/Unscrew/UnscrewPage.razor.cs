using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.Unscrew;

/// <summary>Wooden boards held by coloured screws. A board comes off only when its screws are gone, top board first.</summary>
public partial class UnscrewPage
{
    private sealed record Board(string Colour, int[] Screws);

    private static readonly string[] ScrewColours = ["#ef4444", "#2f86ea", "#ffd21f", "#35b04a", "#9a5fe0"];

    // Boards from the top down, and how many screws hold each one.
    private static readonly (int Boards, int Screws)[] Levels = [(2, 2), (3, 2), (3, 3), (4, 2), (4, 3)];

    private readonly List<Board> _boards = [];
    private readonly HashSet<int> _removed = [];
    private int _screws;
    private int _play;

    protected override string GameId => "logic/unscrew";

    public override int TotalRounds => Levels.Length;

    private int Top => _boards.FindIndex(board => board.Screws.Any(screw => !_removed.Contains(screw)));

    protected override void SetupRound()
    {
        _play++;
        _boards.Clear();
        _removed.Clear();
        var (boards, screws) = Levels[Round];
        _screws = boards * screws;
        var colours = Chance.Shuffled(ScrewColours);
        for (var board = 0; board < boards; board++)
            _boards.Add(new Board(colours[board], Enumerable.Range(board * screws, screws).ToArray()));
        Prompt = "Skru skruerne løs! Den øverste plade skal af først.";
    }

    private bool CanUnscrew(int screw) => Top >= 0 && _boards[Top].Screws.Contains(screw) && !_removed.Contains(screw);

    private async Task UnscrewAsync(int screw)
    {
        if (Locked || _removed.Contains(screw)) return;
        if (!CanUnscrew(screw))
        {
            await WrongAsync(screw.ToString());
            return;
        }

        _removed.Add(screw);
        await Audio.PlayAsync(Sound.Pop);
        if (_removed.Count == _screws) await CorrectAsync("Alle pladerne er løse!");
    }
}
