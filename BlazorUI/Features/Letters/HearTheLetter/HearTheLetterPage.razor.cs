using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Letters.HearTheLetter;

public partial class HearTheLetterPage
{
    private static readonly int[] OptionCounts = [3, 3, 4, 4, 6, 6];

    private readonly Deck<string> _letters = new(Danish.Alphabet);
    private string[] _options = [];
    private string _answer = "";
    private int _play;

    protected override string GameId => "letters/hear-the-letter";

    public override int TotalRounds => OptionCounts.Length;

    protected override TimeSpan? RepeatPromptEvery => TimeSpan.FromSeconds(3);

    protected override void SetupRound()
    {
        _play++;
        _answer = _letters.Draw();
        _options = Chance.Options(_answer, Danish.Alphabet, OptionCounts[Round]);
        Prompt = Danish.Letter(_answer);
    }
}
