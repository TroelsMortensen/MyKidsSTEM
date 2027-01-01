using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.SecretCode;

/// <summary>A message in pictures, and the key that says which letter each picture stands for.</summary>
public partial class SecretCodePage
{
    private static readonly string[] Symbols = ["⭐", "🌙", "❤️", "☂️", "⚡", "🍀", "🔔", "⚓", "👑", "💎", "🎈", "🔥"];

    private readonly Deck<(string Glyph, string Word)> _short = new(
        [("☀️", "sol"), ("🚗", "bil"), ("🐭", "mus"), ("🏠", "hus"), ("🍦", "is"), ("🐮", "ko"), ("🐸", "frø"), ("🚂", "tog")]);

    private readonly Deck<(string Glyph, string Word)> _long = new(
        [("🐟", "fisk"), ("🐴", "hest"), ("🐷", "gris"), ("🍌", "banan"), ("🍎", "æble"), ("🤖", "robot"), ("🦁", "løve"), ("🧀", "ost")]);

    private Dictionary<char, string> _key = [];
    private string _word = " ";
    private string _glyph = "";
    private int _solved;

    protected override string GameId => "coding/secret-code";

    protected override void SetupRound()
    {
        _solved = 0;
        (_glyph, var word) = (Round < 3 ? _short : _long).Draw();
        _word = word.ToUpperInvariant();
        var others = Chance.Shuffled(Danish.Alphabet.Select(letter => letter[0]).Except(_word)).Take(2 + Round / 2);
        _key = Chance.Shuffled(_word.Distinct().Concat(others)).Zip(Chance.Shuffled(Symbols)).ToDictionary(pair => pair.First, pair => pair.Second);
        Prompt = "En hemmelig besked! Find det samme tegn forneden, og se hvilket bogstav det er.";
    }

    private async Task PickAsync(char letter)
    {
        if (Locked) return;
        if (letter != _word[_solved])
        {
            await WrongAsync(letter.ToString());
            return;
        }

        _solved++;
        if (_solved == _word.Length)
        {
            await CorrectAsync($"Der stod {_word.ToLowerInvariant()}! {Danish.Praise()}");
            return;
        }

        await Audio.PlayAsync(Sound.Drop);
        _ = Audio.SpeakAsync(Danish.Letter(letter.ToString()));
    }
}
