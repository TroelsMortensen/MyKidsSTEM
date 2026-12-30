using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.TurnTiles;

/// <summary>A picture cut into tiles that have been turned. Tap a tile to turn it a quarter; nothing is wrong.</summary>
public partial class TurnTilesPage
{
    private static readonly (int Columns, int Rows)[] Levels = [(2, 1), (2, 2), (3, 2), (3, 3)];

    /// <param name="Sky">In both upper corners, so that every tile has something on it.</param>
    /// <param name="Ground">In both lower corners.</param>
    private readonly Deck<(string Main, string Sky, string Ground)> _pictures = new(
    [
        ("🐘", "☁️", "🌿"), ("🏠", "☁️", "🌷"), ("🚜", "☁️", "🌾"), ("🦁", "☁️", "🌿"), ("🐮", "☁️", "🌼"),
        ("🚂", "☁️", "🌷"), ("🦖", "☁️", "🌴"), ("🐶", "☁️", "🌼"), ("🚒", "☁️", "🌳")
    ]);

    private (string Main, string Sky, string Ground) _picture;
    private int[] _turns = []; // quarter turns, only ever growing so that a tile always turns the same way
    private int _columns;
    private int _rows;
    private int _taps;
    private int _play;

    protected override string GameId => "shapes/turn-tiles";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        _taps = 0;
        (_columns, _rows) = Levels[Round];
        _picture = _pictures.Draw();
        _turns = Enumerable.Range(0, _columns * _rows).Select(_ => Chance.Between(1, 3)).ToArray();
        // In a big picture a few tiles are right from the start, as something to go by.
        if (_turns.Length > 4) foreach (var tile in Chance.Shuffled(Enumerable.Range(0, _turns.Length)).Take(_turns.Length / 3)) _turns[tile] = 0;
        Prompt = Round == 0 ? "Billedet er blevet rodet. Tryk på brikkerne, så de drejer!" : "Drej brikkerne, så billedet passer!";
    }

    /// <summary>After far more turns than needed the tiles that are still wrong light up.</summary>
    private bool Glows(int tile) => !Locked && _taps > _turns.Length * 3 && _turns[tile] % 4 != 0;

    private async Task TurnAsync(int tile)
    {
        if (Locked) return;
        _taps++;
        _turns[tile]++;
        if (_turns.All(turn => turn % 4 == 0)) await CorrectAsync("Flot! Nu passer billedet!");
        else await Audio.PlayAsync(Sound.Pop);
    }
}
