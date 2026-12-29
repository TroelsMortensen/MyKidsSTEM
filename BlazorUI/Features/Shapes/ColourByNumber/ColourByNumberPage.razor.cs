using BlazorUI.Features.Shapes.ColourByNumber.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.ColourByNumber;

/// <summary>Choose a paint, then tap every place with the same number. A picture appears.</summary>
public partial class ColourByNumberPage
{
    private Colouring _picture = Colouring.All[0];
    private bool[] _painted = [];
    private int _paint;
    private int _play;

    protected override string GameId => "shapes/colour-by-number";

    public override int TotalRounds => Colouring.All.Count;

    /// <summary>A place still to paint, preferably with the chosen paint; -1 when the picture is done.</summary>
    private int NextRegion
    {
        get
        {
            var same = Array.FindIndex(_picture.Regions, region => region.Paint == _paint && !_painted[Array.IndexOf(_picture.Regions, region)]);
            return same >= 0 ? same : Array.IndexOf(_painted, false);
        }
    }

    protected override void SetupRound()
    {
        _play++;
        _picture = Colouring.All[Round];
        _painted = new bool[_picture.Regions.Length];
        _paint = _picture.Numbers[0];
        Prompt = "Mal efter tallene! Vælg en farve, og tryk på det samme tal i billedet.";
    }

    private async Task ChooseAsync(int number)
    {
        if (Locked) return;
        _paint = number;
        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync($"{number}. {Colouring.Paints[number].Name}!");
    }

    private async Task PaintAsync(int index)
    {
        if (Locked || _painted[index]) return;
        if (_picture.Regions[index].Paint != _paint)
        {
            await WrongAsync(_paint.ToString());
            return;
        }

        _painted[index] = true;
        await Audio.PlayAsync(Sound.Splash);
        if (_painted.All(painted => painted)) await CorrectAsync($"Flot! Det er {_picture.Name}!");
    }
}
