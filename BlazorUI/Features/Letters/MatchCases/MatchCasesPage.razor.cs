using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.MatchCases;

public partial class MatchCasesPage
{
    private readonly Deck<string> _deck = new(Danish.Alphabet);
    private readonly HashSet<string> _matched = [];
    private string[] _letters = [];
    private string[] _babies = [];
    private int _play;

    protected override string GameId => "letters/match-cases";

    public override int TotalRounds => 4;

    private string? HintLetter => _letters.FirstOrDefault(letter => !_matched.Contains(letter));

    protected override void SetupRound()
    {
        _play++;
        _matched.Clear();
        _letters = _deck.Draw(Round + 2);
        _babies = Chance.Scrambled(_letters);
        Prompt = "Find de små bogstavers store venner!";
    }

    private async Task MatchAsync(DropResult drop)
    {
        if (Locked || _matched.Contains(drop.Target)) return;

        if (drop.Item != drop.Target)
        {
            await WrongAsync(drop.Target);
            return;
        }

        _matched.Add(drop.Target);
        await Audio.PlayAsync(Sound.Drop);
        if (_matched.Count == _letters.Length)
            await CorrectAsync();
        else
            _ = Audio.SpeakAsync(Danish.Letter(drop.Target));
    }
}
