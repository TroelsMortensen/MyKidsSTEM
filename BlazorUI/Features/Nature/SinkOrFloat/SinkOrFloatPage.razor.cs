using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Nature.SinkOrFloat;

public partial class SinkOrFloatPage
{
    /// <param name="Name">Danish definite form ("Æblet"); its ending decides the pronoun.</param>
    private sealed record Item(string Glyph, string Name, bool Floats)
    {
        public string Pronoun => Name.EndsWith("et") ? "det" : "den";
    }

    private readonly Deck<Item> _deck = new(
    [
        new("🍎", "Æblet", true), new("🍋", "Citronen", true), new("🏀", "Bolden", true),
        new("⛵", "Båden", true), new("🍃", "Bladet", true), new("🦆", "Anden", true), new("🎈", "Ballonen", true),
        new("🔑", "Nøglen", false), new("⚓", "Ankeret", false), new("🔨", "Hammeren", false),
        new("💍", "Ringen", false), new("🥄", "Skeen", false), new("🔔", "Klokken", false), new("✂️", "Saksen", false)
    ]);

    private Item _item = null!;

    protected override string GameId => "nature/sink-or-float";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        _item = _deck.Draw();
        Prompt = $"{_item.Name}! Flyder {_item.Pronoun}, eller synker {_item.Pronoun}?";
    }

    private async Task GuessAsync(bool floats)
    {
        if (Locked) return;
        if (floats != _item.Floats)
        {
            await WrongAsync(floats ? "floats" : "sinks");
            return;
        }

        await Audio.PlayAsync(Sound.Splash);
        await CorrectAsync($"Ja! {_item.Name} {(_item.Floats ? "flyder" : "synker")}!");
    }
}
