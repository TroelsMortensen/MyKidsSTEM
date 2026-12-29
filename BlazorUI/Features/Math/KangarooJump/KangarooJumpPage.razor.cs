using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.KangarooJump;

public partial class KangarooJumpPage
{
    private const int Last = 10;

    // Forward first, then backward.
    private static readonly (int Min, int Max, bool Back)[] Levels =
        [(1, 2, false), (2, 3, false), (3, 5, false), (1, 2, true), (2, 4, true)];

    private int _start;
    private int _jump;
    private int _at;
    private bool _hopping;

    protected override string GameId => "math/kangaroo-jump";

    private int Target => _start + _jump;

    protected override void SetupRound()
    {
        var (min, max, back) = Levels[Round];
        var length = Chance.Between(min, max);
        _jump = back ? -length : length;
        _start = back ? Chance.Between(length, Last) : Chance.Between(0, Last - length);
        _at = _start;
        _hopping = false;
        Prompt = $"Kænguruen står på {Danish.Number(_start)}. Den hopper {Danish.Number(length)} " +
                 $"{(back ? "tilbage" : "frem")}. Hvor lander den?";
    }

    private bool IsPassed(int number) =>
        number != _start && number >= int.Min(_start, Target) && number <= int.Max(_start, Target);

    private async Task PickAsync(int number)
    {
        if (Locked || _hopping) return;
        if (number != Target)
        {
            await WrongAsync(number.ToString());
            return;
        }

        // Hop there one step at a time, so the child sees that the answer is right.
        _hopping = true;
        while (_at != Target)
        {
            _at += int.Sign(_jump);
            StateHasChanged();
            await Audio.PlayAsync(Sound.Step);
            await PauseAsync(380);
            if (Lifetime.IsCancellationRequested) return;
        }

        await CorrectAsync($"Ja! Den lander på {Danish.Number(Target)}!");
    }
}
