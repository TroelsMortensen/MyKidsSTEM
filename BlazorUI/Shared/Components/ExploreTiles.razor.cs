using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

/// <summary>
/// Free exploration: tap a symbol to hear it and see it in a new font. Done once every tile has been heard.
/// Give it a <c>@key</c> per round.
/// </summary>
public partial class ExploreTiles
{
    private static readonly string[] Pastels =
        ["#fff3b8", "#ffdcec", "#dff5d8", "#d9efff", "#e9dfff", "#ffe5d0", "#d6f7f0"];

    private Tile[] _tiles = [];
    private bool _done;

    [Inject] private AudioService Audio { get; set; } = null!;

    [Parameter, EditorRequired] public IReadOnlyList<string> Symbols { get; set; } = [];
    [Parameter, EditorRequired] public Func<string, string> Speak { get; set; } = null!;

    /// <summary>Letters show both cases together, for example <c>A a</c>.</summary>
    [Parameter] public bool VaryCase { get; set; }

    [Parameter] public EventCallback OnAllHeard { get; set; }

    protected override void OnInitialized() =>
        _tiles = Symbols.Select((symbol, i) => new Tile(symbol, Pastels[i % Pastels.Length], VaryCase)).ToArray();

    private async Task TapAsync(Tile tile)
    {
        tile.Heard = true;
        tile.Taps++;
        tile.Font = Chance.NextFont(tile.Font);
        if (VaryCase)
        {
            tile.Shown = BothCases(tile.Symbol);
            tile.Background = Pastels[Random.Shared.Next(Pastels.Length)];
        }

        var speaking = Audio.SpeakAsync(Speak(tile.Symbol));
        if (_done || !_tiles.All(t => t.Heard)) return;
        _done = true;
        await speaking;
        await OnAllHeard.InvokeAsync();
    }

    private static string BothCases(string symbol) => $"{symbol} {symbol.ToLowerInvariant()}";

    private sealed class Tile(string symbol, string background, bool bothCases)
    {
        public string Symbol { get; } = symbol;
        public string Shown { get; set; } = bothCases ? BothCases(symbol) : symbol;
        public string Background { get; set; } = background;
        public int Font { get; set; } = Chance.NextFont();
        public int Taps { get; set; }
        public bool Heard { get; set; }
    }
}
