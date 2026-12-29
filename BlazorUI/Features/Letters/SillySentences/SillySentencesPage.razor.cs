using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.SillySentences;

/// <summary>Listen to a silly sentence, then find who it was about, what they did and where.</summary>
public partial class SillySentencesPage
{
    private sealed record Part(string Glyph, string Text);

    private static readonly int[] ReelSizes = [2, 2, 3, 3, 3];

    // Who, what and where. Any three must make a sentence.
    private readonly Deck<Part>[] _decks =
    [
        new([new("🐷", "Grisen"), new("🐮", "Koen"), new("🐸", "Frøen"), new("🐘", "Elefanten"), new("👸", "Prinsessen"),
            new("🤖", "Robotten"), new("👵", "Bedstemor"), new("🐔", "Hønen"), new("🎅", "Julemanden")]),
        new([new("🍦", "spiser is"), new("🥁", "spiller på tromme"), new("📖", "læser en bog"), new("⚽", "spiller fodbold"),
            new("🎤", "synger"), new("🎨", "maler"), new("🚲", "cykler"), new("🎈", "leger med en ballon")]),
        new([new("🌙", "på månen"), new("🏖️", "på stranden"), new("🌲", "i skoven"), new("🛁", "i badekarret"),
            new("🚌", "i bussen"), new("🏰", "på slottet"), new("🚀", "i raketten"), new("🛏️", "i sengen")])
    ];

    private readonly bool[] _found = new bool[3];
    private Part[][] _reels = [];
    private Part[] _answer = [];
    private int _play;

    protected override string GameId => "letters/silly-sentences";

    protected override void SetupRound()
    {
        _play++;
        Array.Clear(_found);
        _reels = _decks.Select(deck => deck.Draw(ReelSizes[Round])).ToArray();
        _answer = _reels.Select(reel => reel[Chance.Between(0, reel.Length - 1)]).ToArray();
        Prompt = $"{string.Join(' ', _answer.Select(part => part.Text))}!";
    }

    private async Task PickAsync(int reel, Part part)
    {
        if (Locked || _found[reel]) return;
        if (part != _answer[reel])
        {
            await WrongAsync(part.Text);
            return;
        }

        _found[reel] = true;
        if (_found.All(found => found))
        {
            await CorrectAsync($"Ja! {Prompt}");
            return;
        }

        await Audio.PlayAsync(Sound.Drop);
        _ = Audio.SpeakAsync(part.Text);
    }
}
