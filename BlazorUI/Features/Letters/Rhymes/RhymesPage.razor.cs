using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.Rhymes;

public partial class RhymesPage
{
    private sealed record Word(string Glyph, string Name);

    private static readonly (Word First, Word Second)[] Pairs =
    [
        (new("🐱", "kat"), new("🎩", "hat")), (new("🐭", "mus"), new("🏠", "hus")), (new("👟", "sko"), new("🐮", "ko")),
        (new("🐶", "hund"), new("👄", "mund")), (new("☀️", "sol"), new("🪑", "stol")), (new("🚂", "tog"), new("📖", "bog")),
        (new("🍦", "is"), new("🐷", "gris")), (new("🦆", "and"), new("👨", "mand")), (new("🚗", "bil"), new("🏹", "pil")),
        (new("🥚", "æg"), new("🧔", "skæg"))
    ];

    private readonly Deck<(Word First, Word Second)> _deck = new(Pairs);
    private Word[] _options = [];
    private Word _word = Pairs[0].First;
    private Word _answer = Pairs[0].Second;

    protected override string GameId => "letters/rhymes";

    protected override void SetupRound()
    {
        var pair = _deck.Draw();
        (_word, _answer) = Chance.Between(0, 1) == 0 ? pair : (pair.Second, pair.First);

        // Distractors come from different pairs, so they cannot rhyme with each other either.
        var others = Chance.Shuffled(Pairs.Where(other => other != pair)).Take(Round < 3 ? 1 : 2)
            .Select(other => Chance.Between(0, 1) == 0 ? other.First : other.Second);
        _options = Chance.Shuffled(others.Append(_answer));

        var names = _options.Select(option => option.Name).ToArray();
        Prompt = $"Hvad rimer på {_word.Name}? Er det {string.Join(", ", names[..^1])} eller {names[^1]}?";
    }

    private Task PickAsync(Word option) => option == _answer
        ? CorrectAsync($"Ja! {_word.Name}, {_answer.Name}!")
        : WrongAsync(option.Name);
}
