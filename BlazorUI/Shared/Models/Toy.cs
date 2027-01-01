namespace BlazorUI.Shared.Models;

/// <summary>A coloured shape, large or small.</summary>
public readonly record struct Toy(string Shape, string Colour, bool Big)
{
    /// <summary>Every kind of toy there is.</summary>
    public static IReadOnlyList<Toy> All { get; } =
    [
        .. from shape in ToyRule.Shapes.Keys
           from colour in ToyRule.Colours.Keys
           from big in new[] { true, false }
           select new Toy(shape, colour, big)
    ];
}

/// <summary>Something that is true or false about a toy: one colour, one shape or one size, and perhaps the opposite of it.</summary>
/// <param name="Value">A key of <see cref="Colours"/> or <see cref="Shapes"/>, or <c>big</c> or <c>small</c>.</param>
public sealed record ToyRule(string Value, bool Not = false)
{
    public static IReadOnlyDictionary<string, (string Name, string Css)> Colours { get; } = new Dictionary<string, (string, string)>
    {
        ["red"] = ("rød", "#ef4444"), ["yellow"] = ("gul", "#ffc91f"), ["blue"] = ("blå", "#2f86ea")
    };

    public static IReadOnlyDictionary<string, string> Shapes { get; } = new Dictionary<string, string>
    {
        ["circle"] = "rund", ["square"] = "firkantet", ["triangle"] = "trekantet"
    };

    public static IReadOnlyList<ToyRule> All { get; } =
        [.. Colours.Keys.Concat(Shapes.Keys).Append("big").Append("small").Select(value => new ToyRule(value))];

    public bool IsColour => Colours.ContainsKey(Value);
    public bool IsShape => Shapes.ContainsKey(Value);

    /// <summary>Danish adjective, for example "rød" or "ikke rund".</summary>
    public string Name => (Not ? "ikke " : "") +
        (IsColour ? Colours[Value].Name : IsShape ? Shapes[Value] : Value == "big" ? "stor" : "lille");

    public bool Fits(Toy toy) => Not != (Value switch
    {
        "big" => toy.Big,
        "small" => !toy.Big,
        _ => toy.Colour == Value || toy.Shape == Value
    });
}
