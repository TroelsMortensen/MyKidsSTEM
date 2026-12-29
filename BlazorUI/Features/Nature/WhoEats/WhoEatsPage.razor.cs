using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Nature.WhoEats;

public partial class WhoEatsPage
{
    /// <param name="Line">Danish, said when the animal gets its food.</param>
    private sealed record Animal(string Glyph, string Food, string Line);

    private static readonly int[] GuestCounts = [2, 3, 4, 4];

    // Any of these can meet, so no animal here may be known for eating another one's food.
    private readonly Deck<Animal> _animals = new(
    [
        new("🐰", "🥕", "Kaninen spiser gulerødder!"), new("🐵", "🍌", "Aben spiser bananer!"),
        new("🐶", "🦴", "Hunden gnaver i kødben!"), new("🐼", "🎋", "Pandaen spiser bambus!"),
        new("🐿️", "🌰", "Egernet spiser nødder!"), new("🐱", "🐟", "Katten spiser fisk!"),
        new("🐔", "🌽", "Hønen spiser majs!"), new("🐝", "🌸", "Bien drikker saft fra blomster!")
    ]);

    private readonly HashSet<Animal> _fed = [];
    private Animal[] _guests = [];
    private Animal[] _foods = [];
    private int _play;

    protected override string GameId => "nature/who-eats";

    public override int TotalRounds => GuestCounts.Length;

    private Animal? NextHungry => _guests.FirstOrDefault(animal => !_fed.Contains(animal));

    protected override void SetupRound()
    {
        _play++;
        _fed.Clear();
        _guests = _animals.Draw(GuestCounts[Round]);
        _foods = Chance.Scrambled(_guests);
        Prompt = "Dyrene er sultne! Hvem spiser hvad?";
    }

    private async Task FeedAsync(DropResult drop)
    {
        var animal = _guests.First(guest => guest.Glyph == drop.Target);
        if (Locked || _fed.Contains(animal)) return;
        if (animal.Food != drop.Item)
        {
            await WrongAsync(drop.Target);
            return;
        }

        _fed.Add(animal);
        await Audio.PlayAsync(Sound.Munch);
        if (_fed.Count == _guests.Length) await CorrectAsync($"{animal.Line} {Danish.Praise()}");
        else _ = Audio.SpeakAsync(animal.Line);
    }
}
