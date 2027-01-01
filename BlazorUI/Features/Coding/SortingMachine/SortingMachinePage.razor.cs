using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.SortingMachine;

/// <summary>
/// Bubble sort by hand. The machine only looks at two neighbours at a time; the child decides whether they change places.
/// Enough small decisions put the whole row in order.
/// </summary>
public partial class SortingMachinePage
{
    private static readonly int[] Sizes = [3, 3, 4, 4, 5];
    private static readonly string[] Colours = ["#ff6b6b", "#ffb02e", "#4cc46a", "#4aa3f5", "#b06cf0"];

    private int[] _bars = [1, 2];
    private int _at;
    private bool _moving;

    protected override string GameId => "coding/sorting-machine";

    public override int TotalRounds => Sizes.Length;

    private bool MustSwap => _bars[_at] > _bars[_at + 1];

    private bool IsSorted => _bars.Zip(_bars.Skip(1)).All(two => two.First < two.Second);

    protected override void SetupRound()
    {
        _at = 0;
        _moving = false;
        do _bars = Chance.Shuffled(Enumerable.Range(1, 9)).Take(Sizes[Round]).ToArray();
        while (IsSorted);
        Prompt = "Maskinen ser kun to tårne ad gangen. Det mindste skal stå først. Skal de bytte plads, eller er det rigtigt?";
    }

    private async Task DecideAsync(bool swap)
    {
        if (Locked || _moving) return;
        if (swap != MustSwap)
        {
            await WrongAsync(swap ? "swap" : "keep");
            return;
        }

        _moving = true;
        if (swap) (_bars[_at], _bars[_at + 1]) = (_bars[_at + 1], _bars[_at]);
        StateHasChanged();
        await Audio.PlayAsync(swap ? Sound.Drop : Sound.Pop);
        await PauseAsync(swap ? 450 : 150);
        if (Lifetime.IsCancellationRequested) return;
        if (IsSorted)
        {
            await CorrectAsync("Nu står de alle sammen i rækkefølge!");
            return;
        }

        _at = (_at + 1) % (_bars.Length - 1);
        _moving = false;
    }
}
