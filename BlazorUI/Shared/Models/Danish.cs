namespace BlazorUI.Shared.Models;

/// <summary>Danish words the games speak.</summary>
public static class Danish
{
    private static readonly string[] NumberWords =
    [
        "nul", "en", "to", "tre", "fire", "fem", "seks", "syv", "otte", "ni", "ti",
        "elleve", "tolv", "tretten", "fjorten", "femten", "seksten", "sytten", "atten", "nitten", "tyve"
    ];

    private static readonly string[] PraiseLines =
    [
        "Flot!", "Super godt!", "Ja! Du kan det!", "Hvor er du dygtig!", "Fantastisk!", "Sådan!", "Hurra!"
    ];

    public static IReadOnlyList<string> Alphabet { get; } =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZÆØÅ".Select(letter => letter.ToString()).ToArray();

    public static string Number(int value) => NumberWords[value];

    /// <summary>A lower-case letter is read as its name; some voices say "capital A" for upper case.</summary>
    public static string Letter(string letter) => letter.ToLowerInvariant();

    public static string Praise() => PraiseLines[Random.Shared.Next(PraiseLines.Length)];
}
