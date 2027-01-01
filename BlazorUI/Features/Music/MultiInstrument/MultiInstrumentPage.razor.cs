using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.MultiInstrument;

/// <summary>The same keys, many instruments. Nothing to solve; the child decides when the playing is done.</summary>
public partial class MultiInstrumentPage
{
    private string _instrument = "piano";
    private int _lit = -1;

    protected override string GameId => "music/multi-instrument";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _lit = -1;
        Prompt = "Vælg et instrument, og spil på tangenterne!";
    }

    private async Task PlayAsync(int key)
    {
        if (Locked) return;
        _lit = key;
        if (_instrument == "drum") await Audio.DrumAsync();
        else await Audio.NoteAsync(_instrument, PianoKeys.All[key].Frequency, 500);
    }

    private Task FinishAsync() => CorrectAsync("Sikke en koncert!");
}
