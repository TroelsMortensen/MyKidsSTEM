using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Coding.IfThen;

/// <summary>A sorting machine with one rule: if it fits, go left, else go right. Which rule fills the left box as shown?</summary>
public partial class IfThenPage
{
    private const int EachSide = 3;
    private const int FirstRoundWithNot = 3;

    private readonly Deck<ToyRule> _rules = new(ToyRule.All);
    private readonly List<Toy> _left = [];
    private readonly List<Toy> _right = [];
    private ToyRule _rule = ToyRule.All[0];
    private ToyRule? _chosen;
    private ToyRule[] _options = [];
    private Toy[] _toys = [];
    private Toy[] _wanted = [];
    private bool _running;

    protected override string GameId => "coding/if-then";

    protected override void SetupRound()
    {
        Empty();
        var withNot = Round >= FirstRoundWithNot;
        do
        {
            _rule = _rules.Draw() with { Not = withNot };
            _wanted = Chance.Shuffled(Toy.All.Where(_rule.Fits))[..EachSide];
            _toys = Chance.Shuffled(_wanted.Concat(Chance.Shuffled(Toy.All.Where(toy => !_rule.Fits(toy))).Take(EachSide)));

            // Only rules that would sort these toys differently from the right one.
            var others = ToyRule.All.Concat(withNot ? ToyRule.All.Select(rule => rule with { Not = true }) : [])
                .Where(rule => _toys.Any(toy => rule.Fits(toy) != _rule.Fits(toy)))
                .ToArray();
            _options = Chance.Options(_rule, others, withNot ? 5 : 4);
        } while (_options.Length < 4);

        Prompt = "Hvis tingen passer til kortet, kører den til venstre. Ellers kører den til højre. Hvilket kort skal maskinen have?";
    }

    private void Empty()
    {
        _left.Clear();
        _right.Clear();
        _chosen = null;
        _running = false;
    }

    private async Task TryAsync(ToyRule rule)
    {
        if (Locked || _running) return;
        _running = true;
        _chosen = rule;
        _ = Audio.SpeakAsync($"Hvis den er {rule.Name}.");
        StateHasChanged();
        await PauseAsync(900);
        foreach (var toy in _toys)
        {
            if (Lifetime.IsCancellationRequested) return;
            (rule.Fits(toy) ? _left : _right).Add(toy);
            StateHasChanged();
            await Audio.PlayAsync(Sound.Drop);
            await PauseAsync(420);
        }

        if (Lifetime.IsCancellationRequested) return;
        if (rule == _rule)
        {
            await CorrectAsync($"Ja! Hvis den er {rule.Name}, kører den til venstre!");
            return;
        }

        await WrongAsync("factory");
        await PauseAsync(700);
        Empty();
    }
}
