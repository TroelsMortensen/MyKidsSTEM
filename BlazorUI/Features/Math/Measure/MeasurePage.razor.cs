using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.Measure;

/// <summary>Lay blocks end to end along a thing until they are exactly as long as it is.</summary>
public partial class MeasurePage
{
    // The bench has room for this many more blocks than needed.
    private const int Spare = 2;

    private static readonly (int Min, int Max)[] Levels = [(2, 2), (3, 3), (4, 5), (5, 6), (6, 8)];

    private readonly Deck<(string Kind, string Name)> _things = new(
        [("worm", "Ormen"), ("pencil", "Blyanten"), ("brush", "Tandbørsten")]);

    private string _kind = "";
    private string _name = "";
    private int _length;
    private int _blocks;
    private int _play;

    protected override string GameId => "math/measure";

    protected override void SetupRound()
    {
        _play++;
        _blocks = 0;
        (_kind, _name) = _things.Draw();
        var (min, max) = Levels[Round];
        _length = Chance.Between(min, max);
        Prompt = $"Hvor lang er {_name.ToLowerInvariant()}? Læg klodser fra den ene ende til den anden!";
    }

    private async Task AddAsync(DropResult drop)
    {
        if (Locked || _blocks >= _length + Spare) return;
        _blocks++;
        await Audio.PlayAsync(Sound.Drop);
    }

    private async Task TakeBackAsync()
    {
        if (Locked || _blocks == 0) return;
        _blocks--;
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync() => _blocks == _length
        ? CorrectAsync($"{_name} er {Danish.Number(_length)} klodser lang!")
        : WrongAsync("track");
}
