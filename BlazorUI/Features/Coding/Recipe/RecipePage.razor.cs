using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Coding.Recipe;

/// <summary>Everyday algorithms: the robot does exactly what it is told, so the steps must come in the right order.</summary>
public partial class RecipePage
{
    /// <param name="Goal">Danish, completes "Robotten vil gerne …".</param>
    private sealed record Instructions(string Glyph, string Goal, params (string Glyph, string Line)[] Steps);

    private static readonly Instructions[] Short =
    [
        new("💌", "sende et brev", ("✏️", "Skriv brevet"), ("✉️", "Læg det i en kuvert"), ("📮", "Put det i postkassen")),
        new("🍳", "spise et spejlæg", ("🥚", "Tag et æg"), ("🍳", "Steg ægget"), ("😋", "Spis det")),
        new("👢", "gå en tur i regnen", ("🧦", "Tag sokker på"), ("👢", "Tag støvler på"), ("🌧️", "Gå ud i regnen"))
    ];

    private static readonly Instructions[] Long =
    [
        new("🥕", "dyrke en gulerod", ("🌰", "Læg et frø i jorden"), ("💧", "Giv det vand"), ("🌱", "Vent, til det spirer"), ("🥕", "Træk guleroden op")),
        new("🎂", "holde fødselsdag", ("🥣", "Rør dejen"), ("🔥", "Bag kagen"), ("🎂", "Sæt lys i kagen"), ("🍰", "Skær et stykke")),
        new("🎁", "give en gave", ("🛍️", "Køb en ting"), ("🎁", "Pak den ind"), ("🤗", "Giv den til en ven"), ("🎉", "Hold fest")),
        new("🛁", "i bad", ("🚿", "Gør dig våd"), ("🧼", "Vask dig med sæbe"), ("🧖", "Tør dig med et håndklæde"), ("👕", "Tag rent tøj på"))
    ];

    private readonly Deck<Instructions> _short = new(Short);
    private readonly Deck<Instructions> _long = new(Long);
    private Instructions _recipe = Short[0];
    private string[] _steps = [];
    private int _play;

    protected override string GameId => "coding/recipe";

    protected override void SetupRound()
    {
        _play++;
        _recipe = (Round < 2 ? _short : _long).Draw();
        _steps = _recipe.Steps.Select(step => step.Glyph).ToArray();
        Prompt = $"Robotten vil gerne {_recipe.Goal}. Sæt trinene i den rigtige rækkefølge!";
    }

    private string LineFor(string glyph) => _recipe.Steps.First(step => step.Glyph == glyph).Line;

    private Task FinishAsync() => CorrectAsync($"{string.Join(". ", _recipe.Steps.Select(step => step.Line))}. {Danish.Praise()}");
}
