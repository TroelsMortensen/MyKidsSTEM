using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.Weather;

public partial class WeatherPage
{
    private sealed record Kind(string Id, string? Falling, string Line, string[] Gear);

    private static readonly Kind Rain = new("rain", "💧", "Det regner!", ["☂️"]);
    private static readonly Kind Snow = new("snow", "❄️", "Det sner!", ["🧤", "🧣", "⛷️"]);
    private static readonly Kind Sun = new("sun", null, "Solen skinner, og det er varmt!", ["🕶️", "👒", "🍦"]);

    private Kind[] _plan = [];
    private Kind _weather = Rain;
    private string[] _drops = [];
    private string[] _options = [];
    private string _answer = "";
    private int _play;

    protected override string GameId => "nature/weather";

    protected override void SetupRound()
    {
        _play++;
        if (Round == 0) _plan = Chance.Shuffled([Rain, Snow, Sun, Snow, Sun]);
        _weather = _plan[Round];

        // Never the same item twice in a row, which could happen when the weather repeats.
        var gear = _weather.Gear.Where(item => item != _answer).DefaultIfEmpty(_weather.Gear[0]).ToArray();
        _answer = gear[Chance.Between(0, gear.Length - 1)];
        _options = Chance.Options(_answer, new[] { Rain, Snow, Sun }.Where(kind => kind != _weather).SelectMany(kind => kind.Gear), 3);

        _drops = Enumerable.Range(0, 12)
            .Select(i => $"left:{4 + i * 8}%;animation-delay:-{Chance.Between(0, 2400)}ms;animation-duration:{Chance.Between(1500, 2600)}ms")
            .ToArray();
        Prompt = $"{_weather.Line} Hvad passer til vejret?";
    }

    private Task PickAsync(string option) => option == _answer ? CorrectAsync() : WrongAsync(option);
}
