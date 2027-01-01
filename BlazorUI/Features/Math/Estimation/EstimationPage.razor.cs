using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.Estimation;

/// <summary>A jar flashes with a few, some or lots of balls. Pick the matching bucket, then count together.</summary>
public partial class EstimationPage
{
    private static readonly (int Balls, string Bucket)[] Jars = [(3, "few"), (10, "some"), (18, "lots"), (4, "few"), (12, "some")];

    private int _balls;
    private string _bucket = "few";
    private bool _showing = true;
    private bool _counting;

    protected override string GameId => "math/estimation";

    public override int TotalRounds => Jars.Length;

    protected override void SetupRound()
    {
        (_balls, _bucket) = Jars[Round];
        _showing = true;
        _counting = false;
        Prompt = "Se glasset! Er der få, nogle eller mange bolde?";
        _ = FlashAsync();
    }

    private async Task FlashAsync()
    {
        await PauseAsync(2200);
        if (Lifetime.IsCancellationRequested || _counting) return;
        _showing = false;
        StateHasChanged();
    }

    private async Task PickAsync(string bucket)
    {
        if (Locked || _counting) return;
        if (bucket != _bucket)
        {
            await WrongAsync(bucket);
            return;
        }

        _counting = true;
        _showing = true;
        Prompt = $"Lad os tælle! Der er {Danish.Number(_balls)}.";
        StateHasChanged();
        await Audio.SpeakAsync(Prompt);
        await CorrectAsync($"Ja! Der var {Danish.Number(_balls)} bolde.");
    }
}
