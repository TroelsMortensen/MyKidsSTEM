using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.SpotDifference;

/// <summary>Two pictures that are the same except for a few things. A difference may be tapped in either picture.</summary>
public partial class SpotDifferencePage
{
    // Things in each picture, columns, and how many of the things differ.
    private static readonly (int Things, int Columns, int Differences)[] Levels =
        [(4, 2, 1), (6, 3, 1), (6, 3, 2), (9, 3, 2), (12, 4, 3)];

    private readonly Deck<string> _things = new(
    [
        "🍎", "🚗", "⚽", "🧸", "🐟", "🌻", "🍌", "🎈", "🐸", "🍩", "⭐", "🚀", "🧀", "🐱", "🦋", "🍄", "🐢", "🎁", "🌈", "🐥"
    ]);

    private readonly HashSet<int> _found = [];
    private string[] _left = [];
    private string[] _right = [];
    private string[] _poses = [];
    private int _columns;
    private int _differences;
    private int _play;

    protected override string GameId => "logic/spot-difference";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        _found.Clear();
        (var count, _columns, _differences) = Levels[Round];

        var drawn = _things.Draw(count + _differences);
        _left = drawn[..count];
        _right = [.. _left];
        var changed = Chance.Shuffled(Enumerable.Range(0, count)).Take(_differences).ToArray();
        for (var i = 0; i < changed.Length; i++) _right[changed[i]] = drawn[count + i];

        _poses = _left.Select(_ => $"rotate:{Chance.Between(-15, 15)}deg;translate:{Chance.Between(-8, 8)}% {Chance.Between(-8, 8)}%").ToArray();
        Prompt = _differences == 1
            ? "De to billeder er næsten ens. Find den ting, der er anderledes!"
            : $"De to billeder er næsten ens. Find {Danish.Number(_differences)} ting, der er anderledes!";
    }

    private bool IsDifferent(int index) => _left[index] != _right[index];

    private async Task PickAsync(int index)
    {
        if (Locked || _found.Contains(index)) return;
        if (!IsDifferent(index))
        {
            await WrongAsync(index.ToString());
            return;
        }

        _found.Add(index);
        if (_found.Count == _differences)
        {
            await CorrectAsync();
            return;
        }

        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync(Danish.Number(_found.Count));
    }
}
