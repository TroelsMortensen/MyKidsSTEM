using BlazorUI.Features.Math.DotToDot.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.DotToDot;

/// <summary>Connect the numbers in order, by tapping them or by pulling a finger from one to the next.</summary>
public partial class DotToDotPage
{
    private const double Reach = 9; // how close to a dot the finger must come

    private readonly Deck<DotPicture>[] _levels;

    private DotPicture _picture = DotPicture.Few[0];
    private DrawPoint _finger;
    private int _connected;
    private int _play;

    public DotToDotPage()
    {
        var many = new Deck<DotPicture>(DotPicture.Many);
        _levels = [new(DotPicture.Few), new(DotPicture.Some), new(DotPicture.More), many, many];
    }

    protected override string GameId => "math/dot-to-dot";

    public override int TotalRounds => _levels.Length;

    protected override void SetupRound()
    {
        _play++;
        _connected = 0;
        _picture = _levels[Round].Draw();
        Prompt = "Tegn fra tal til tal! Begynd med en.";
    }

    private async Task DrawAsync(DrawEvent draw)
    {
        if (Locked || draw.Phase == DrawPhase.End) return;

        var from = draw.Phase == DrawPhase.Start ? draw.Point : _finger;
        _finger = draw.Point;
        var before = _connected;
        foreach (var point in from.StepsTo(draw.Point, Reach / 3))
            if (_connected < _picture.Dots.Length && _picture.Dots[_connected].DistanceTo(point) <= Reach)
                _connected++;

        if (_connected == _picture.Dots.Length)
        {
            await CorrectAsync($"{Danish.Number(_connected)}! Det er {_picture.Name}!");
        }
        else if (_connected > before)
        {
            await Audio.PlayAsync(Sound.Step);
            _ = Audio.SpeakAsync(Danish.Number(_connected));
        }
        else if (draw.Phase == DrawPhase.Start)
        {
            // Only a touch can be wrong. A finger on its way may pass over any dot.
            var touched = Array.FindIndex(_picture.Dots, dot => dot.DistanceTo(draw.Point) <= Reach);
            if (touched > _connected) await WrongAsync(touched.ToString());
        }
    }
}
