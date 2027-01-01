using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.SliceOnly;

/// <summary>Tap only the things that belong. Nothing falls on a timer; the child chooses when to tap.</summary>
public partial class SliceOnlyPage
{
    private sealed record Thing(int Id, string Glyph, bool Wanted);

    private static readonly (string Prompt, string[] Yes, string[] No)[] Rounds =
    [
        ("Snit kun frugterne!", ["🍎", "🍌", "🍇", "🍓", "🍊", "🍉"], ["👟", "🔑", "🪨", "🎩", "🚗", "📚"]),
        ("Snit kun dyrene!", ["🐶", "🐱", "🐸", "🐰", "🐷", "🐮"], ["🍎", "🚗", "⭐", "🏠", "🎈", "📚"]),
        ("Snit kun det, der kan køre!", ["🚗", "🚌", "🚲", "🚂", "🚜", "🛵"], ["🍎", "🐶", "🌳", "🐟", "🎈", "🏠"]),
        ("Snit kun det runde!", ["⚽", "🏀", "🍊", "🍩", "🌕", "🎾"], ["📚", "🚗", "🏠", "🔑", "✏️", "🎩"]),
        ("Snit kun det, man kan spise!", ["🍎", "🧀", "🍞", "🥕", "🍌", "🍪"], ["👟", "🔑", "⚽", "📚", "🚗", "🎩"])
    ];

    private readonly HashSet<int> _done = [];
    private Thing[] _things = [];
    private int _wanted;
    private int _play;

    protected override string GameId => "logic/slice-only";

    public override int TotalRounds => Rounds.Length;

    protected override void SetupRound()
    {
        _play++;
        _done.Clear();
        var (prompt, yes, no) = Rounds[Round];
        Prompt = prompt;
        _wanted = yes.Length;
        _things = Chance.Shuffled(yes.Select((glyph, i) => new Thing(i, glyph, true))
            .Concat(no.Select((glyph, i) => new Thing(yes.Length + i, glyph, false))));
    }

    private async Task SliceAsync(Thing thing)
    {
        if (Locked || _done.Contains(thing.Id)) return;
        if (!thing.Wanted)
        {
            await WrongAsync(thing.Id.ToString());
            return;
        }

        _done.Add(thing.Id);
        await Audio.PlayAsync(Sound.Pop);
        if (_done.Count == _wanted) await CorrectAsync();
    }
}
