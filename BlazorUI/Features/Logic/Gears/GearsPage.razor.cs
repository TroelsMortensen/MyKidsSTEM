using BlazorUI.Features.Logic.Gears.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.Gears;

/// <summary>A row of gears with one or two missing. Only the right size reaches the gears on both sides.</summary>
public partial class GearsPage
{
    private const int Small = 8, Medium = 12, Large = 16;
    private const int Height = 2 * (Large * 10 + 10);

    /// <param name="Missing">Never the first or the last, which would fit whatever their size.</param>
    private sealed record Level(int[] Row, int[] Missing, int[] Sizes);

    private static readonly Level[] Levels =
    [
        new([Medium, Small, Medium], [1], [Small, Large]),
        new([Small, Large, Medium], [1], [Medium, Large]),
        new([Small, Medium, Large, Small], [1], [Small, Medium, Large]),
        new([Medium, Large, Small, Medium], [1, 2], [Small, Medium, Large]),
        new([Small, Medium, Large, Small, Medium], [1, 3], [Small, Medium, Large])
    ];

    private readonly List<int> _open = [];
    private readonly HashSet<int> _filled = [];
    private Gear[] _gears = [];
    private int[] _sizes = [];
    private int _play;

    protected override string GameId => "logic/gears";

    private int Width => _gears[^1].X + _gears[^1].Reach;

    protected override void SetupRound()
    {
        _play++;
        var level = Levels[Round];
        var mirrored = Chance.Between(0, 1) == 0;
        _gears = Gear.Row(mirrored ? level.Row.Reverse().ToArray() : level.Row);
        _open.Clear();
        _open.AddRange(level.Missing.Select(at => mirrored ? level.Row.Length - 1 - at : at).Order());
        _filled.Clear();
        _sizes = level.Sizes;
        Prompt = _open.Count == 1 ? "Der mangler et tandhjul! Hvilket passer i hullet?" : "Der mangler to tandhjul! Hvilke passer i hullerne?";
    }

    private static string Colour(int teeth) => teeth switch { Small => "#6fc8ff", Medium => "#8ee07a", _ => "#b69bff" };

    private async Task DropAsync(DropResult drop)
    {
        var at = int.Parse(drop.Target);
        if (Locked || !_open.Contains(at)) return;
        if (_gears[at].Teeth != int.Parse(drop.Item))
        {
            await WrongAsync(drop.Target);
            return;
        }

        _open.Remove(at);
        _filled.Add(at);
        if (_open.Count == 0) await CorrectAsync("Ja! Nu drejer de alle sammen!");
        else await Audio.PlayAsync(Sound.Drop);
    }
}
