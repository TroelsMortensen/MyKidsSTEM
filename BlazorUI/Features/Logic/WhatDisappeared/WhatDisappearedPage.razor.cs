using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Logic.WhatDisappeared;

/// <summary>Look as long as you like, then one thing vanishes behind the curtain.</summary>
public partial class WhatDisappearedPage
{
    private static readonly int[] TableSizes = [3, 3, 4, 5, 6];

    private readonly Deck<string> _things = new(
        ["🍎", "🚗", "⚽", "🧸", "🔑", "🎩", "🐟", "🌻", "🍌", "🎈", "👟", "🥁", "🐸", "🍩", "⭐", "☂️", "🚀", "🧀"]);

    private string[] _table = [];
    private string[] _options = [];
    private string _missing = "";
    private bool _covered;
    private bool _guessing;
    private int _play;

    protected override string GameId => "logic/what-disappeared";

    protected override void SetupRound()
    {
        _play++;
        _covered = false;
        _guessing = false;

        // The wrong options were never on the table; the rest of the table is still in plain sight.
        var drawn = _things.Draw(TableSizes[Round] + 2);
        _table = drawn[..^2];
        _missing = _table[Chance.Between(0, _table.Length - 1)];
        _options = Chance.Shuffled(drawn[^2..].Append(_missing));
        Prompt = "Kig godt efter! Tryk på øjnene, når du er klar.";
    }

    private async Task HideAsync()
    {
        if (_covered || _guessing) return;
        _covered = true;
        StateHasChanged();
        await PauseAsync(900);
        if (Lifetime.IsCancellationRequested) return;

        _guessing = true;
        _covered = false;
        Prompt = "Hvad er væk?";
        _ = SayPromptAsync();
    }

    private Task PickAsync(string option) => option == _missing ? CorrectAsync() : WrongAsync(option);
}
