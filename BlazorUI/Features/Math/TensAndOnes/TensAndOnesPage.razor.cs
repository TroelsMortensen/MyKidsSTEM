using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.TensAndOnes;

/// <summary>Build the numbers from 11 to 20 with sticks of ten and single cubes. Ten cubes turn into a stick.</summary>
public partial class TensAndOnesPage
{
    private const int MaxTens = 2;

    private static readonly (int Min, int Max)[] Levels = [(11, 12), (13, 14), (15, 17), (18, 19), (20, 20)];

    private int _target;
    private int _tens;
    private int _ones;
    private bool _trading;
    private int _play;

    protected override string GameId => "math/tens-and-ones";

    protected override void SetupRound()
    {
        _play++;
        _tens = _ones = 0;
        _trading = false;
        var (min, max) = Levels[Round];
        _target = Chance.Between(min, max);
        Prompt = $"Byg tallet {Danish.Number(_target)}! Den lange stang er ti, og den lille klods er en.";
    }

    private async Task AddAsync(DropResult drop)
    {
        if (Locked || _trading) return;
        if (drop.Item == "ten")
        {
            if (_tens >= MaxTens) return;
            _tens++;
            await Audio.PlayAsync(Sound.Drop);
            return;
        }

        if (_tens >= MaxTens && _ones == 9) return;
        _ones++;
        await Audio.PlayAsync(Sound.Drop);
        if (_ones < 10) return;

        // Let the child see all ten before they become one stick.
        _trading = true;
        _ = Audio.SpeakAsync("Ti små bliver til en lang!");
        StateHasChanged();
        await PauseAsync(900);
        _ones = 0;
        _tens++;
        _trading = false;
    }

    private Task TakeTenAsync() => TakeBackAsync(ref _tens);

    private Task TakeOneAsync() => TakeBackAsync(ref _ones);

    private Task TakeBackAsync(ref int count)
    {
        if (Locked || _trading || count == 0) return Task.CompletedTask;
        count--;
        return Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync()
    {
        if (_trading) return Task.CompletedTask;
        return 10 * _tens + _ones == _target ? CorrectAsync($"Ja! {Danish.Number(_target)} er {InWords()}!") : WrongAsync("tray");
    }

    private string InWords()
    {
        var tens = _tens == 1 ? "en tier" : "to tiere";
        return _ones switch
        {
            0 => tens,
            1 => $"{tens} og en ener",
            _ => $"{tens} og {Danish.Number(_ones)} enere"
        };
    }
}
