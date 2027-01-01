using BlazorUI.Features.Shapes.ColouringBook.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.ColouringBook;

/// <summary>Colour in a drawing in any colours. When every part has one, the drawing can be finished, and its name is said.</summary>
public partial class ColouringBookPage
{
    private const string Blank = "#ffffff";

    private static readonly (string Name, string Colour)[] Crayons =
    [
        ("Rød", "#ef4444"), ("Orange", "#ff8f3d"), ("Gul", "#ffd21f"), ("Grøn", "#4cbf5a"), ("Lyseblå", "#7ccbff"),
        ("Blå", "#2f6fe0"), ("Lilla", "#9a5fe0"), ("Lyserød", "#ff9fc8"), ("Brun", "#a8703c"), ("Grå", "#8d93a8")
    ];

    private Drawing _page = Drawing.All[0];
    private string[] _fills = [];
    private string _colour = Crayons[0].Colour;
    private int _play;

    protected override string GameId => "shapes/colouring-book";

    public override int TotalRounds => Drawing.All.Count;

    protected override void SetupRound()
    {
        _play++;
        _page = Drawing.All[Round];
        _fills = Enumerable.Repeat(Blank, _page.Areas.Length).ToArray();
        Prompt = "Farvelæg billedet! Du bestemmer selv farverne.";
    }

    private async Task ChooseAsync(string name, string colour)
    {
        _colour = colour;
        if (!Locked) await Audio.SpeakAsync(name);
    }

    private async Task FillAsync(int area)
    {
        if (Locked) return;
        _fills[area] = _colour;
        await Audio.PlayAsync(Sound.Splash);
    }

    private Task FinishPageAsync() => CorrectAsync($"Hvor flot! Det er {_page.Name}!");
}
