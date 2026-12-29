using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.Memory;

public partial class MemoryPage
{
    private static readonly int[] PairCounts = [3, 4, 6];

    private readonly Deck<string> _deck = new(
        ["🐶", "🐱", "🦁", "🐸", "🐷", "🐼", "🦊", "🐵", "🍓", "🍌", "🚗", "🚀", "🌈", "🎈", "🌻", "⚽"]);

    private Card[] _cards = [];
    private bool _comparing;
    private int _play;

    protected override string GameId => "logic/memory";

    public override int TotalRounds => PairCounts.Length;

    private int Columns => _cards.Length == 6 ? 3 : 4;

    protected override void SetupRound()
    {
        _play++;
        _comparing = false;
        _cards = Chance.Shuffled(_deck.Draw(PairCounts[Round]).SelectMany(glyph => new[] { new Card(glyph), new Card(glyph) }));
        Prompt = "Find to, der er ens!";
    }

    /// <summary>Turning over two different cards is part of the game, so it never counts as a mistake.</summary>
    private async Task FlipAsync(Card card)
    {
        if (Locked || _comparing || card.FaceUp || card.Matched) return;
        var first = _cards.FirstOrDefault(c => c.FaceUp);
        card.FaceUp = true;
        await Audio.PlayAsync(Sound.Pop);
        if (first is null) return;

        _comparing = true;
        StateHasChanged();

        if (first.Glyph == card.Glyph)
        {
            await PauseAsync(350);
            first.Matched = card.Matched = true;
            await Audio.PlayAsync(Sound.Drop);
        }
        else
        {
            await PauseAsync(1100);
        }

        first.FaceUp = card.FaceUp = false;
        _comparing = false;
        if (_cards.All(c => c.Matched)) await CorrectAsync();
    }

    private sealed class Card(string glyph)
    {
        public string Glyph { get; } = glyph;
        public bool FaceUp { get; set; }
        public bool Matched { get; set; }
    }
}
