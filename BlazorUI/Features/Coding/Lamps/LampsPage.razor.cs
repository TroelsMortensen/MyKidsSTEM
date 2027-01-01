using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.Lamps;

/// <summary>Each switch turns several lamps on or off at once. Get them all to shine. There is no wrong press.</summary>
public partial class LampsPage
{
    private const int Patience = 10; // presses before the hint

    private static readonly string[] Lights = ["#ff6b6b", "#ffc91f", "#4cc46a", "#4aa3f5", "#b06cf0"];

    // Lamps, switches, and how many switches have to be pressed.
    private static readonly (int Lamps, int Switches, int Needed)[] Levels = [(3, 3, 1), (3, 3, 2), (4, 4, 2), (4, 4, 3), (5, 5, 3)];

    private readonly HashSet<int> _missing = []; // pressing exactly these lights every lamp
    private int[][] _switches = [];
    private bool[] _pressed = [];
    private bool[] _on = [];
    private int _presses;

    protected override string GameId => "coding/lamps";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        var (lamps, switches, needed) = Levels[Round];
        _presses = 0;
        _pressed = new bool[switches];
        do
        {
            _switches = Enumerable.Range(0, switches)
                .Select(_ => Chance.Shuffled(Enumerable.Range(0, lamps))[..Chance.Between(1, lamps - 1)].Order().ToArray())
                .ToArray();
            // Start from every lamp shining, and press the switches that the child must press again.
            _on = Enumerable.Repeat(true, lamps).ToArray();
            _missing.Clear();
            foreach (var index in Chance.Shuffled(Enumerable.Range(0, switches)).Take(needed))
            {
                _missing.Add(index);
                Toggle(index);
            }
        } while (_on.Count(on => !on) < 2 || _switches.DistinctBy(wires => string.Join(',', wires)).Count() < switches);

        Prompt = "Tænd alle lamperne! Prikkerne på kontakten viser, hvilke lamper den skifter.";
    }

    private void Toggle(int index)
    {
        foreach (var lamp in _switches[index]) _on[lamp] = !_on[lamp];
    }

    private async Task PressAsync(int index)
    {
        if (Locked) return;
        _presses++;
        _pressed[index] = !_pressed[index];
        Toggle(index);
        if (!_missing.Remove(index)) _missing.Add(index);
        if (_on.All(on => on))
        {
            await CorrectAsync("Hvor det lyser!");
            return;
        }

        await Audio.PlayAsync(Sound.Pop);
    }
}
