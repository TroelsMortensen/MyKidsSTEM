using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.Growing;

public partial class GrowingPage
{
    private sealed record Story(string Ending, params (string Glyph, string Name)[] Stages);

    private readonly Deck<Story> _stories = new(
    [
        new("Larven blev til en sommerfugl!", ("🥚", "æg"), ("🐛", "larve"), ("🦋", "sommerfugl")),
        new("Kastanjen blev til et stort træ!", ("🌰", "kastanje"), ("🌱", "spire"), ("🌳", "træ")),
        new("Spiren blev til en solsikke!", ("🌱", "spire"), ("🌿", "plante"), ("🌻", "solsikke")),
        new("Kyllingen blev til en høne!", ("🥚", "æg"), ("🐣", "nyklækket kylling"), ("🐥", "kylling"), ("🐔", "høne")),
        new("Babyen blev til en bedstefar!", ("👶", "baby"), ("👦", "dreng"), ("👨", "mand"), ("👴", "bedstefar"))
    ]);

    private Story _story = null!;
    private string[] _stages = [];
    private int _play;

    protected override string GameId => "nature/growing";

    protected override void SetupRound()
    {
        _play++;
        _story = _stories.Draw();
        _stages = _story.Stages.Select(stage => stage.Glyph).ToArray();
        Prompt = "Hvad kommer først, og hvad kommer så? Sæt billederne på plads!";
    }

    private string Name(string glyph) => _story.Stages.First(stage => stage.Glyph == glyph).Name;
}
