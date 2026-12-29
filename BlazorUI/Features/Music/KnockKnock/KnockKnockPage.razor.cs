using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Music.KnockKnock;

/// <summary>Count the knocks on the door. It also shakes, so the game can be played with the sound off.</summary>
public partial class KnockKnockPage
{
    // How many knocks, and the time between them in milliseconds.
    private static readonly (int Min, int Max, int Gap)[] Levels = [(1, 2, 750), (2, 3, 700), (3, 4, 650), (3, 5, 560), (4, 6, 480)];

    private readonly Deck<(string Glyph, string Name)> _visitors = new(
    [
        ("🐮", "koen"), ("🐷", "grisen"), ("🐸", "frøen"), ("🐻", "bjørnen"),
        ("🦊", "ræven"), ("🐰", "kaninen"), ("🐼", "pandaen"), ("🦁", "løven")
    ]);

    private (string Glyph, string Name) _visitor;
    private int[] _options = [];
    private int _answer;
    private int _knock; // knocks heard so far
    private bool _knocking;
    private int _play;

    protected override string GameId => "music/knock-knock";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        var (min, max, _) = Levels[Round];
        _answer = Chance.Between(min, max);
        _options = Chance.Options(_answer, Enumerable.Range(1, 6).Where(n => int.Abs(n - _answer) <= 2), 3);
        _visitor = _visitors.Draw();
        _knock = 0;
        _knocking = false;
        Prompt = "Bank, bank! Hvor mange gange banker det på døren?";
    }

    protected override Task AfterPromptAsync() => KnockAsync();

    private async Task KnockAsync()
    {
        if (_knocking || Locked) return;
        _knocking = true;
        _knock = 0;
        await Audio.StopSpeechAsync();
        while (_knock < _answer)
        {
            if (Locked || Lifetime.IsCancellationRequested) return;
            _knock++;
            StateHasChanged();
            await Audio.DrumAsync();
            await PauseAsync(Levels[Round].Gap);
        }

        _knocking = false;
        StateHasChanged();
    }

    private async Task PickAsync(int option)
    {
        if (option == _answer)
        {
            await CorrectAsync($"Ja! {Danish.Number(_answer)}! Det er {_visitor.Name}!");
            return;
        }

        var play = _play;
        await WrongAsync(option.ToString());
        // Knock again right away, but let the question be repeated first when the hint appears.
        if (Misses == 2) await PauseAsync(3200);
        if (play == _play) await KnockAsync();
    }
}
