namespace BlazorUI.Shared.Models;

/// <summary>Stickers in the order they are unlocked, one per finished game.</summary>
public static class StickerBook
{
    public static IReadOnlyList<string> All { get; } =
    [
        "🦄", "🚀", "🦖", "🌈", "🐙", "🍦", "🦋", "🚒", "🐼", "🎈",
        "🦁", "🍓", "🐳", "🏰", "🦊", "⚽", "🐧", "🍩", "🦜", "🚜",
        "🐢", "🎸", "🦒", "🌻", "🐝", "🚁", "🐨", "🍉", "🦕", "⛵",
        "🐯", "🧁", "🦉", "🎠", "🐬", "🍄", "🐞", "👑", "🌟", "🏆",
        // Only ever add at the end: the saved number decides which stickers a child already has.
        "🦩", "🎡", "🐘", "🍭", "🚂", "🦔", "🛸", "🌺", "🐸", "🎨",
        "🦥", "🍕", "🐠", "🏖️", "🦓", "🎂", "🐿️", "🪐", "🧸", "💎"
    ];
}
