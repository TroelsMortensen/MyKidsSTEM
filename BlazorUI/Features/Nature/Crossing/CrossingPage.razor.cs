using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Nature.Crossing;

/// <summary>Wait for the green light, and later for an empty road. Once it is safe it stays safe, so there is no hurry.</summary>
public partial class CrossingPage
{
    private const int LightRounds = 3;
    private const int DriveTime = 1900; // as the animation in the stylesheet

    private static readonly string[] Cars = ["🚗", "🚕", "🚌", "🚙", "🚚"];

    // How many cars go by first.
    private static readonly (int Min, int Max)[] Levels = [(2, 2), (2, 3), (3, 4), (2, 3), (3, 5)];

    private int _car; // the car on the road, or zero
    private bool _clear;
    private bool _walking;
    private int _play;

    protected override string GameId => "nature/crossing";

    private bool HasLight => Round < LightRounds;

    protected override void SetupRound()
    {
        _play++;
        _clear = false;
        _walking = false;
        Prompt = HasLight
            ? "Vent på det grønne lys! Tryk på manden, når det er grønt."
            : "Her er intet lys. Se dig godt for! Vent, til der ikke kommer flere biler.";
        _ = DriveByAsync();
    }

    private async Task DriveByAsync()
    {
        var (min, max) = Levels[Round];
        var first = Chance.Between(1, Cars.Length);
        var count = Chance.Between(min, max);
        for (var i = 0; i < count; i++)
        {
            _car = first + i;
            StateHasChanged();
            await PauseAsync(DriveTime);
            if (Lifetime.IsCancellationRequested) return;
        }

        _car = 0;
        _clear = true;
        await Audio.PlayAsync(Sound.Pop);
        StateHasChanged();
    }

    private async Task WalkAsync()
    {
        if (Locked || _walking) return;
        if (!_clear)
        {
            await WrongAsync("go");
            return;
        }

        _walking = true;
        for (var step = 0; step < 4; step++)
        {
            await Audio.PlayAsync(Sound.Step);
            await PauseAsync(350);
            if (Lifetime.IsCancellationRequested) return;
        }

        await CorrectAsync(HasLight ? "Flot! Du ventede på grønt!" : "Flot! Du så dig godt for!");
    }
}
