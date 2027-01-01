using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.ColourCauldron;

/// <summary>Pour up to eight drops of five paints and see what happens. Every new colour goes on the shelf. Nothing is wrong.</summary>
public partial class ColourCauldronPage
{
    private const int Room = 8;
    private const int Wanted = 8;

    private readonly List<(string Name, string Colour)> _found = [];
    private string _drops = "";
    private int _play;

    protected override string GameId => "shapes/colour-cauldron";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _play++;
        _drops = "";
        _found.Clear();
        Prompt = $"Bland farver i gryden! Kan du finde {Danish.Number(Wanted)} nye farver?";
    }

    private async Task PourAsync(Paint paint)
    {
        if (Locked) return;
        if (_drops.Length >= Room)
        {
            _ = Audio.SpeakAsync("Gryden er fuld! Tøm den med svampen.");
            return;
        }

        _drops += paint.Code;
        await Audio.PlayAsync(Sound.Splash);
        await LookAsync();
    }

    private async Task RemoveAsync(int place)
    {
        if (Locked) return;
        _drops = _drops.Remove(place, 1);
        await Audio.PlayAsync(Sound.Pop);
        if (_drops.Length > 0) await LookAsync();
    }

    private async Task EmptyAsync()
    {
        if (Locked) return;
        _drops = "";
        await Audio.PlayAsync(Sound.Drop);
    }

    /// <summary>Names the colour, and puts it on the shelf when it is a new one.</summary>
    private async Task LookAsync()
    {
        var name = PaintMixer.NameOf(_drops);
        var isNew = PaintMixer.Paints.All(paint => paint.Name != name) && _found.All(colour => colour.Name != name);
        if (isNew) _found.Add((name, PaintMixer.Mix(_drops)));

        if (_found.Count == Wanted && isNew)
            await CorrectAsync($"{name}! Nu er hylden fuld af farver!");
        else
            _ = Audio.SpeakAsync(isNew ? $"En ny farve! {name}!" : name);
    }
}
