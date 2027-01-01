using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.HearAndMatch;

/// <summary>A memory game where one card of each pair says a word and the other shows it.</summary>
public partial class HearAndMatchPage
{
    private static readonly int[] PairCounts = [3, 4, 6];

    private readonly Deck<(string Glyph, string Word)> _words = new(
    [
        ("🐶", "hund"), ("🐱", "kat"), ("🐮", "ko"), ("🦁", "løve"), ("🐘", "elefant"), ("🐢", "skildpadde"), ("🍎", "æble"), ("🍌", "banan"), ("🧀", "ost"),
        ("🚗", "bil"), ("🚂", "tog"), ("⛵", "båd"), ("☀️", "sol"), ("🌙", "måne"), ("🌳", "træ"), ("🏠", "hus"), ("⚽", "fodbold"), ("🎈", "ballon")
    ]);

    private PairCard[] _cards = [];
    private int _play;

    protected override string GameId => "letters/hear-and-match";

    public override int TotalRounds => PairCounts.Length;

    protected override void SetupRound()
    {
        _play++;
        _cards = Chance.Shuffled(_words.Draw(PairCounts[Round])
            .SelectMany(entry => new[] { new PairCard(entry.Word, entry.Glyph), new PairCard(entry.Word, "🔊", entry.Word) }));
        Prompt = "Nogle kort siger et ord, og andre viser et billede. Find dem, der hører sammen!";
    }
}
