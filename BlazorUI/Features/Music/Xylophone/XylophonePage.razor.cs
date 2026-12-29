namespace BlazorUI.Features.Music.Xylophone;

/// <summary>Free play at any time; pick a song and the glowing bar shows which note comes next.</summary>
public partial class XylophonePage
{
    private sealed record Song(string Name, string Glyph, int[] Notes);

    private static readonly (string Colour, double Frequency)[] Bars =
    [
        ("#f0504f", 523.25), ("#ff8f3d", 587.33), ("#ffd23d", 659.25), ("#6fd05f", 698.46),
        ("#35b9a6", 783.99), ("#3f9bf0", 880.00), ("#6d6af0", 987.77), ("#c45fe0", 1046.50)
    ];

    private static readonly Song[] Songs =
    [
        new("Blinke, blinke, stjerne lille", "🌟", [0, 0, 4, 4, 5, 5, 4, 3, 3, 2, 2, 1, 1, 0]),
        new("Mester Jakob", "🔔", [0, 1, 2, 0, 0, 1, 2, 0, 2, 3, 4, 2, 3, 4])
    ];

    private Song? _song;
    private int _position;

    protected override string GameId => "music/xylophone";

    public override int TotalRounds => 1;

    private int NextBar => _song is null || Locked || _position >= _song.Notes.Length ? -1 : _song.Notes[_position];

    protected override void SetupRound()
    {
        _song = null;
        _position = 0;
        Prompt = "Spil på xylofonen! Vælg en sang, hvis du vil.";
    }

    private void ChooseSong(Song song)
    {
        if (Locked) return;
        _song = song == _song ? null : song;
        _position = 0;
    }

    private async Task StrikeAsync(int bar)
    {
        if (Locked) return;
        var right = bar == NextBar;
        if (right) _position++;
        await Audio.ToneAsync(Bars[bar].Frequency, 700);

        if (right && _position == _song?.Notes.Length)
        {
            await PauseAsync(500);
            await CorrectAsync("Bravo! Sikke en flot sang!");
        }
    }
}
