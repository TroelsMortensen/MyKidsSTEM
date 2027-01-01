using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.PeekMemory;

/// <summary>
/// Cards lie face up for a short look. A ring counts down, and the child may also tap when ready.
/// Then the cards turn over and the pairs are found.
/// </summary>
public partial class PeekMemoryPage
{
    private const int LookSeconds = 10;
    private static readonly int[] PairCounts = [3, 4, 6];

    private readonly Deck<string> _deck = new(
        ["🐶", "🐱", "🦁", "🐸", "🐷", "🐼", "🦊", "🐵", "🍓", "🍌", "🚗", "🚀", "🌈", "🎈", "🌻", "⚽"]);

    private PairCard[] _cards = [];
    private bool _looking = true;
    private int _left = LookSeconds;
    private int _play;
    private int _look;

    protected override string GameId => "logic/peek-memory";

    public override int TotalRounds => PairCounts.Length;

    protected override void SetupRound()
    {
        _play++;
        _look++;
        _looking = true;
        _left = LookSeconds;
        _cards = Chance.Shuffled(_deck.Draw(PairCounts[Round]).SelectMany(glyph => new[] { new PairCard(glyph, glyph), new PairCard(glyph, glyph) }));
        Prompt = "Kig godt! Om lidt vender kortene sig, og så skal du finde dem, der er ens.";
        _ = LookAsync(_look);
    }

    private async Task LookAsync(int look)
    {
        for (var second = LookSeconds; second > 0 && look == _look && _looking && !Lifetime.IsCancellationRequested; second--)
        {
            _left = second;
            StateHasChanged();
            await PauseAsync(1000);
        }

        if (look == _look) Hide();
    }

    private void Ready()
    {
        if (!_looking || Locked) return;
        Hide();
    }

    private void Hide()
    {
        if (!_looking) return;
        _looking = false;
        _left = 0;
        Prompt = "Find to, der er ens!";
        _ = SayPromptAsync();
        StateHasChanged();
    }
}
