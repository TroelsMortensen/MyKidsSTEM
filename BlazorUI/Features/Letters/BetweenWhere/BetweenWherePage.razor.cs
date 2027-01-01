using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.BetweenWhere;

/// <summary>The mouse sits between two things. Tap the picture that matches.</summary>
public partial class BetweenWherePage
{
    private sealed record Scene(string Left, string Middle, string Right, string Answer, string[] Options);

    private static readonly Scene[] Scenes =
    [
        new("📚", "🐁", "📚", "imellem", ["imellem", "på", "under"]),
        new("🪑", "🐁", "💡", "imellem", ["imellem", "bagved", "foran"]),
        new("📦", "📦", "🐁", "ved siden af", ["ved siden af", "imellem", "i"]),
        new("🛏️", "🐁", "", "under", ["under", "imellem", "på"]),
        new("🪑", "🐁", "🪴", "imellem", ["imellem", "på", "bagved"])
    ];

    private Scene _scene = Scenes[0];
    private string[] _options = [];

    protected override string GameId => "letters/between-where";

    public override int TotalRounds => Scenes.Length;

    protected override void SetupRound()
    {
        _scene = Scenes[Round];
        _options = Chance.Shuffled(_scene.Options);
        Prompt = "Hvor er musen?";
    }

    private Task PickAsync(string option) => option == _scene.Answer
        ? CorrectAsync($"Ja! Musen er {_scene.Answer}.")
        : WrongAsync(option);
}
