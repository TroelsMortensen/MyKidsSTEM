using BlazorUI.Features.Logic.Pipes.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.Pipes;

/// <summary>Turn the pipes until the water reaches the plant. No turn is wrong, so the hint comes after many turns instead.</summary>
public partial class PipesPage
{
    private static readonly (int Rows, int Columns, bool Spares)[] Levels =
        [(2, 2, false), (2, 3, false), (3, 3, false), (3, 4, false), (3, 5, true)];

    private PipeGrid _grid = null!;
    private HashSet<(int Row, int Column)> _wet = [];
    private int _turns;
    private int _play;

    protected override string GameId => "logic/pipes";

    private bool ShowWay => !Locked && _turns > 4 * _grid.Rows * _grid.Columns;

    protected override void SetupRound()
    {
        _play++;
        _turns = 0;
        var (rows, columns, spares) = Levels[Round];
        _grid = new PipeGrid(rows, columns, spares);
        _wet = _grid.Flow().Wet;
        Prompt = "Planten er tørstig! Tryk på rørene, og drej dem, så vandet kan løbe hen til den.";
    }

    private static string Shape(Pipe pipe) => pipe.Bend ? "M50 0 V34 Q50 50 66 50 H100" : "M0 50 H100";

    private async Task TurnAsync(Pipe pipe)
    {
        if (Locked) return;
        _turns++;
        pipe.Turns++;
        var before = _wet.Count;
        (_wet, var arrives) = _grid.Flow();
        await Audio.PlayAsync(_wet.Count > before ? Sound.Splash : Sound.Pop);
        if (arrives) await CorrectAsync("Ja! Nu får planten vand!");
    }
}
