using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.BridgePlanks;

/// <summary>Lay planks of length 1, 2 and 3 end to end until they span the gap exactly.</summary>
public partial class BridgePlanksPage
{
    private static readonly int[] Gaps = [3, 4, 5, 6, 7];

    private readonly List<int> _laid = [];
    private int _gap;
    private int _play;

    protected override string GameId => "math/bridge-planks";

    public override int TotalRounds => Gaps.Length;

    private int Length => _laid.Sum();

    protected override void SetupRound()
    {
        _play++;
        _laid.Clear();
        _gap = Gaps[Round];
        Prompt = $"Broen skal være {Danish.Number(_gap)} planker lang. Læg planker, så de lige passer!";
    }

    private async Task LayAsync(int plank)
    {
        if (Locked || Length + plank > _gap) 
        {
            if (!Locked && Length + plank > _gap) await WrongAsync(plank.ToString());
            return;
        }

        _laid.Add(plank);
        await Audio.PlayAsync(Sound.Drop);
    }

    private async Task UndoAsync()
    {
        if (Locked || _laid.Count == 0) return;
        _laid.RemoveAt(_laid.Count - 1);
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync() => Length == _gap
        ? CorrectAsync("Broen holder!")
        : WrongAsync("bridge");
}
