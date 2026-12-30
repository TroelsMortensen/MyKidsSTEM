using BlazorUI.Features.Letters.WhichMonster.Models;
using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.WhichMonster;

/// <summary>Listen to all of the description, up to three words, and at last to the little word "ikke".</summary>
public partial class WhichMonsterPage
{
    // How many words describe the monster, how many monsters there are, and whether one word is turned around with "ikke".
    private static readonly (int Words, int Monsters, bool Not)[] Levels =
        [(1, 2, false), (2, 3, false), (2, 4, false), (3, 4, false), (1, 3, true), (2, 4, true)];

    private readonly Deck<(string Light, string Dark)> _colours = new(
        [("#7ddb6f", "#2f8f3c"), ("#ffb44d", "#c8601a"), ("#8fc9ff", "#1b68ab"), ("#d3a6ff", "#7a3fc0"), ("#ff9ac6", "#b9346f"), ("#ffe05c", "#b8860b")]);

    private Monster[] _options = [];
    private Monster _answer;
    private (string Light, string Dark) _colour;
    private int _play;

    protected override string GameId => "letters/which-monster";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        _colour = _colours.Draw();
        var (words, count, not) = Levels[Round];
        _answer = Monster.All[Chance.Between(0, Monster.All.Count - 1)];
        var traits = Chance.Shuffled(Enumerable.Range(0, Monster.TraitCount)).Take(words).Order().ToArray();

        // The nearest mistakes always take part: wrong in only one of the words that are said.
        var near = traits.Select(trait => _answer.With(trait)).ToArray();
        var others = Monster.All.Where(monster => traits.Any(trait => monster.Word(trait) != _answer.Word(trait)) && !near.Contains(monster));
        _options = Chance.Shuffled(near.Concat(Chance.Shuffled(others)).Take(count - 1).Append(_answer));

        var said = traits.Select(_answer.Word).ToArray();
        if (not) said[^1] = $"ikke {_answer.With(traits[^1]).Word(traits[^1])}";
        Prompt = $"Find det monster, der er {(words == 1 ? said[0] : $"{string.Join(", ", said[..^1])} og {said[^1]}")}!";
    }

    private Task PickAsync(Monster option) => option == _answer ? CorrectAsync("Ja! Der var det!") : WrongAsync(option.Description);
}
