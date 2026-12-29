using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.Instruments;

/// <summary>A wrong guess plays the guessed instrument, so the child learns by comparing.</summary>
public partial class InstrumentsPage
{
    /// <param name="Id">Sound name in js/audio.js.</param>
    private sealed record Instrument(string Id, string Name, string Glyph);

    private static readonly Instrument[] All =
    [
        new("drum", "trommen", "🥁"), new("bell", "klokken", "🔔"), new("trumpet", "trompeten", "🎺"),
        new("guitar", "guitaren", "🎸"), new("violin", "violinen", "🎻")
    ];

    private readonly Deck<Instrument> _deck = new(All);
    private Instrument[] _options = [];
    private Instrument _answer = All[0];
    private bool _playing;

    protected override string GameId => "music/instruments";

    protected override void SetupRound()
    {
        _answer = _deck.Draw();
        _options = Chance.Options(_answer, All, Round < 2 ? 2 : Round < 4 ? 3 : 4);
        _playing = false;
        Prompt = "Lyt! Hvilket instrument spiller?";
    }

    protected override Task AfterPromptAsync() => PlayAsync(_answer);

    private async Task PlayAsync(Instrument instrument)
    {
        if (_playing || Locked) return;
        _playing = instrument == _answer;
        await Audio.StopSpeechAsync();
        StateHasChanged();
        await Audio.InstrumentAsync(instrument.Id);
        await PauseAsync(1700);
        _playing = false;
        StateHasChanged();
    }

    private async Task PickAsync(Instrument option)
    {
        if (option == _answer)
        {
            await CorrectAsync($"Ja! Det var {_answer.Name}!");
            return;
        }

        await WrongAsync(option.Id);
        await PlayAsync(option);
    }
}
