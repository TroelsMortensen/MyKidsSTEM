namespace BlazorUI.Features.Letters.LetterTiles;

public partial class LetterTilesPage
{
    private int _play;

    protected override string GameId => "letters/letter-tiles";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _play++;
        Prompt = "Tryk på bogstaverne!";
    }
}
