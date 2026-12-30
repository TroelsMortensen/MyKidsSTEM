using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.OneOrMany;

/// <summary>"En and" or "ænder"? Listen to the ending, and to the vowel that changes in many Danish words.</summary>
public partial class OneOrManyPage
{
    /// <param name="One">Danish with its article ("en and").</param>
    /// <param name="Many">Danish plural. Never the same word as the singular.</param>
    private sealed record Thing(string Glyph, string One, string Many);

    private sealed record Option(Thing Thing, bool Many)
    {
        public string Said => Many ? Thing.Many : Thing.One;
    }

    // Only the ending changes.
    private readonly Deck<Thing> _easy = new(
    [
        new("🚗", "en bil", "biler"), new("🐱", "en kat", "katte"), new("🏠", "et hus", "huse"), new("🐶", "en hund", "hunde"),
        new("🌳", "et træ", "træer"), new("🐷", "en gris", "grise"), new("🎩", "en hat", "hatte")
    ]);

    // The vowel changes too.
    private readonly Deck<Thing> _hard = new(
    [
        new("🦆", "en and", "ænder"), new("🐮", "en ko", "køer"), new("📖", "en bog", "bøger"), new("🦶", "en fod", "fødder"),
        new("✋", "en hånd", "hænder"), new("👨", "en mand", "mænd"), new("🦷", "en tand", "tænder")
    ]);

    private Option[] _options = [];
    private Option _answer = null!;
    private bool[] _plan = [];
    private int _play;

    protected override string GameId => "letters/one-or-many";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        _play++;
        if (Round == 0) _plan = Chance.Shuffled([true, true, true, true, false, false]);
        // One thing at first, then two at a time, so that the word itself matters as well.
        var things = (Round < 3 ? _easy : _hard).Draw(Round is 0 or 3 ? 1 : 2);
        _options = Chance.Shuffled(things.SelectMany(thing => new[] { new Option(thing, false), new Option(thing, true) }));
        _answer = _options.First(option => option.Thing == things[0] && option.Many == _plan[Round]);
        Prompt = _answer.Many ? $"Hvor er der flere? Find {_answer.Said}!" : $"Hvor er der kun en? Find {_answer.Said}!";
        if (Round > 0) Prompt = $"Find {_answer.Said}!";
    }

    private Task PickAsync(Option option) => option == _answer
        ? CorrectAsync($"Ja! {option.Thing.One}, flere {option.Thing.Many}!")
        : WrongAsync(option.Said);
}
