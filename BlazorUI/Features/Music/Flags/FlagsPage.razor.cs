using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Music.Flags;

/// <summary>Tap a flag to hear the country's name and a short greeting.</summary>
public partial class FlagsPage
{
    private sealed record Flag(string Glyph, string Country, string Hello);

    private static readonly Flag[] All =
    [
        new("🇩🇰", "Danmark", "Hej"), new("🇳🇴", "Norge", "Hei"), new("🇸🇪", "Sverige", "Hej"),
        new("🇫🇮", "Finland", "Hei"), new("🇮🇸", "Island", "Hæ"), new("🇩🇪", "Tyskland", "Hallo"),
        new("🇫🇷", "Frankrig", "Bonjour"), new("🇬🇧", "Storbritannien", "Hello")
    ];

    private readonly HashSet<string> _heard = [];

    protected override string GameId => "music/flags";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _heard.Clear();
        Prompt = "Tryk på et flag, og hør landets navn og en hilsen!";
    }

    private async Task HearAsync(Flag flag)
    {
        if (Locked) return;
        await Audio.SpeakAsync($"{flag.Country}. {flag.Hello}!");
        _heard.Add(flag.Country);
        if (_heard.Count == All.Length) await CorrectAsync("Du har hørt alle landene!");
    }
}
