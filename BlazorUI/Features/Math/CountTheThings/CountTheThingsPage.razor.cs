using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.CountTheThings;

public partial class CountTheThingsPage
{
    private static readonly (int Min, int Max)[] Levels = [(1, 3), (2, 4), (4, 6), (5, 8), (7, 10)];

    private readonly Deck<(string Glyph, string Plural)> _things = new(
    [
        ("🐞", "mariehøns"), ("🐱", "katte"), ("🐸", "frøer"), ("🦋", "sommerfugle"), ("🐥", "kyllinger"),
        ("🐟", "fisk"), ("🐝", "bier"), ("🐢", "skildpadder"), ("🍎", "æbler"), ("🎈", "balloner"), ("🚗", "biler")
    ]);

    private readonly List<int> _counted = [];
    private string[] _poses = [];
    private int[] _options = [];
    private string _glyph = "";
    private int _answer;

    protected override string GameId => "math/count-the-things";

    protected override void SetupRound()
    {
        var (min, max) = Levels[Round];
        _answer = Chance.Between(min, max);
        _options = Chance.Options(_answer, Enumerable.Range(int.Max(1, _answer - 2), 5).Where(n => n <= 10), 3);
        _counted.Clear();
        _poses = Enumerable.Range(0, _answer)
            .Select(i => $"rotate:{Chance.Between(-14, 14)}deg;margin-top:{Chance.Between(0, 14)}px;animation-delay:{i * 70}ms")
            .ToArray();

        (_glyph, var plural) = _things.Draw();
        Prompt = $"Hvor mange {plural} er der?";
    }

    /// <summary>Tapping counts along out loud, in whatever order the child likes.</summary>
    private async Task CountAsync(int index)
    {
        if (Locked || _counted.Contains(index)) return;
        _counted.Add(index);
        await Audio.PlayAsync(Sound.Pop);
        await Audio.SpeakAsync(Danish.Number(_counted.Count));
    }

    private Task PickAsync(int option) => option == _answer
        ? CorrectAsync($"{Danish.Number(_answer)}! {Danish.Praise()}")
        : WrongAsync(option.ToString());
}
