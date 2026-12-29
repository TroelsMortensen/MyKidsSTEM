using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.Clock;

/// <summary>Whole hours only: first set the short hand, then read it.</summary>
public partial class ClockPage
{
    private const int SettingRounds = 3;
    private const int Noon = 12;

    // Percent from the left and the top of the face, for 1 to 12.
    private static readonly (int X, int Y)[] Places =
        [(70, 15), (85, 30), (90, 50), (85, 70), (70, 85), (50, 90), (30, 85), (15, 70), (10, 50), (15, 30), (30, 15), (50, 10)];

    // Never twelve, where the hand waits before it is set.
    private readonly Deck<(int Hour, string Glyph, string Line)> _moments = new(
    [
        (7, "⏰", "vi skal op"), (8, "🎒", "vi skal i børnehave"), (10, "🧸", "vi leger"), (11, "🍞", "vi spiser frokost"),
        (2, "🍎", "vi spiser frugt"), (3, "⚽", "vi spiller bold"), (4, "🏠", "vi er hjemme igen"), (5, "🍳", "vi laver mad"),
        (6, "🍝", "vi spiser aftensmad")
    ]);

    private int[] _options = [];
    private string _glyph = "";
    private string _line = "";
    private int _hour;
    private int _hand;

    protected override string GameId => "math/clock";

    public override int TotalRounds => 6;

    private bool Setting => Round < SettingRounds;

    protected override void SetupRound()
    {
        (_hour, _glyph, _line) = _moments.Draw();
        _hand = Setting ? Noon : _hour;
        _options = Chance.Options(_hour, Enumerable.Range(1, 12), Round < 5 ? 3 : 4);
        Prompt = Setting
            ? $"Klokken er {Danish.Number(_hour)}, og {_line}. Hvor skal den lille viser pege hen?"
            : "Se på den lille viser. Hvad er klokken?";
    }

    private async Task SetAsync(int hour)
    {
        if (Locked || !Setting) return;
        _hand = hour;
        if (hour == _hour)
        {
            await CorrectAsync($"Ja! Klokken er {Danish.Number(_hour)}!");
            return;
        }

        await WrongAsync(hour.ToString());
        if (!Locked && _hand == hour) _hand = Noon;
    }

    private Task ReadAsync(int option) => option == _hour
        ? CorrectAsync($"Ja! Klokken er {Danish.Number(_hour)}, og {_line}!")
        : WrongAsync(option.ToString());
}
