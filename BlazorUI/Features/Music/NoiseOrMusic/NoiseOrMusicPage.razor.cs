using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Music.NoiseOrMusic;

/// <summary>Hear a sound and decide whether it is music or an everyday noise.</summary>
public partial class NoiseOrMusicPage
{
    private sealed record Clip(string Kind, string Name, bool Music);

    private static readonly Clip[] Clips =
    [
        new("chord", "en akkord", true), new("drum", "et trommeslag", true), new("flute", "en fløjte", true),
        new("piano", "et klaver", true), new("bells", "klokker", true),
        new("keys", "nøgler der klirrer", false), new("zip", "en lynlås", false), new("drip", "en vandhane", false),
        new("phone", "en telefon", false), new("clock", "et ur", false)
    ];

    private readonly Deck<Clip> _deck = new(Clips);
    private Clip _clip = Clips[0];
    private bool _playing;

    protected override string GameId => "music/noise-or-music";

    protected override void SetupRound()
    {
        _clip = _deck.Draw();
        _playing = false;
        Prompt = "Er det musik, eller er det en hverdagslyd?";
    }

    protected override Task AfterPromptAsync() => PlayAsync();

    private async Task PlayAsync()
    {
        if (_playing || Locked) return;
        _playing = true;
        await Audio.StopSpeechAsync();
        switch (_clip.Kind)
        {
            case "chord":
                await Audio.NoteAsync("piano", 262, 700);
                await Audio.NoteAsync("piano", 330, 700);
                await Audio.NoteAsync("piano", 392, 700);
                break;
            case "drum": await Audio.DrumAsync(); break;
            case "flute": await Audio.NoteAsync("flute", 523, 800); break;
            case "piano": await Audio.NoteAsync("piano", 440, 700); break;
            case "bells": await Audio.NoteAsync("bells", 523, 800); break;
            default: await Audio.EffectAsync(_clip.Kind); break;
        }

        await PauseAsync(900);
        _playing = false;
    }

    private Task PickAsync(bool music) => music == _clip.Music
        ? CorrectAsync(_clip.Music ? $"Ja! Det var {_clip.Name}." : $"Ja! Det var {_clip.Name}.")
        : WrongAsync(music ? "music" : "noise");
}
