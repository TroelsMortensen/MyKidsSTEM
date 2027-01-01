using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

public enum Mood { Happy, Cheer, Think }

/// <summary>
/// Common flow for every game: rounds, spoken prompt, gentle retry, hint after two misses, reward at the end.
/// A game implements <see cref="SetupRound"/> and reports answers with <see cref="CorrectAsync"/> and <see cref="WrongAsync"/>.
/// </summary>
public abstract class GamePageBase : ComponentBase, IDisposable
{
    private const int MissesBeforeHint = 2;

    private readonly CancellationTokenSource _lifetime = new();
    private CancellationTokenSource? _roundCancellation;

    [Inject] protected AudioService Audio { get; set; } = null!;
    [Inject] protected ProgressStore Progress { get; set; } = null!;

    /// <summary>Must match an id in <see cref="GameCatalog"/>.</summary>
    protected abstract string GameId { get; }

    public virtual int TotalRounds => 5;

    /// <summary>Set to keep repeating the prompt until the child answers.</summary>
    protected virtual TimeSpan? RepeatPromptEvery => null;

    public GameInfo Info => GameCatalog.Get(GameId);

    /// <summary>Zero-based.</summary>
    public int Round { get; private set; }

    public int Misses { get; private set; }

    /// <summary>True from a correct answer until the next round starts; ignore input meanwhile.</summary>
    public bool Locked { get; private set; }

    public bool Finished { get; private set; }

    public Mood Mood { get; private set; } = Mood.Happy;

    /// <summary>Danish line spoken at the start of the round and when the speaker button is tapped.</summary>
    public string Prompt { get; protected set; } = "";

    /// <summary>Sticker upgrade from this finish, or null when the game has no sticker.</summary>
    public StickerReward? Reward { get; private set; }

    public bool ShowHint => Misses >= MissesBeforeHint && !Locked;

    protected string? WobbleKey { get; private set; }

    protected CancellationToken Lifetime => _lifetime.Token;

    protected abstract void SetupRound();

    /// <summary>
    /// Runs once per round, when the instruction has been spoken (at once if sound is off).
    /// For games that play something the child must hear.
    /// </summary>
    protected virtual Task AfterPromptAsync() => Task.CompletedTask;

    protected override void OnInitialized() => BeginRound();

    public async Task SayPromptAsync() => await Audio.SpeakAsync(Prompt);

    public void Restart()
    {
        Round = 0;
        Finished = false;
        Reward = null;
        BeginRound();
        StateHasChanged();
    }

    /// <summary>State classes for an answer element: wobbling, hinted or confirmed.</summary>
    public string StateClass(string key, bool isAnswer)
    {
        if (WobbleKey == key) return "wobble";
        if (!isAnswer) return "";
        return Locked ? "is-right" : ShowHint ? "hint-glow" : "";
    }

    public async Task CorrectAsync(string? say = null)
    {
        if (Locked) return;
        Locked = true;
        Mood = Mood.Cheer;
        WobbleKey = null;
        _roundCancellation?.Cancel();
        StateHasChanged();

        await Audio.PlayAsync(Sound.Correct);
        await Task.WhenAll(Audio.SpeakAsync(say ?? Danish.Praise()), PauseAsync(1500));
        if (_lifetime.IsCancellationRequested) return;

        if (Round + 1 < TotalRounds)
        {
            Round++;
            BeginRound();
        }
        else
        {
            await FinishAsync();
        }

        StateHasChanged();
    }

    public async Task WrongAsync(string? key = null)
    {
        if (Locked) return;
        Misses++;
        Mood = Mood.Think;
        WobbleKey = key;
        StateHasChanged();

        await Audio.PlayAsync(Sound.Wrong);
        if (Misses == MissesBeforeHint) _ = SayPromptAsync();
        await PauseAsync(600);
        if (WobbleKey == key) WobbleKey = null;
        if (!Locked) Mood = Mood.Happy;
        StateHasChanged();
    }

    /// <summary>Waits, returning early and quietly if the child leaves the game.</summary>
    protected async Task PauseAsync(int milliseconds)
    {
        try
        {
            await Task.Delay(milliseconds, _lifetime.Token);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void BeginRound()
    {
        Misses = 0;
        Locked = false;
        WobbleKey = null;
        Mood = Mood.Happy;
        SetupRound();

        _roundCancellation?.Dispose();
        _roundCancellation = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
        _ = PromptLoopAsync(_roundCancellation.Token);
    }

    private async Task PromptLoopAsync(CancellationToken token)
    {
        try
        {
            await SayPromptAsync();
            await Task.Delay(300, token);
            await AfterPromptAsync();
            while (RepeatPromptEvery is { } gap)
            {
                await Task.Delay(gap, token);
                await SayPromptAsync();
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task FinishAsync()
    {
        if (Info.HasSticker)
            Reward = await Progress.RecordFinishAsync(GameId);

        Finished = true;
        await Audio.PlayAsync(Sound.Win);
        _ = Audio.SpeakAsync(Reward is null ? "Hurra! Du klarede det!" : "Hurra! Du har fået et klistermærke!");
    }

    public virtual void Dispose()
    {
        // Cancelled but not disposed: delayed work may still look at the token.
        _lifetime.Cancel();
        _roundCancellation?.Dispose();
        _ = Audio.StopSpeechAsync();
        GC.SuppressFinalize(this);
    }
}
