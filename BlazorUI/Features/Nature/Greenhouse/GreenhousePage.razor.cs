using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Nature.Greenhouse;

/// <summary>Keep water, sunlight and soil in the happy zone. Too much or too little is easy to put right; the plant does not die.</summary>
public partial class GreenhousePage
{
    private int _water = 1;
    private int _sun = 1;
    private int _soil = 1;
    private int _day;
    private int _play;

    protected override string GameId => "nature/greenhouse";

    public override int TotalRounds => 3;

    private int Stage => int.Min(_day, 3);

    private string Plant => Stage switch { 0 => "🌰", 1 => "🌱", 2 => "🌿", _ => "🌻" };

    private bool Happy => _water is 2 && _sun is 2 && _soil is 2;

    protected override void SetupRound()
    {
        _play++;
        _day = 0;
        _water = ChanceStart();
        _sun = ChanceStart();
        _soil = ChanceStart();
        Prompt = "Pas planten! Vand, sol og jord skal være i midten. Tryk på dagen, når alt er godt.";
    }

    private static int ChanceStart() => BlazorUI.Shared.Models.Chance.Between(0, 3) == 0 ? 2 : BlazorUI.Shared.Models.Chance.Between(0, 1) == 0 ? 1 : 3;

    private async Task AdjustAsync(string kind, int delta)
    {
        if (Locked) return;
        switch (kind)
        {
            case "water": _water = int.Clamp(_water + delta, 0, 4); break;
            case "sun": _sun = int.Clamp(_sun + delta, 0, 4); break;
            default: _soil = int.Clamp(_soil + delta, 0, 4); break;
        }

        await Audio.PlayAsync(Sound.Pop);
    }

    private async Task DayAsync()
    {
        if (Locked) return;
        if (!Happy)
        {
            await WrongAsync("plant");
            _ = Audio.SpeakAsync("Planten vil gerne have vand, sol og jord lige i midten.");
            return;
        }

        _day++;
        await Audio.PlayAsync(Sound.Drop);
        if (_day >= 3)
        {
            await CorrectAsync("Sikke en fin blomst!");
            return;
        }

        _water = ChanceStart();
        _sun = ChanceStart();
        _soil = ChanceStart();
        Prompt = "En ny dag! Sæt vand, sol og jord i midten igen.";
        _ = SayPromptAsync();
    }
}
