using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.ColourMixer;

public partial class ColourMixerPage
{
    private sealed record Paint(string Id, string Name, string Colour);

    private sealed record Mix(string First, string Second, string Name, string Colour)
    {
        public bool Uses(string paint) => paint == First || paint == Second;
        public bool IsMadeFrom(string a, string b) => (a == First && b == Second) || (a == Second && b == First);
    }

    private static readonly Paint[] Paints =
    [
        new("red", "rød", "#f23c3c"), new("yellow", "gul", "#ffd92e"),
        new("blue", "blå", "#2b6fe8"), new("white", "hvid", "#ffffff")
    ];

    private static readonly Mix[] Targets =
    [
        new("red", "yellow", "orange", "#ff962b"), new("yellow", "blue", "grøn", "#3dbb4f"),
        new("red", "blue", "lilla", "#8b45c9"), new("red", "white", "lyserød", "#ff9fbd"),
        new("blue", "white", "lyseblå", "#93c8ff")
    ];

    // Mixes a child can make that are never asked for.
    private static readonly Mix PaleYellow = new("yellow", "white", "lysegul", "#fff3a3");

    private readonly Deck<Mix> _deck = new(Targets);
    private readonly List<Paint> _poured = [];
    private Mix _target = Targets[0];
    private bool _settling;
    private int _play;

    protected override string GameId => "shapes/colour-mixer";

    private string PotColour => _poured.Count switch
    {
        0 => "transparent",
        1 => _poured[0].Colour,
        _ => Blend(_poured[0], _poured[1])
    };

    protected override void SetupRound()
    {
        _play++;
        _poured.Clear();
        _settling = false;
        _target = _deck.Draw();
        Prompt = $"Bland to farver, så det bliver {_target.Name}!";
    }

    private static string Blend(Paint a, Paint b) => a == b
        ? a.Colour
        : Targets.Append(PaleYellow).First(mix => mix.IsMadeFrom(a.Id, b.Id)).Colour;

    private async Task PourAsync(DropResult drop)
    {
        if (Locked || _settling) return;
        var paint = Paints.First(p => p.Id == drop.Item);
        _poured.Add(paint);
        await Audio.PlayAsync(Sound.Splash);

        if (_poured.Count < 2)
        {
            _ = Audio.SpeakAsync(paint.Name);
            return;
        }

        // Let the child see what the mix became before saying whether it matches.
        _settling = true;
        StateHasChanged();
        await PauseAsync(700);

        if (_target.IsMadeFrom(_poured[0].Id, _poured[1].Id))
        {
            await CorrectAsync($"{_poured[0].Name} og {_poured[1].Name} bliver {_target.Name}!");
            return;
        }

        await WrongAsync("pot");
        _poured.Clear();
        _settling = false;
    }
}
