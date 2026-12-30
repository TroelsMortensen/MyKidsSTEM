using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Nature.Weekdays;

/// <summary>The days of the week are the wagons of a train; what comes after Monday?</summary>
public partial class WeekdaysPage
{
    // The pictures come from what the Danish names once meant: the moon, the gods Tyr, Odin, Thor and Freja, washing day and the sun.
    private static readonly (string Name, string Glyph)[] Days =
    [
        ("mandag", "🌙"), ("tirsdag", "⚔️"), ("onsdag", "🧙"), ("torsdag", "⚡"), ("fredag", "💕"), ("lørdag", "🛁"), ("søndag", "☀️")
    ];

    // The day that is there from the start, and how many wagons there are. The third train goes on into the next week.
    private static readonly (int First, int Wagons)[] Levels = [(0, 4), (3, 4), (4, 5), (0, 7)];

    private int[] _train = [];
    private int[] _options = [];
    private int _coupled;
    private int _play;

    protected override string GameId => "nature/weekdays";

    public override int TotalRounds => Levels.Length;

    private int Next => _coupled < _train.Length ? _train[_coupled] : -1;

    protected override void SetupRound()
    {
        _play++;
        var (first, wagons) = Levels[Round];
        _train = Enumerable.Range(first, wagons).Select(day => day % Days.Length).ToArray();
        _options = Chance.Shuffled(_train.Skip(1));
        _coupled = 1;
        Ask();
        if (Round == 0) Prompt = $"Ugedagene kører i tog! {Prompt}";
    }

    private void Ask() => Prompt = $"Hvad kommer efter {Days[_train[_coupled - 1]].Name}?";

    private async Task PickAsync(int day)
    {
        if (Locked) return;
        if (day != Next)
        {
            _ = Audio.SpeakAsync($"Det er {Days[day].Name}.");
            await WrongAsync(Days[day].Name);
            return;
        }

        _coupled++;
        if (_coupled == _train.Length)
        {
            await CorrectAsync($"{string.Join(", ", _train.Select(wagon => Days[wagon].Name))}! Futtog!");
            return;
        }

        Ask();
        await Audio.PlayAsync(Sound.Drop);
        _ = Audio.SpeakAsync($"{Days[day].Name}! {Prompt}");
    }
}
