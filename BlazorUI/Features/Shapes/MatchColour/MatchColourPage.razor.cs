using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.MatchColour;

/// <summary>
/// Mix exactly the colour that is shown. It may take two drops of one paint and one of another.
/// It counts as a mistake only when the cauldron is full and the colour is still another one.
/// </summary>
public partial class MatchColourPage
{
    private const int Room = 6;

    private static readonly string[][] Levels =
    [
        ["ry", "yb", "rb", "rw", "bw"],
        ["rry", "ybb", "yyb", "rww", "bww"],
        ["ryw", "ybw", "rbw", "ryb"],
        ["rryw", "ybbw", "rbww", "yybw"],
        ["rbbw", "ryyw", "ybbk", "rrbk", "rybw"]
    ];

    private string _target = "ry";
    private string _drops = "";
    private bool _settling;
    private int _play;

    protected override string GameId => "shapes/match-colour";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        _drops = "";
        _settling = false;
        _target = Chance.Shuffled(Levels[Round])[0];
        Prompt = "Kan du blande præcis den samme farve?";
    }

    private async Task PourAsync(Paint paint)
    {
        if (Locked || _settling || _drops.Length >= Room) return;
        _drops += paint.Code;
        await Audio.PlayAsync(Sound.Splash);
        await CompareAsync();
        if (Locked || _drops.Length < Room) return;

        _settling = true;
        await PauseAsync(700);
        await WrongAsync("pot");
        _drops = "";
        _settling = false;
    }

    private async Task RemoveAsync(int place)
    {
        if (Locked || _settling) return;
        _drops = _drops.Remove(place, 1);
        await Audio.PlayAsync(Sound.Pop);
        await CompareAsync();
    }

    private async Task CompareAsync()
    {
        if (_drops.Length > 0 && PaintMixer.LooksLike(_drops, _target))
            await CorrectAsync($"Ja! Det er {PaintMixer.NameOf(_target)}!");
    }

    private async Task EmptyAsync()
    {
        if (Locked || _settling) return;
        _drops = "";
        await Audio.PlayAsync(Sound.Drop);
    }
}
