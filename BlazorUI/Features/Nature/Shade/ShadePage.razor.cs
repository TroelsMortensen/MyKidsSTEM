using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Nature.Shade;

/// <summary>Move the sun and see the shadow go the other way, long when the sun is low. Nothing is wrong.</summary>
public partial class ShadePage
{
    private const int TreeX = 100;
    private const int Horizon = 84;
    private const double ShadowLength = 36; // when the sun is halfway up
    private const int Close = 9;            // how far the shadow may miss the middle of the dog
    private const int TriesBeforeHint = 3;

    // Where the dog lies, counted from the tree.
    private static readonly int[] Places = [45, -40, 0, 70, -72];

    private double _angle; // of the sun: 0 is sunrise to the right, 90 is noon, 180 is sunset
    private int _dogX;
    private int _tries;
    private int _play;

    protected override string GameId => "nature/shade";

    private double TargetAngle => double.RadiansToDegrees(double.Atan2(ShadowLength, TreeX - _dogX));

    private int ShadowX => (int)double.Round(TreeX - ShadowLength / double.Tan(double.DegreesToRadians(_angle)));

    private (int X, int Y) Sun => SunAt(_angle);

    private bool Struggling => !Locked && _tries >= TriesBeforeHint;

    protected override void SetupRound()
    {
        _play++;
        _tries = 0;
        _dogX = TreeX + Places[Round] + Chance.Between(-3, 3);
        _angle = Places[Round] == 0 ? 35 : 90;
        Prompt = Round == 0
            ? "Puha, hunden har det varmt! Flyt solen, så træets skygge falder på hunden."
            : "Flyt solen, så hunden får skygge!";
    }

    private static (int X, int Y) SunAt(double angle)
    {
        var (sin, cos) = double.SinCos(double.DegreesToRadians(angle));
        return ((int)double.Round(TreeX + 86 * cos), (int)double.Round(Horizon - 70 * sin));
    }

    private async Task MoveSunAsync(DrawEvent draw)
    {
        if (Locked) return;
        var height = double.Max(1, Horizon - draw.Point.Y) / 70;
        _angle = double.Clamp(double.RadiansToDegrees(double.Atan2(height, (draw.Point.X - TreeX) / 86)), 24, 156);
        if (draw.Phase != DrawPhase.End) return;

        if (int.Abs(ShadowX - _dogX) <= Close)
        {
            await CorrectAsync("Ah, dejligt! Nu kan hunden sove i skyggen.");
            return;
        }

        _tries++;
        await Audio.PlayAsync(Sound.Pop);
    }
}
