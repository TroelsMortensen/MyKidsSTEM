using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.AnimalChoir;

public partial class AnimalChoirPage
{
    private static readonly (string Glyph, string Name, string Colour, double Frequency)[] Singers =
    [
        ("🐸", "Frø", "#7ddb6f", 261.63), ("🐷", "Gris", "#ffa9c9", 329.63),
        ("🐱", "Kat", "#ffd35c", 392.00), ("🐥", "Kylling", "#8fd2ff", 523.25)
    ];

    private static readonly int[] Lengths = [2, 2, 3, 3, 4];

    private int[] _melody = [];
    private int _position;
    private int _singing = -1;
    private bool _listening;

    protected override string GameId => "music/animal-choir";

    public override int TotalRounds => Lengths.Length;

    private int Expected => _position < _melody.Length ? _melody[_position] : -1;

    protected override void SetupRound()
    {
        _melody = new int[Lengths[Round]];
        for (var i = 0; i < _melody.Length; i++)
            _melody[i] = i == 0 ? Chance.Between(0, 3) : (_melody[i - 1] + Chance.Between(1, 3)) % 4;
        _position = 0;
        _singing = -1;
        _listening = true;
        Prompt = "Lyt til dyrene, og syng efter!";
    }

    protected override Task AfterPromptAsync()
    {
        _listening = false;
        return PlayMelodyAsync();
    }

    private async Task PlayMelodyAsync()
    {
        if (_listening || Locked) return;
        _listening = true;
        _position = 0;
        foreach (var singer in _melody)
        {
            if (Lifetime.IsCancellationRequested) return;
            await SingAsync(singer, 520);
            await PauseAsync(140);
        }

        _listening = false;
        StateHasChanged();
    }

    private async Task SingAsync(int singer, int milliseconds)
    {
        _singing = singer;
        StateHasChanged();
        await Audio.ToneAsync(Singers[singer].Frequency, milliseconds);
        await PauseAsync(milliseconds);
        if (_singing == singer) _singing = -1;
        StateHasChanged();
    }

    private async Task TapAsync(int singer)
    {
        if (_listening || Locked) return;

        if (singer != Expected)
        {
            await WrongAsync(singer.ToString());
            await PlayMelodyAsync();
            return;
        }

        _position++;
        var finished = _position == _melody.Length;
        // Block further taps while the last note rings out.
        if (finished) _listening = true;
        await SingAsync(singer, 320);
        if (finished) await CorrectAsync();
    }
}
