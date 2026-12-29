using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.FeedTheMonster;

public partial class FeedTheMonsterPage
{
    private const int Supply = 10;

    private static readonly (int Min, int Max)[] Levels = [(1, 2), (2, 4), (3, 5), (4, 7), (6, 9)];

    private readonly Deck<(string Glyph, string One, string Many)> _treats = new(
    [
        ("🍪", "en småkage", "småkager"), ("🍓", "et jordbær", "jordbær"), ("🍌", "en banan", "bananer"),
        ("🍎", "et æble", "æbler"), ("🥕", "en gulerod", "gulerødder"), ("🍩", "en donut", "donuts")
    ]);

    private string _treat = "";
    private int _answer;
    private int _eaten;
    private int _play;

    protected override string GameId => "math/feed-the-monster";

    protected override void SetupRound()
    {
        _play++;
        _eaten = 0;
        var (min, max) = Levels[Round];
        _answer = Chance.Between(min, max);
        (_treat, var one, var many) = _treats.Draw();
        Prompt = $"Jeg er sulten! Giv mig {(_answer == 1 ? one : $"{Danish.Number(_answer)} {many}")}.";
    }

    private async Task FeedAsync(DropResult drop)
    {
        if (Locked || _eaten >= Supply) return;
        _eaten++;
        await Audio.PlayAsync(Sound.Munch);
        _ = Audio.SpeakAsync(Danish.Number(_eaten));
    }

    private async Task GiveBackAsync()
    {
        if (Locked || _eaten == 0) return;
        _eaten--;
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync() => _eaten == _answer ? CorrectAsync("Mums! Tak for mad!") : WrongAsync("monster");
}
