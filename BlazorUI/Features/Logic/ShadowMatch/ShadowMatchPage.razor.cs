using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.ShadowMatch;

public partial class ShadowMatchPage
{
    // Chosen for clearly different outlines.
    private static readonly string[] Things =
        ["🐘", "🐢", "🐍", "🦋", "🐙", "🐟", "🦆", "🚗", "✈️", "⚓", "🔑", "☂️", "🍌", "🌵", "✂️", "🚲", "🦒", "⭐"];

    private readonly Deck<string> _deck = new(Things);
    private string[] _options = [];
    private string _answer = "";

    protected override string GameId => "logic/shadow-match";

    protected override void SetupRound()
    {
        _answer = _deck.Draw();
        _options = Chance.Options(_answer, Things, Round < 2 ? 3 : Round < 4 ? 4 : 5);
        Prompt = "Hvem ejer skyggen?";
    }

    private Task PickAsync(string option) => option == _answer ? CorrectAsync() : WrongAsync(option);
}
