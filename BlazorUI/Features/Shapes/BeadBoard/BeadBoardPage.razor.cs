using BlazorUI.Features.Shapes.BeadBoard.Models;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.BeadBoard;

/// <summary>Copy a bead picture: choose a colour, then tap the pegs. The same colour again takes the bead off.</summary>
public partial class BeadBoardPage
{
    private readonly Deck<BeadPattern>[] _levels;

    private BeadPattern _pattern = BeadPattern.Small[0];
    private char[] _goal = [];
    private char[] _beads = [];
    private char[] _palette = [];
    private char _chosen;
    private int _play;

    public BeadBoardPage()
    {
        var small = new Deck<BeadPattern>(BeadPattern.Small);
        var large = new Deck<BeadPattern>(BeadPattern.Large);
        _levels = [small, small, new(BeadPattern.Medium), large, large];
    }

    protected override string GameId => "shapes/bead-board";

    public override int TotalRounds => _levels.Length;

    protected override void SetupRound()
    {
        _play++;
        _pattern = _levels[Round].Draw();
        _goal = _pattern.Pegs;
        _beads = Enumerable.Repeat(BeadPattern.Empty, _goal.Length).ToArray();

        // The colours in the picture, and after the first round one that is not.
        var used = _goal.Where(bead => bead != BeadPattern.Empty).Distinct().ToArray();
        var extra = Chance.Shuffled(BeadPattern.Colours.Keys.Except(used)).Take(Round == 0 ? 0 : 1);
        _palette = Chance.Shuffled(used.Concat(extra));
        _chosen = _palette[0];
        Prompt = $"Lav {_pattern.Name} med perler, så de to plader er ens!";
    }

    private static string PegClass(char bead) => bead == BeadPattern.Empty ? "peg" : "peg bead";

    private static string BeadStyle(char bead) => bead == BeadPattern.Empty ? "" : $"--bead:{BeadPattern.Colours[bead].Colour}";

    private async Task ChooseAsync(char colour)
    {
        _chosen = colour;
        if (!Locked) await Audio.SpeakAsync(BeadPattern.Colours[colour].Name);
    }

    private async Task PlaceAsync(int peg)
    {
        if (Locked) return;
        var removing = _beads[peg] == _chosen;
        _beads[peg] = removing ? BeadPattern.Empty : _chosen;
        await Audio.PlayAsync(removing ? Sound.Pop : Sound.Drop);
    }

    private Task CheckAsync() => _beads.SequenceEqual(_goal)
        ? CorrectAsync($"Sådan! Du har lavet {_pattern.Name}!")
        : WrongAsync("board");
}
