using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Music.SoundBoard;

/// <summary>Picture cards in groups. Tap one to hear the sound, then the Danish word.</summary>
public partial class SoundBoardPage
{
    private sealed record Card(string Group, string Effect, string Word, string Glyph);

    private static readonly Card[] Cards =
    [
        new("Dyr", "cow", "ko", "🐮"), new("Dyr", "frog", "frø", "🐸"), new("Dyr", "bird", "fugl", "🐦"), new("Dyr", "owl", "ugle", "🦉"),
        new("Køretøjer", "train", "tog", "🚂"), new("Køretøjer", "siren", "brandbil", "🚒"), new("Køretøjer", "horn", "bil", "🚗"), new("Køretøjer", "bicycle", "cykel", "🚲"),
        new("Hjemmet", "doorbell", "dørklokke", "🔔"), new("Hjemmet", "phone", "telefon", "☎️"), new("Hjemmet", "clock", "ur", "🕒"), new("Hjemmet", "drip", "vandhane", "🚰"),
        new("Natur", "rain", "regn", "🌧️"), new("Natur", "wind", "vind", "🌬️"), new("Natur", "thunder", "torden", "⛈️"), new("Natur", "waves", "bølger", "🌊")
    ];

    private readonly HashSet<string> _heard = [];
    private string _group = "Dyr";

    protected override string GameId => "music/sound-board";

    public override int TotalRounds => 1;

    private IEnumerable<string> Groups => Cards.Select(card => card.Group).Distinct();

    protected override void SetupRound()
    {
        _heard.Clear();
        _group = "Dyr";
        Prompt = "Tryk på et kort. Først lyden, så ordet.";
    }

    private async Task PlayAsync(Card card)
    {
        if (Locked) return;
        await Audio.EffectAsync(card.Effect);
        await PauseAsync(850);
        await Audio.SpeakAsync(card.Word);
        _heard.Add(card.Word);
        if (_heard.Count == Cards.Length) await CorrectAsync("Du har hørt alle kortene!");
    }
}
