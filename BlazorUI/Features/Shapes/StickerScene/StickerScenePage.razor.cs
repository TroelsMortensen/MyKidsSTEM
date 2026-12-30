using BlazorUI.Shared.Components;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.StickerScene;

/// <summary>Free play: choose a place and stick things on it. The finger can slide a sticker until it is let go.</summary>
public partial class StickerScenePage
{
    private const int MostStickers = 60;

    private sealed record Scene(string Icon, string Name, string Css, string[] Stickers);

    private sealed class Sticker(string glyph)
    {
        public string Glyph { get; } = glyph;

        /// <summary>Percent of the paper, for the middle of the sticker.</summary>
        public int X { get; set; }
        public int Y { get; set; }
    }

    private static readonly Scene[] Scenes =
    [
        new("🌳", "Engen", "meadow", ["🐮", "🐷", "🐔", "🌳", "🌻", "🏠", "🚜", "☁️", "🦋"]),
        new("🌊", "Havet", "sea", ["🐟", "🐙", "🐳", "🦀", "🐢", "🐚", "⛵", "🦈", "🧜‍♀️"]),
        new("🌙", "Rummet", "space", ["🚀", "🪐", "⭐", "👽", "🛸", "👩‍🚀", "🌍", "☄️", "🤖"]),
        new("❄️", "Sneen", "snow", ["⛄", "🐧", "🎄", "🛷", "🦌", "❄️", "🏠", "⛷️", "🎁"])
    ];

    private readonly List<Sticker> _stickers = [];
    private Scene _scene = Scenes[0];
    private string _chosen = Scenes[0].Stickers[0];
    private Sticker? _held;

    protected override string GameId => "shapes/sticker-scene";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _stickers.Clear();
        _held = null;
        Prompt = "Lav dit eget billede! Vælg et klistermærke, og tryk på billedet.";
    }

    private async Task GoToAsync(Scene scene)
    {
        if (Locked) return;
        _scene = scene;
        _chosen = scene.Stickers[0];
        await Audio.PlayAsync(Sound.Pop);
    }

    private async Task ChooseAsync(string glyph)
    {
        if (Locked) return;
        _chosen = glyph;
        await Audio.PlayAsync(Sound.Pop);
    }

    private async Task PlaceAsync(DrawEvent draw)
    {
        if (Locked) return;
        if (draw.Phase == DrawPhase.Start && _stickers.Count < MostStickers) _stickers.Add(_held = new Sticker(_chosen));
        if (_held is null) return;
        _held.X = int.Clamp((int)(draw.Point.X / 1.6), 4, 96);
        _held.Y = int.Clamp((int)draw.Point.Y, 6, 94);
        if (draw.Phase != DrawPhase.End) return;
        _held = null;
        await Audio.PlayAsync(Sound.Drop);
    }

    private async Task UndoAsync()
    {
        if (Locked || _stickers.Count == 0) return;
        _stickers.RemoveAt(_stickers.Count - 1);
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task DoneAsync() => CorrectAsync("Sikke et flot billede!");
}
