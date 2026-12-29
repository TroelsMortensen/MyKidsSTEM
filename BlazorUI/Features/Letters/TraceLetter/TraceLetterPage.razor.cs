using BlazorUI.Features.Letters.TraceLetter.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.TraceLetter;

/// <summary>
/// The child pulls a little sun along each stroke. Straying off the line simply stops the sun,
/// and lifting the finger keeps the progress, so there is no way to do it wrong.
/// </summary>
public partial class TraceLetterPage
{
    private const double Reach = 13; // how far from the line a finger may be, in viewBox units

    // Straight letters first, then slanted, round and mixed ones.
    private static readonly string[] Levels = ["LTIHEFVX", "ANMZKYW", "OCUDPJ", "SBRGQÆØÅ"];

    private LetterShape _letter = LetterShape.For("L");
    private DrawPoint _finger;
    private int _stroke;
    private int _reached;
    private int _play;

    protected override string GameId => "letters/trace-letter";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        _stroke = 0;
        _reached = 0;
        var symbols = Levels[Round];
        _letter = LetterShape.For(symbols[Chance.Between(0, symbols.Length - 1)].ToString());
        Prompt = $"Skriv bogstavet {Danish.Letter(_letter.Symbol)}! Træk solen med fingeren.";
    }

    private static string Points(IEnumerable<DrawPoint> points) => string.Join(' ', points);

    private async Task TraceAsync(DrawEvent draw)
    {
        if (Locked || _stroke >= _letter.Strokes.Count) return;

        var from = draw.Phase == DrawPhase.Start ? draw.Point : _finger;
        _finger = draw.Point;

        foreach (var point in from.StepsTo(draw.Point, 3))
        {
            var stroke = _letter.Strokes[_stroke];
            while (_reached < stroke.Count - 1 && stroke[_reached + 1].DistanceTo(point) <= Reach) _reached++;
            if (_reached < stroke.Count - 1) continue;

            _stroke++;
            _reached = 0;
            if (_stroke == _letter.Strokes.Count)
            {
                await CorrectAsync($"{Danish.Letter(_letter.Symbol)}! {Danish.Praise()}");
                return;
            }

            await Audio.PlayAsync(Sound.Pop);
            return; // the next stroke starts with the next movement
        }
    }
}
