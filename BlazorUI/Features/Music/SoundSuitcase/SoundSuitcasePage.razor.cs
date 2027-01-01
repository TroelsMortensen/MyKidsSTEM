using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Music.SoundSuitcase;

/// <summary>Open a suitcase, hear the sound, then hear the Danish word clearly.</summary>
public partial class SoundSuitcasePage
{
    private sealed record Item(string Effect, string Word, string Glyph);

    private static readonly Item[] Items =
    [
        new("train", "tog", "🚂"), new("siren", "brandbil", "🚒"), new("frog", "frø", "🐸"),
        new("cow", "ko", "🐮"), new("clock", "ur", "🕒"), new("bird", "fugl", "🐦"),
        new("rain", "regn", "🌧️"), new("doorbell", "dørklokke", "🔔")
    ];

    private readonly HashSet<string> _heard = [];
    private Item? _open;

    protected override string GameId => "music/sound-suitcase";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _heard.Clear();
        _open = null;
        Prompt = "Åbn kufferterne! Hør lyden, og hør så ordet.";
    }

    private async Task OpenAsync(Item item)
    {
        if (Locked) return;
        _open = item;
        await Audio.EffectAsync(item.Effect);
        await PauseAsync(900);
        await Audio.SpeakAsync(item.Word);
        _heard.Add(item.Word);
        if (_heard.Count == Items.Length) await CorrectAsync("Du har åbnet alle kufferterne!");
    }
}
