using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.StackGame;

/// <summary>A stack of plates: the last one put on is the first one taken off.</summary>
public partial class StackGamePage
{
    private static readonly string[] Plates = ["🔴", "🔵", "🟡", "🟢", "🟣"];

    private readonly List<string> _stack = [];
    private string[] _order = [];
    private int _play;

    protected override string GameId => "coding/stack";

    public override int TotalRounds => 5;

    private string Wanted => _stack.Count == 0 ? "" : _stack[^1];

    protected override void SetupRound()
    {
        _play++;
        _order = Chance.Shuffled(Plates).Take(3 + Round / 2).ToArray();
        _stack.Clear();
        _stack.AddRange(_order);
        Prompt = "Tallerkenerne står i en stak. Tag den øverste først!";
    }

    private async Task TakeAsync(string plate)
    {
        if (Locked) return;
        if (plate != Wanted)
        {
            await WrongAsync(plate);
            return;
        }

        _stack.RemoveAt(_stack.Count - 1);
        await Audio.PlayAsync(Sound.Pop);
        if (_stack.Count == 0)
        {
            await CorrectAsync("Stakken er tom! Den sidste, der kom på, kom først af.");
            return;
        }

        Prompt = "Hvilken tallerken ligger øverst nu?";
        _ = SayPromptAsync();
    }
}
