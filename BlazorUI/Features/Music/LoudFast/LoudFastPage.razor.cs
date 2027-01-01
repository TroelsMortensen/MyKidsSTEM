using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.LoudFast;

/// <summary>Hear a short tune, then make it louder or softer, faster or slower, and match the asked-for way.</summary>
public partial class LoudFastPage
{
    private static readonly int[] Tune = [0, 2, 4, 2, 0];

    private static readonly (string Prompt, bool Loud, bool Fast)[] Rounds =
    [
        ("Spil melodien højt!", true, false),
        ("Spil melodien stille!", false, false),
        ("Spil melodien hurtigt!", true, true),
        ("Spil melodien langsomt!", true, false),
        ("Spil melodien stille og langsomt!", false, false)
    ];

    private bool _loud = true;
    private bool _fast;
    private bool _wantLoud;
    private bool _wantFast;
    private bool _playing;
    private int _lit = -1;

    protected override string GameId => "music/loud-fast";

    public override int TotalRounds => Rounds.Length;

    protected override void SetupRound()
    {
        (_wantLoud, _wantFast) = (Rounds[Round].Loud, Rounds[Round].Fast);
        _loud = true;
        _fast = false;
        _lit = -1;
        Prompt = Rounds[Round].Prompt;
    }

    private async Task PlayAsync()
    {
        if (_playing || Locked) return;
        _playing = true;
        var volume = _loud ? 1d : 0.28;
        var wait = _fast ? 180 : 420;
        var length = _fast ? 220 : 480;
        foreach (var key in Tune)
        {
            _lit = key;
            StateHasChanged();
            await Audio.NoteAsync("piano", PianoKeys.All[key].Frequency, length, volume);
            await PauseAsync(wait);
        }

        _lit = -1;
        _playing = false;
        StateHasChanged();
    }

    private Task CheckAsync() => _loud == _wantLoud && _fast == _wantFast
        ? CorrectAsync("Ja! Sådan skulle det lyde!")
        : WrongAsync("play");
}
