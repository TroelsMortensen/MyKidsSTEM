using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.FixThePath;

/// <summary>Finding the mistake in a finished plan: one of the signs on the way points the wrong way.</summary>
public partial class FixThePathPage
{
    private const char Goal = 'G', Puddle = '#';
    private const string Arrows = ">v<^"; // quarter turns clockwise from pointing right

    // The way starts in the upper left corner. Dots are grass without a sign.
    private static readonly string[][] Maps =
    [
        [">>v", "..v", "..G"],
        [">v..", ".>>v", "...G"],
        ["v#>G", "v#^.", ">>^."],
        [">>v..", ".v<..", ".>>>G"],
        ["v>>v.", "v^#v.", ">^#>G"]
    ];

    private readonly Dictionary<int, int> _right = []; // how each sign should point
    private readonly Dictionary<int, int> _signs = []; // how it points now, in quarter turns that only grow
    private string _ground = "";
    private int _columns = 1;
    private int _rows = 1;
    private int _at;
    private bool _walking;
    private int _play;

    protected override string GameId => "logic/fix-the-path";

    protected override void SetupRound()
    {
        _play++;
        _at = 0;
        _walking = false;
        var map = Maps[Round];
        (_columns, _rows) = (map[0].Length, map.Length);
        _ground = string.Concat(map);
        _right.Clear();
        _signs.Clear();
        for (var cell = 0; cell < _ground.Length; cell++)
            if (Arrows.IndexOf(_ground[cell]) is >= 0 and var turns) _right[cell] = turns;

        var mistakes = Round == Maps.Length - 1 ? 2 : 1;
        do Spoil(mistakes);
        while (Arrives());

        Prompt = mistakes == 1
            ? "Egernet vil hen til nødden, men et skilt peger forkert! Tryk på skiltet, så det drejer."
            : "To skilte peger forkert! Kan du hjælpe egernet?";
    }

    /// <summary>Turns some signs wrong. A turned sign may open a short cut instead, so each must break the way by itself.</summary>
    private void Spoil(int mistakes)
    {
        var breaking = new List<(int Cell, int Turns)>();
        foreach (var cell in _right.Keys.Where(cell => cell != 0)) // the squirrel stands on the first sign
        {
            for (var extra = 1; extra <= 3; extra++)
            {
                PutRight();
                _signs[cell] += extra;
                if (!Arrives()) breaking.Add((cell, _signs[cell]));
            }
        }

        PutRight();
        foreach (var (cell, turns) in Chance.Shuffled(breaking).DistinctBy(sign => sign.Cell).Take(mistakes)) _signs[cell] = turns;
    }

    private void PutRight()
    {
        foreach (var (cell, turns) in _right) _signs[cell] = turns;
    }

    private bool Arrives()
    {
        var at = 0;
        for (var steps = 0; steps < _ground.Length && Next(at) is { } next; steps++) at = next;
        return _ground[at] == Goal;
    }

    private async Task TurnAsync(int cell)
    {
        if (Locked || _walking) return;
        _signs[cell]++;
        await Audio.PlayAsync(Sound.Pop);
    }

    private async Task GoAsync()
    {
        if (Locked || _walking) return;
        _walking = true;

        // Every sign is passed once at most, or the squirrel is running in a ring.
        for (var steps = 0; steps < _ground.Length && Next(_at) is { } next; steps++)
        {
            _at = next;
            StateHasChanged();
            await Audio.PlayAsync(Sound.Step);
            await PauseAsync(420);
            if (Lifetime.IsCancellationRequested) return;
        }

        if (_ground[_at] == Goal)
        {
            await CorrectAsync("Mums! Egernet fandt nødden!");
            return;
        }

        await WrongAsync("board");
        _at = 0;
        _walking = false;
    }

    /// <summary>Where the sign points, or null when there is no sign or it points off the map or into a puddle.</summary>
    private int? Next(int cell)
    {
        if (!_signs.TryGetValue(cell, out var turns)) return null;
        var (dx, dy) = (turns % 4) switch { 0 => (1, 0), 1 => (0, 1), 2 => (-1, 0), _ => (0, -1) };
        var (x, y) = (cell % _columns + dx, cell / _columns + dy);
        if (x < 0 || x >= _columns || y < 0 || y >= _rows || _ground[y * _columns + x] == Puddle) return null;
        return y * _columns + x;
    }
}
