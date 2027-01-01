using BlazorUI.Features.Shapes.ColourByLetter.Models;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.ColourByLetter;

/// <summary>Like colour by number, but the fields hold letters, including Æ, Ø and Å.</summary>
public partial class ColourByLetterPage
{
    private Lettering _picture = Lettering.All[0];
    private bool[] _painted = [];
    private char _paint;
    private int _play;

    protected override string GameId => "shapes/colour-by-letter";

    public override int TotalRounds => Lettering.All.Count;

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
        _picture = Lettering.All[Round];
        _painted = new bool[_picture.Regions.Length];
        _paint = _picture.Letters[0];
        Prompt = "Mal efter bogstaverne! Vælg en farve, og tryk på det samme bogstav i billedet.";
    }

    private async Task ChooseAsync(char letter)
    {
        if (Locked) return;
        _paint = letter;
        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync($"{Danish.Letter(letter.ToString())}. {Lettering.Paints[letter].Name}!");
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
