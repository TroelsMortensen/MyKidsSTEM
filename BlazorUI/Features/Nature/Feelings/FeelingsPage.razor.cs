using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.Feelings;

/// <summary>Something happens to a child. Which face fits? The feeling is named afterwards.</summary>
public partial class FeelingsPage
{
    private sealed record Feeling(string Glyph, string Name);

    /// <param name="Others">Faces that clearly do not fit. A feeling that could be right as well is left out.</param>
    private sealed record Story(string Glyph, string Child, string Line, Feeling Answer, params Feeling[] Others);

    private static readonly Feeling Happy = new("😀", "glad");
    private static readonly Feeling Sad = new("😢", "ked af det");
    private static readonly Feeling Angry = new("😠", "vred");
    private static readonly Feeling Scared = new("😱", "bange");
    private static readonly Feeling Tired = new("😴", "træt");

    private readonly Deck<Story> _stories = new(
    [
        new("🎁", "Sofus", "Sofus får en gave.", Happy, Sad, Angry, Scared),
        new("🍦", "Ida", "Ida har tabt sin is på jorden.", Sad, Happy, Tired),
        new("🎈", "Emil", "Emils ballon fløj væk.", Sad, Happy, Tired),
        new("🧱", "Freja", "Nogen væltede Frejas tårn med vilje!", Angry, Happy, Tired),
        new("👻", "Noah", "Noah tror, der er et spøgelse under sengen.", Scared, Happy, Tired),
        new("⛈️", "Alma", "Alma hører et kæmpe tordenskrald.", Scared, Happy, Tired),
        new("🌙", "Karl", "Det er sent, og Karl har leget hele dagen.", Tired, Scared, Angry),
        new("👵", "Ella", "Bedstemor kommer på besøg, og det har Ella glædet sig til.", Happy, Sad, Angry, Scared)
    ]);

    private Story _story = null!;
    private Feeling[] _options = [];
    private Feeling _answer = Happy;

    protected override string GameId => "nature/feelings";

    public override int TotalRounds => 6;

    protected override void SetupRound()
    {
        _story = _stories.Draw();
        _answer = _story.Answer;
        _options = Chance.Options(_answer, _story.Others, Round == 0 ? 2 : 3);
        Prompt = $"{_story.Line} Hvordan har {_story.Child} det?";
    }

    private Task PickAsync(Feeling option) => option == _answer
        ? CorrectAsync($"Ja! {_story.Child} er {_answer.Name}.")
        : WrongAsync(option.Name);
}
