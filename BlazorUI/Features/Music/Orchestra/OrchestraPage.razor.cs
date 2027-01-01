using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Music.Orchestra;

/// <summary>Turn players on and off to mix a little band. The child decides when the concert is over.</summary>
public partial class OrchestraPage
{
    private static readonly (string Id, string Glyph, string Name)[] Players =
        [("drum", "🥁", "tromme"), ("flute", "🌬️", "fløjte"), ("guitar", "🎸", "guitar"), ("bass", "🎻", "bas"), ("bells", "🔔", "klokker"), ("shaker", "🥚", "rasleæg")];

    private readonly HashSet<string> _on = [];

    protected override string GameId => "music/orchestra";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _on.Clear();
        Prompt = "Sæt orkestret sammen! Tryk på dem, der skal spille, og tryk på fluebenet, når koncerten er slut.";
        _ = Audio.OrchestraAsync();
    }

    private async Task ToggleAsync(string id)
    {
        if (Locked) return;
        if (!_on.Add(id)) _on.Remove(id);
        await Audio.PlayAsync(Sound.Pop);
        await Audio.OrchestraAsync([.. _on]);
    }

    private async Task FinishConcertAsync()
    {
        await Audio.OrchestraAsync();
        await CorrectAsync("Sikke et orkester!");
    }

    public override void Dispose()
    {
        _ = Audio.OrchestraAsync();
        base.Dispose();
    }
}
