using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.Planets;

/// <summary>Drag the planets into orbit order from the sun. Only the first planets are used, so a four-year-old can hold the names.</summary>
public partial class PlanetsPage
{
    private static readonly string[] Order = ["☀️", "🪨", "🌕", "🌍", "🔴"];
    private static readonly string[] Names = ["Solen", "Merkur", "Venus", "Jorden", "Mars"];

    private int _play;

    protected override string GameId => "nature/planets";

    public override int TotalRounds => 3;

    protected override void SetupRound()
    {
        _play++;
        Prompt = Round == 0
            ? "Sæt planeterne i rækkefølge fra solen! Solen står først."
            : "Hvilken planet kommer efter den forrige?";
    }

    private string Speak(string glyph) => Names[Array.IndexOf(Order, glyph)];

    private Task FinishAsync() => CorrectAsync("Nu står planeterne rigtigt omkring solen!");
}
