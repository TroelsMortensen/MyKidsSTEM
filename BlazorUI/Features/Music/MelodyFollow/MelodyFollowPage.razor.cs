using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.MelodyFollow;

/// <summary>A figure hops along the piano through a Danish children's song. The child plays the glowing key.</summary>
public partial class MelodyFollowPage
{
    private sealed record Song(string Name, string Glyph, int[] Notes);

    private static readonly Song[] Songs =
    [
        new("Mester Jakob", "🔔", [0, 1, 2, 0, 0, 1, 2, 0, 2, 3, 4, 2, 3, 4]),
        new("Mariehønen Evigglad", "🐞", [4, 4, 5, 4, 2, 2, 4, 4, 5, 4, 2]),
        new("Lille Peter Edderkop", "🕷️", [0, 0, 0, 1, 2, 2, 1, 2, 3, 4, 4])
    ];

    private Song _song = Songs[0];
    private string _instrument = "piano";
    private KeyNames _names = KeyNames.Letters;
    private int _position;
    private int _lit = -1;
    private int _hops;

    protected override string GameId => "music/melody-follow";

    public override int TotalRounds => Songs.Length;

    private int Next => Locked || _position >= _song.Notes.Length ? -1 : _song.Notes[_position];

    protected override void SetupRound()
    {
        _song = Songs[Round];
        _position = 0;
        _lit = -1;
        _hops = 0;
        Prompt = $"Spil {_song.Name}! Følg den lille figur hen over tangenterne.";
    }

    private void ToggleNames() => _names = _names == KeyNames.Letters ? KeyNames.Solfege : KeyNames.Letters;

    private async Task PlayAsync(int key)
    {
        if (Locked) return;
        _lit = key;
        var right = key == Next;
        if (right)
        {
            _position++;
            _hops++;
        }

        await Audio.NoteAsync(_instrument, PianoKeys.All[key].Frequency, 520);
        if (right && _position == _song.Notes.Length)
        {
            await PauseAsync(400);
            await CorrectAsync("Bravo! Sikke en flot sang!");
        }
        else if (!right)
            await WrongAsync(key.ToString());
    }
}
