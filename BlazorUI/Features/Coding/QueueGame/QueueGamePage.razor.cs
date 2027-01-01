using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.QueueGame;

/// <summary>A queue: the one who came first is helped first. Tap the animal at the front.</summary>
public partial class QueueGamePage
{
    private static readonly string[] Animals = ["🐶", "🐱", "🐸", "🐰", "🐷", "🐮", "🦊", "🐻"];

    private readonly List<string> _queue = [];
    private int _served;
    private int _play;

    protected override string GameId => "coding/queue";

    public override int TotalRounds => 5;

    protected override void SetupRound()
    {
        _play++;
        _served = 0;
        _queue.Clear();
        _queue.AddRange(Chance.Shuffled(Animals).Take(3 + Round / 2));
        Prompt = "De står i kø. Hjælp den, der kom først!";
    }

    private async Task HelpAsync(string animal)
    {
        if (Locked) return;
        if (animal != _queue[0])
        {
            await WrongAsync(animal);
            return;
        }

        _queue.RemoveAt(0);
        _served++;
        await Audio.PlayAsync(Sound.Drop);
        if (_queue.Count == 0)
        {
            await CorrectAsync("Alle er blevet hjulpet, én efter én!");
            return;
        }

        Prompt = "Hvem er den næste i køen?";
        _ = SayPromptAsync();
    }
}
