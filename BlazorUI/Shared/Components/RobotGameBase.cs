using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Shared.Components;

/// <summary>A game where the child writes a program of cards, and a robot then carries it out step by step.</summary>
public abstract class RobotGameBase : GamePageBase
{
    private const int StepLength = 430; // milliseconds

    private int _run;

    protected RobotWorld World { get; private set; } = new(">G");
    protected RobotState Robot { get; private set; }
    protected List<CodeCard> Program { get; } = [];

    /// <summary>Index of the card being carried out, or -1.</summary>
    protected int Step { get; private set; } = -1;

    protected bool Running { get; private set; }
    protected bool Crashed { get; private set; }

    /// <summary>The program in the order it is carried out, with each card's place. Override for programs that repeat.</summary>
    protected virtual IEnumerable<(CodeCard Card, int Place)> Plan() => Program.Select((card, place) => (card, place));

    /// <summary>Call from <see cref="GamePageBase.SetupRound"/>.</summary>
    protected void Enter(RobotWorld world)
    {
        _run++;
        World = world;
        Program.Clear();
        BackToStart();
    }

    /// <summary>Stops the robot, puts it back and clears the program.</summary>
    protected async Task ResetAsync()
    {
        if (Locked) return;
        _run++;
        Program.Clear();
        BackToStart();
        await Audio.PlayAsync(Sound.Drop);
    }

    /// <summary>A program that misses is kept, so the child can repair it instead of starting over.</summary>
    protected async Task RunProgramAsync()
    {
        if (Locked || Running || Program.Count == 0) return;
        var run = ++_run;
        BackToStart();
        Running = true;

        foreach (var (card, place) in Plan())
        {
            Step = place;
            foreach (var command in card.Steps)
            {
                if (World.After(Robot, command) is not { } next)
                {
                    Crashed = true;
                    break;
                }

                var foundKey = next.HasKey && !Robot.HasKey;
                Robot = next;
                StateHasChanged();
                await Audio.PlayAsync(foundKey ? Sound.Pop : Sound.Step);
                await PauseAsync(StepLength);
                if (run != _run || Lifetime.IsCancellationRequested) return;
                if (World.IsGoal(Robot))
                {
                    await CorrectAsync("Bip bop! Nu har robotten strøm!");
                    return;
                }
            }

            if (Crashed) break;
        }

        await WrongAsync("board");
        await PauseAsync(500);
        if (run == _run) BackToStart();
    }

    private void BackToStart()
    {
        Robot = World.Start;
        Step = -1;
        Running = false;
        Crashed = false;
    }
}
