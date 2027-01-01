using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.TrafficLights;

/// <summary>A tiny state machine: the robot may only go when the light is green. Tap the light, then send the robot.</summary>
public partial class TrafficLightsPage
{
    private static readonly int[] Lengths = [2, 3, 3, 4, 5];

    private bool _green;
    private int _at;
    private int _goal;
    private int _play;

    protected override string GameId => "coding/traffic-lights";

    public override int TotalRounds => Lengths.Length;

    protected override void SetupRound()
    {
        _play++;
        _green = false;
        _at = 0;
        _goal = Lengths[Round];
        Prompt = "Robotten må kun køre, når lyset er grønt. Tryk på lyset, og send så robotten af sted!";
    }

    private async Task ToggleAsync()
    {
        if (Locked) return;
        _green = !_green;
        await Audio.PlayAsync(Sound.Pop);
        _ = Audio.SpeakAsync(_green ? "Grønt!" : "Rødt!");
    }

    private async Task GoAsync()
    {
        if (Locked) return;
        if (!_green)
        {
            await WrongAsync("light");
            return;
        }

        _at++;
        _green = false;
        await Audio.PlayAsync(Sound.Step);
        if (_at >= _goal) await CorrectAsync("Robotten nåede frem, og den kørte kun for grønt!");
    }
}
