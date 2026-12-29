using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.BySize;

public partial class BySizePage
{
    // How many animals, how big the smallest is, and how much each grows, in --unit (about 1% of the screen's height).
    // The largest must stay below about 25, since shelf and animals share the height.
    private static readonly (int Count, int Smallest, int Growth)[] Levels = [(3, 8, 8), (3, 10, 6), (4, 8, 5), (5, 7, 4), (6, 4, 4)];

    private readonly Deck<string> _animals = new(["🐻", "🐘", "🐧", "🐢", "🐸", "🐶", "🐤"]);
    private int[] _sizes = [];
    private string _animal = "";
    private int _count;
    private int _smallest;
    private int _growth;
    private int _placed;
    private int _play;

    protected override string GameId => "logic/by-size";

    protected override void SetupRound()
    {
        _play++;
        _placed = 0;
        (_count, _smallest, _growth) = Levels[Round];
        _animal = _animals.Draw();
        _sizes = Chance.Scrambled(Enumerable.Range(0, _count).ToArray());
        Prompt = "Tryk på den mindste først, og slut med den største!";
    }

    private string Glyph(int size) => $"calc({_smallest + size * _growth} * var(--unit))";

    private async Task PickAsync(int size)
    {
        if (Locked || size < _placed) return;
        if (size != _placed)
        {
            await WrongAsync(size.ToString());
            return;
        }

        _placed++;
        await Audio.PlayAsync(Sound.Drop);
        if (_placed == _count) await CorrectAsync();
    }
}
