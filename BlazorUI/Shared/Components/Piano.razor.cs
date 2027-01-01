using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

public enum KeyNames { None, Letters, Solfege }

/// <summary>White piano keys from <see cref="Models.PianoKeys"/>. The page plays the sound, so any instrument can be used.</summary>
public partial class Piano
{
    [Parameter] public int Count { get; set; } = 10;

    /// <summary>A key that is sounding, or -1.</summary>
    [Parameter] public int Lit { get; set; } = -1;

    /// <summary>A key that glows because it is its turn, or -1.</summary>
    [Parameter] public int Next { get; set; } = -1;

    [Parameter] public KeyNames Names { get; set; }

    /// <summary>A little figure standing on a key.</summary>
    [Parameter] public string? Rider { get; set; }

    [Parameter] public int RiderAt { get; set; } = -1;

    /// <summary>Change it to make the figure hop, also when it stays on the same key.</summary>
    [Parameter] public int RiderHops { get; set; }

    [Parameter] public Func<int, string>? KeyClass { get; set; }
    [Parameter] public EventCallback<int> OnKey { get; set; }
}
