using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.Magnet;

public partial class MagnetPage
{
    private static readonly SortBin[] Places =
    [
        new("magnet", "Hænger fast", "🧲", "linear-gradient(#ffc9c4, #f0776b)"),
        new("basket", "Hænger ikke fast", "🧺", "linear-gradient(#fff0cf, #e6bd78)")
    ];

    // Only things normally made of iron or steel. Keys, coins and cans are left out: many of them are not magnetic.
    private readonly Deck<SortItem> _iron = new(
    [
        Sticks("📎", "Papirclipsen"), Sticks("🔩", "Bolten"), Sticks("🔨", "Hammeren"),
        Sticks("🔧", "Skruenøglen"), Sticks("✂️", "Saksen"), Sticks("🧷", "Sikkerhedsnålen")
    ]);

    private readonly Deck<SortItem> _other = new(
    [
        Falls("🍎", "Æblet"), Falls("🧸", "Bamsen"), Falls("🧦", "Sokken"),
        Falls("📖", "Bogen"), Falls("🍌", "Bananen"), Falls("🍃", "Bladet")
    ]);

    private SortItem[] _things = [];
    private int _play;

    protected override string GameId => "nature/magnet";

    public override int TotalRounds => 3;

    protected override void SetupRound()
    {
        _play++;
        var each = Round == 0 ? 1 : 2;
        _things = Chance.Shuffled(_iron.Draw(each).Concat(_other.Draw(each)));
        Prompt = "Hvad kan hænge fast på magneten?";
    }

    private static SortItem Sticks(string glyph, string name) => new(glyph, name, "magnet", $"Klik! {name} hænger fast!");

    private static SortItem Falls(string glyph, string name) => new(glyph, name, "basket", $"{name} hænger ikke fast!");
}
