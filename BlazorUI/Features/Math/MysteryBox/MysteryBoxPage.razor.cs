using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.MysteryBox;

/// <summary>Balls drop into a closed box one at a time. How many are in there? The count has to be kept in the head.</summary>
public partial class MysteryBoxPage
{
    // How many red balls, then how many blue ones.
    private static readonly (int Min, int Max, int Blue)[] Levels = [(2, 3, 0), (3, 4, 0), (2, 3, 1), (2, 4, 2), (3, 5, 3)];

    private int[] _options = [];
    private int _red;
    private int _blue;
    private int _falling; // the ball in the air, counted from one, or zero
    private bool _pouring;

    protected override string GameId => "math/mystery-box";

    private int Total => _red + _blue;

    protected override void SetupRound()
    {
        (var min, var max, _blue) = Levels[Round];
        _red = Chance.Between(min, max);
        _options = Chance.Options(Total, Enumerable.Range(int.Max(1, Total - 2), 5), Round < 2 ? 3 : 4);
        _falling = 0;
        _pouring = true; // no answers before the balls have fallen
        Prompt = "Tæl kuglerne, når de falder ned i kassen!";
    }

    protected override Task AfterPromptAsync()
    {
        _pouring = false;
        return PourAsync();
    }

    private string Colour(int ball) => ball < _red ? "#ff5d5d" : "#3f9bf0";

    private async Task PourAsync()
    {
        if (_pouring || Locked) return;
        _pouring = true;
        _falling = 0;
        await Audio.StopSpeechAsync();
        StateHasChanged();
        await PauseAsync(300);

        for (var ball = 1; ball <= Total; ball++)
        {
            if (ball == _red + 1) await PauseAsync(700);
            if (Lifetime.IsCancellationRequested) return;
            _falling = ball;
            StateHasChanged();
            await PauseAsync(520);
            await Audio.PlayAsync(Sound.Drop);
            await PauseAsync(380);
        }

        _falling = 0;
        _pouring = false;
        Prompt = "Hvor mange kugler er der i kassen?";
        StateHasChanged();
        _ = SayPromptAsync();
    }

    private Task PickAsync(int option) => option == Total
        ? CorrectAsync(_blue == 0
            ? $"Ja! Der er {Danish.Number(Total)} kugler!"
            : $"Ja! {Danish.Number(_red)} og {Danish.Number(_blue)} er {Danish.Number(Total)}!")
        : WrongAsync(option.ToString());
}
