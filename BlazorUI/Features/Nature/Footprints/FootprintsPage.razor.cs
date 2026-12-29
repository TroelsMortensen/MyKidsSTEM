using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.Footprints;

/// <summary>Tracks in the snow. Who walked here?</summary>
public partial class FootprintsPage
{
    /// <param name="Track">See TrackArt.</param>
    /// <param name="Line">Danish, telling what to look for.</param>
    private sealed record Walker(string Glyph, string Track, string Line);

    private static readonly Walker[] Walkers =
    [
        new("🐶", "paw", "Det var hunden! Den har bløde poter."),
        new("🐔", "bird", "Det var hønen! Den har lange, tynde tæer."),
        new("🦆", "web", "Det var anden! Den har svømmefødder."),
        new("🐴", "hoof", "Det var hesten! Den har hove."),
        new("👦", "foot", "Det var drengen! Man kan se hans fem tæer."),
        new("🐍", "snake", "Det var slangen! Den har slet ingen fødder."),
        new("🚗", "car", "Det var bilen! Den har hjul.")
    ];

    private readonly Deck<Walker> _walkers = new(Walkers);
    private Walker _walker = Walkers[0];
    private Walker[] _options = [];
    private int _play;

    protected override string GameId => "nature/footprints";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        _play++;
        _walker = _walkers.Draw();
        _options = Chance.Options(_walker, Walkers, Round < 2 ? 3 : 4);
        Prompt = "Se sporene i sneen! Hvem har været her?";
    }

    private Task PickAsync(Walker option) => option == _walker ? CorrectAsync(_walker.Line) : WrongAsync(option.Glyph);
}
