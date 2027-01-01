using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Nature.Camouflage;

/// <summary>An animal blends into bark, leaves or snow. Tap to find it, then hear why the colours help.</summary>
public partial class CamouflagePage
{
    private sealed record Hide(string Animal, string Name, string Place, string Why, string Cover, string Tint);

    private static readonly Hide[] Hides =
    [
        new("🪲", "pinden", "på barken", "Den ligner en pind, så fuglene ikke kan se den.", "🪵", "#8a5a32"),
        new("🐸", "frøen", "i bladene", "Den er grøn som bladene.", "🍃", "#2b8135"),
        new("🐇", "haren", "i sneen", "Den er hvid som sneen.", "❄️", "#d9e8f5"),
        new("🦎", "øglen", "på stenen", "Den har samme farve som stenen.", "🪨", "#8d93a8"),
        new("🦉", "uglen", "i træet", "Fjerene ligner bark.", "🌳", "#6b4224")
    ];

    private Hide _hide = Hides[0];
    private int _spot;
    private bool _found;
    private int _play;

    protected override string GameId => "nature/camouflage";

    public override int TotalRounds => Hides.Length;

    protected override void SetupRound()
    {
        _play++;
        _found = false;
        _hide = Hides[Round];
        _spot = Chance.Between(0, 5);
        Prompt = $"Find {_hide.Name} {_hide.Place}!";
    }

    private async Task TapAsync(int cell)
    {
        if (Locked || _found) return;
        if (cell != _spot)
        {
            await WrongAsync(cell.ToString());
            return;
        }

        _found = true;
        await Audio.SpeakAsync(_hide.Why);
        await CorrectAsync($"Ja! Der var {_hide.Name}.");
    }
}
