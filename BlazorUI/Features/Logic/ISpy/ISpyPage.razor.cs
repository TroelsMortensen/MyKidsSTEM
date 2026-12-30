using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.ISpy;

/// <summary>"I spy two things you can eat": find everything in a mixed pile that fits the description.</summary>
public partial class ISpyPage
{
    // How many things there are, and how many of them to find.
    private static readonly (int Things, int Targets)[] Levels = [(6, 2), (8, 2), (9, 3), (12, 3), (15, 4)];

    /// <param name="Clue">Danish, follows "Jeg ser to …".</param>
    /// <param name="Fitting">What the clue describes.</param>
    /// <param name="Others">What it certainly does not describe.</param>
    private sealed record Kind(string Clue, string[] Fitting, string[] Others);

    private readonly Deck<Kind> _kinds = new(
    [
        new("ting, man kan spise", ["🍎", "🍌", "🥕", "🍞", "🧀", "🍓"],
            ["🚗", "👟", "🪑", "⚽", "🎸", "📖", "🔑", "🎈", "🧸", "✂️", "☂️", "🚲"]),
        new("ting, der kan flyve", ["✈️", "🚁", "🦋", "🐝", "🦅", "🚀"],
            ["🚗", "🐟", "🍎", "🐘", "🪑", "🌳", "🐢", "👟", "🚂", "🍕", "🐍", "🧦"]),
        new("ting med hjul", ["🚗", "🚲", "🚜", "🛴", "🚌", "🚚"],
            ["🐶", "🍎", "🎈", "🪑", "👒", "🌻", "📖", "⛵", "🐟", "🍌", "🧸", "🔑"]),
        new("ting, man kan have på", ["👟", "🧦", "👒", "👕", "🧤", "🧣"],
            ["🍎", "🚗", "🐶", "🌳", "🪑", "🍕", "⚽", "🐟", "🚂", "🧀", "🎈", "🔑"]),
        new("ting, man kan spille musik på", ["🎸", "🎺", "🥁", "🎻", "🎹", "🎷"],
            ["🍎", "👟", "🐱", "🚗", "🌳", "🧸", "🍌", "🪑", "🧦", "🐟", "📖", "🌻"]),
        new("ting, der er røde", ["🍎", "🍓", "🚒", "🌹", "❤️", "🍅"],
            ["🍌", "🐸", "🐳", "🌳", "👖", "🥦", "🐘", "🧀", "🥒", "🐥", "🍋", "🌻"]),
        new("ting, der er gule", ["🍌", "🍋", "🐥", "🧀", "⭐", "🌽"],
            ["🍓", "🐸", "🐳", "🚒", "👖", "🥦", "🐘", "🍅", "🥒", "🍆", "🍇", "🌹"])
    ]);

    private readonly HashSet<string> _found = [];
    private string[] _things = [];
    private string[] _targets = [];
    private int _play;

    protected override string GameId => "logic/i-spy";

    protected override void SetupRound()
    {
        _play++;
        _found.Clear();
        var (things, targets) = Levels[Round];
        var kind = _kinds.Draw();
        _targets = Chance.Shuffled(kind.Fitting).Take(targets).ToArray();
        _things = Chance.Shuffled(_targets.Concat(Chance.Shuffled(kind.Others).Take(things - targets)));
        Prompt = $"Jeg ser {Danish.Number(targets)} {kind.Clue}. Kan du finde dem?";
    }

    /// <summary>A few degrees, so that the pile looks untidy but stays put.</summary>
    private int Tilt(string thing) => Array.IndexOf(_things, thing) * 37 % 29 - 14;

    private async Task PickAsync(string thing)
    {
        if (Locked || _found.Contains(thing)) return;
        if (!_targets.Contains(thing))
        {
            await WrongAsync(thing);
            return;
        }

        _found.Add(thing);
        if (_found.Count == _targets.Length)
        {
            await CorrectAsync("Du fandt dem alle sammen!");
            return;
        }

        await Audio.PlayAsync(Sound.Drop);
        _ = Audio.SpeakAsync($"{Danish.Number(_found.Count)}!");
    }
}
