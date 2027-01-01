using Microsoft.JSInterop;

namespace BlazorUI.Shared.Services;

public enum Sound { Pop, Drop, Wrong, Correct, Win, Munch, Splash, Step }

/// <summary>Danish speech and sound effects. Never throws: a silent game beats a crashed one.</summary>
public sealed class AudioService(IJSRuntime js)
{
    private IJSObjectReference? _module;

    public bool Muted { get; private set; }

    public bool HasDanishVoice { get; private set; } = true;

    /// <summary>True when the child cannot hear the prompt, so a grown-up should be able to read it aloud.</summary>
    public bool NeedsCaptions => Muted || !HasDanishVoice;

    public event Action? Changed;

    public async Task InitializeAsync(bool muted)
    {
        Muted = muted;
        try
        {
            _module = await js.InvokeAsync<IJSObjectReference>("import", "./js/audio.js");
            await _module.InvokeVoidAsync("init", muted);
        }
        catch (JSException)
        {
            HasDanishVoice = false;
        }
    }

    public async Task SetMutedAsync(bool muted)
    {
        Muted = muted;
        await CallAsync("setMuted", muted);
        Changed?.Invoke();
    }

    /// <summary>Speaks the text, replacing anything being said, and completes when it is finished.</summary>
    public async Task SpeakAsync(string text)
    {
        await RefreshVoiceStatusAsync();
        await CallAsync("speak", text);
    }

    public Task StopSpeechAsync() => CallAsync("stopSpeech");

    public Task PlayAsync(Sound sound) => CallAsync("play", sound.ToString().ToLowerInvariant());

    public Task ToneAsync(double frequency, int milliseconds) => CallAsync("tone", frequency, milliseconds);

    /// <param name="name">drum, bell, trumpet, guitar or violin; see js/audio.js.</param>
    public Task InstrumentAsync(string name) => CallAsync("instrument", name);

    public Task DrumAsync() => CallAsync("drum");

    /// <summary>One note on an instrument from <see cref="Models.Instrument"/>.</summary>
    /// <param name="volume">1 is normal.</param>
    public Task NoteAsync(string instrument, double frequency, int milliseconds, double volume = 1) =>
        CallAsync("playNote", instrument, frequency, milliseconds, volume);

    /// <summary>A sound from everyday life, such as <c>siren</c> or <c>rain</c>; see js/audio.js.</summary>
    public Task EffectAsync(string name) => CallAsync("effect", name);

    /// <summary>Keeps these players going in time with each other until called again. None stops the music.</summary>
    public Task OrchestraAsync(params string[] players) => CallAsync("setOrchestra", (object)players);

    private async Task RefreshVoiceStatusAsync()
    {
        if (_module is null) return;
        try
        {
            var hasVoice = await _module.InvokeAsync<bool>("hasDanishVoice");
            if (hasVoice == HasDanishVoice) return;
            HasDanishVoice = hasVoice;
            Changed?.Invoke();
        }
        catch (JSException)
        {
            // Keep the last known status.
        }
    }

    private async Task CallAsync(string function, params object?[] args)
    {
        if (_module is null) return;
        try
        {
            await _module.InvokeVoidAsync(function, args);
        }
        catch (JSException)
        {
            // Sound is an extra; the game goes on without it.
        }
    }
}
