using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.Origami;

/// <summary>Three paper folds: square to triangle to a hat or a boat. Tap to fold.</summary>
public partial class OrigamiPage
{
    private static readonly (string Goal, string Glyph)[] Makes = [("en hat", "🎩"), ("en båd", "⛵"), ("et fly", "✈️"), ("en hat", "🧢"), ("en båd", "🛶")];

    private int _step;
    private int _play;

    protected override string GameId => "shapes/origami";

    public override int TotalRounds => Makes.Length;

    private string Paper => _step switch { 0 => "⬜", 1 => "🔺", 2 => "📄", _ => Makes[Round].Glyph };

    protected override void SetupRound()
    {
        _play++;
        _step = 0;
        Prompt = $"Fold papiret, så det bliver {Makes[Round].Goal}!";
    }

    private async Task FoldAsync()
    {
        if (Locked || _step >= 3) return;
        _step++;
        await Audio.PlayAsync(Sound.Pop);
        if (_step == 3) await CorrectAsync($"Flot! Det blev {Makes[Round].Goal}!");
    }
}
