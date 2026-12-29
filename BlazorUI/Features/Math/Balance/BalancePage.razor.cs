using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.Balance;

/// <summary>Put weights on the seesaw until it is level. The tilt shows whether there is too little or too much.</summary>
public partial class BalancePage
{
    // How heavy the rider is, and the weights to choose from.
    private static readonly (int Min, int Max, int[] Weights)[] Levels =
        [(2, 3, [1]), (3, 5, [1]), (4, 6, [1, 2]), (5, 8, [1, 2, 3]), (7, 10, [1, 2, 5])];

    private readonly Deck<(string Glyph, string Name)> _riders = new(
    [
        ("🐶", "Hunden"), ("🐱", "Katten"), ("🐧", "Pingvinen"), ("🧸", "Bamsen"),
        ("🎁", "Gaven"), ("🐰", "Kaninen"), ("🦊", "Ræven")
    ]);

    private readonly List<int> _pile = [];
    private int[] _weights = [];
    private string _rider = "";
    private int _target;
    private bool _settling;
    private int _play;

    protected override string GameId => "math/balance";

    /// <summary>Negative when the pile is too heavy.</summary>
    private int Missing => _target - _pile.Sum();

    private int Tilt => int.Clamp(-Missing * 3, -9, 9);

    private int? HintWeight => ShowHint && Missing > 0 ? _weights.Last(weight => weight <= Missing) : null;

    protected override void SetupRound()
    {
        _play++;
        _pile.Clear();
        _settling = false;
        (var min, var max, _weights) = Levels[Round];
        _target = Chance.Between(min, max);
        (_rider, var name) = _riders.Draw();
        Prompt = $"{name} vejer {Danish.Number(_target)} kilo. Læg lodder på, så vippen står lige!";
    }

    private async Task AddAsync(DropResult drop)
    {
        if (Locked || _settling) return;
        if (Missing < 0)
        {
            // Already too heavy: something has to come off first.
            await WrongAsync("pile");
            return;
        }

        _pile.Add(int.Parse(drop.Item));
        await Audio.PlayAsync(Sound.Drop);
        await JudgeAsync();
    }

    private async Task TakeBackAsync()
    {
        if (Locked || _settling || _pile.Count == 0) return;
        _pile.RemoveAt(_pile.Count - 1);
        await Audio.PlayAsync(Sound.Pop);
        await JudgeAsync();
    }

    private async Task JudgeAsync()
    {
        if (Missing > 0) return;

        // Let the seesaw come to rest first, so the child sees the answer before hearing it.
        _settling = true;
        StateHasChanged();
        await PauseAsync(650);
        _settling = false;
        if (Lifetime.IsCancellationRequested) return;

        if (Missing == 0) await CorrectAsync("Ja! De vejer lige meget!");
        else await WrongAsync("pile");
    }
}
