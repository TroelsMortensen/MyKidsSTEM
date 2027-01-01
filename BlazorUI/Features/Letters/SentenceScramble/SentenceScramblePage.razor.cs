using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.SentenceScramble;

/// <summary>Picture cards of a short sentence, jumbled. Tap them into order and hear the sentence.</summary>
public partial class SentenceScramblePage
{
    private sealed record Card(string Glyph, string Word);

    private sealed record Line(string Picture, Card[] Cards)
    {
        public string Sentence => string.Join(" ", Cards.Select(card => card.Word));
    }

    private static readonly Line[] Lines =
    [
        new("🐱🥛", [new("🐱", "Katten"), new("😋", "drikker"), new("🥛", "mælk")]),
        new("👧📖", [new("👧", "Pigen"), new("📖", "læser"), new("📚", "en bog")]),
        new("🐶🦴", [new("🐶", "Hunden"), new("😋", "spiser"), new("🦴", "et ben")]),
        new("🐦🌳", [new("🐦", "Fuglen"), new("🎵", "synger"), new("🌳", "i træet")]),
        new("👦⚽", [new("👦", "Drengen"), new("🦵", "sparker"), new("⚽", "bolden")])
    ];

    private readonly List<int> _placed = [];
    private Line _line = Lines[0];
    private int[] _tray = [];
    private int _play;

    protected override string GameId => "letters/sentence-scramble";

    public override int TotalRounds => Lines.Length;

    private int Next => _placed.Count;

    protected override void SetupRound()
    {
        _play++;
        _placed.Clear();
        _line = Lines[Round];
        _tray = Chance.Scrambled(Enumerable.Range(0, _line.Cards.Length).ToArray());
        Prompt = "Sæt ordene i den rigtige rækkefølge, så de passer til billedet!";
    }

    private async Task PickAsync(int card)
    {
        if (Locked || _placed.Contains(card)) return;
        if (card != Next)
        {
            await WrongAsync(card.ToString());
            return;
        }

        _placed.Add(card);
        await Audio.PlayAsync(Sound.Drop);
        _ = Audio.SpeakAsync(_line.Cards[card].Word);
        if (_placed.Count == _line.Cards.Length)
            await CorrectAsync($"{_line.Sentence}!");
    }
}
