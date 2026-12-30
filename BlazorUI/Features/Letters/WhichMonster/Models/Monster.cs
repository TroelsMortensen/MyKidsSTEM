namespace BlazorUI.Features.Letters.WhichMonster.Models;

/// <summary>A monster is described by three pairs of words. The words are Danish, bent to fit "et monster".</summary>
public readonly record struct Monster(bool Big, bool Happy, bool Striped)
{
    public const int TraitCount = 3;

    public static IReadOnlyList<Monster> All { get; } =
        Enumerable.Range(0, 1 << TraitCount).Select(i => new Monster((i & 1) != 0, (i & 2) != 0, (i & 4) != 0)).ToArray();

    /// <summary>The word for one trait: 0 is the size, 1 the mood and 2 the pattern.</summary>
    public string Word(int trait) => trait switch
    {
        0 => Big ? "stort" : "lille",
        1 => Happy ? "glad" : "ked af det",
        _ => Striped ? "stribet" : "prikket"
    };

    public Monster With(int changed) => changed switch
    {
        0 => this with { Big = !Big },
        1 => this with { Happy = !Happy },
        _ => this with { Striped = !Striped }
    };

    public string Description
    {
        get
        {
            var monster = this;
            return string.Join(", ", Enumerable.Range(0, TraitCount).Select(trait => monster.Word(trait)));
        }
    }
}
