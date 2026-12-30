using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Nature.Packing;

/// <summary>What do we need on this trip, and what can stay at home?</summary>
public partial class PackingPage
{
    private static readonly (int Needed, int Silly)[] Levels = [(2, 1), (3, 1), (3, 2), (4, 3), (4, 4)];

    /// <param name="Where">Danish, follows "Vi skal".</param>
    /// <param name="Silly">What nobody would bring there.</param>
    private sealed record Trip(string Glyph, string Where, string[] Needed, string[] Silly);

    private readonly Deck<Trip> _trips = new(
    [
        new("🏖️", "til stranden", ["🩱", "🕶️", "🧴", "👒", "🍦"], ["🧤", "🧣", "⛷️", "🎄", "📺", "🧥"]),
        new("🏔️", "ud i sneen", ["🧤", "🧣", "🧥", "🛷", "🥾"], ["🩱", "🍦", "👙", "🐠", "📺", "🩳"]),
        new("⛺", "sove i telt", ["🔦", "🥾", "🍞", "🧸", "🧦"], ["📺", "🛁", "🎹", "🚽", "🛋️", "🐘"]),
        new("👵", "sove hos bedstemor", ["🧸", "👕", "🧦", "📖", "🎁"], ["🚽", "🛋️", "🚜", "🐘", "🌳", "🛁"]),
        new("🥅", "spille fodbold", ["⚽", "👟", "👕", "🧦", "🩳"], ["🎹", "🎄", "🛋️", "🍰", "📺", "👑"])
    ]);

    private readonly List<string> _packed = [];
    private Trip _trip = null!;
    private string[] _needed = [];
    private string[] _things = [];
    private int _play;

    protected override string GameId => "nature/packing";

    protected override void SetupRound()
    {
        _play++;
        _packed.Clear();
        _trip = _trips.Draw();
        var (needed, silly) = Levels[Round];
        _needed = Chance.Shuffled(_trip.Needed).Take(needed).ToArray();
        _things = Chance.Shuffled(_needed.Concat(Chance.Shuffled(_trip.Silly).Take(silly)));
        Prompt = $"Vi skal {_trip.Where}! Hvad skal med i kufferten?";
    }

    private async Task PackAsync(DropResult drop)
    {
        if (Locked || _packed.Contains(drop.Item)) return;
        if (!_needed.Contains(drop.Item))
        {
            await WrongAsync(drop.Item);
            return;
        }

        _packed.Add(drop.Item);
        if (_packed.Count == _needed.Length) await CorrectAsync("Kufferten er pakket! God tur!");
        else await Audio.PlayAsync(Sound.Drop);
    }
}
