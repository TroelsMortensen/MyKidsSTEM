using BlazorUI.Features.Shapes.BuildPicture.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.BuildPicture;

public partial class BuildPicturePage
{
    private readonly Deck<Picture> _pictures = new(Picture.All);
    private readonly HashSet<string> _placed = [];
    private Picture _picture = Picture.All[0];
    private Part[] _pieces = [];
    private int _play;

    protected override string GameId => "shapes/build-picture";

    public override int TotalRounds => 4;

    private string? NextPart => _pieces.FirstOrDefault(part => !_placed.Contains(part.Id))?.Id;

    protected override void SetupRound()
    {
        _play++;
        _placed.Clear();
        _picture = _pictures.Draw();
        _pieces = Chance.Shuffled(_picture.Parts);
        Prompt = $"Byg {_picture.Name}! Læg brikkerne på plads.";
    }

    private static string Size(Part part) => $"width:calc({part.Width} * var(--unit));height:calc({part.Height} * var(--unit))";

    private static string Place(Part part) => $"{Size(part)};left:calc({part.X} * var(--unit));top:calc({part.Y} * var(--unit))";

    private async Task PlaceAsync(DropResult drop)
    {
        if (Locked || _placed.Contains(drop.Target)) return;
        if (drop.Item != drop.Target)
        {
            await WrongAsync(drop.Target);
            return;
        }

        _placed.Add(drop.Target);
        await Audio.PlayAsync(Sound.Drop);
        if (_placed.Count == _picture.Parts.Length) await CorrectAsync($"Du har bygget {_picture.Name}! {Danish.Praise()}");
    }
}
