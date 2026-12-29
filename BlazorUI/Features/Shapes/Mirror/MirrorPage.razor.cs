using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.Mirror;

public partial class MirrorPage
{
    private const int Rows = 4;
    private const int Columns = 3;

    private static readonly int[] SpotCounts = [1, 2, 3, 4, 5];

    private static readonly (int Row, int Column)[] Cells =
        (from row in Enumerable.Range(0, Rows) from column in Enumerable.Range(0, Columns) select (row, column)).ToArray();

    private readonly Deck<string> _colours = new(["#f2609f", "#2f98ea", "#ff8f3d", "#8a63f0", "#35b96a"]);
    private readonly HashSet<(int Row, int Column)> _painted = [];
    private HashSet<(int Row, int Column)> _pattern = [];
    private string _colour = "";

    protected override string GameId => "shapes/mirror";

    protected override void SetupRound()
    {
        _painted.Clear();
        _colour = _colours.Draw();
        _pattern = Chance.Shuffled(Cells).Take(SpotCounts[Round]).ToHashSet();
        Prompt = "Mal den anden vinge, så de to vinger er ens!";
    }

    private static (int Row, int Column) Mirrored((int Row, int Column) cell) => (cell.Row, Columns - 1 - cell.Column);

    private async Task ToggleAsync((int Row, int Column) cell)
    {
        if (Locked) return;
        if (!_painted.Remove(cell)) _painted.Add(cell);
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync() => _pattern.Select(Mirrored).ToHashSet().SetEquals(_painted)
        ? CorrectAsync("Sikke en flot sommerfugl!")
        : WrongAsync("wing");
}
