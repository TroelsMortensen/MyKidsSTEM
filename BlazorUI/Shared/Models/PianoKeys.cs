namespace BlazorUI.Shared.Models;

/// <param name="Letter">The Danish note name: the note before C is H, not B.</param>
public sealed record PianoKey(string Letter, string Solfege, double Frequency, string Colour);

/// <summary>Ten white keys from middle C. Songs are written as places in this list.</summary>
public static class PianoKeys
{
    public static IReadOnlyList<PianoKey> All { get; } =
    [
        new("C", "Do", 261.63, "#f0504f"), new("D", "Re", 293.66, "#ff8f3d"), new("E", "Mi", 329.63, "#ffd23d"),
        new("F", "Fa", 349.23, "#6fd05f"), new("G", "So", 392.00, "#35b9a6"), new("A", "La", 440.00, "#3f9bf0"),
        new("H", "Ti", 493.88, "#6d6af0"), new("C", "Do", 523.25, "#c45fe0"), new("D", "Re", 587.33, "#f06fa8"),
        new("E", "Mi", 659.25, "#b98a5a")
    ];
}

/// <param name="Id">The name js/audio.js knows it by.</param>
public sealed record Instrument(string Id, string Name, string Glyph)
{
    public static IReadOnlyList<Instrument> All { get; } =
    [
        new("piano", "Klaver", "🎹"), new("xylophone", "Xylofon", "🎶"), new("bells", "Klokkespil", "🔔"), new("guitar", "Guitar", "🎸"),
        new("flute", "Fløjte", "🌬️"), new("trumpet", "Trompet", "🎺"), new("violin", "Violin", "🎻")
    ];
}
