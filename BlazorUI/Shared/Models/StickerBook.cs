namespace BlazorUI.Shared.Models;

/// <summary>Sticker levels: one ring that improves as the same game is finished again.</summary>
public static class StickerBook
{
    public const int MaxLevel = 5;

    /// <summary>CSS level name for a finish count, or empty when the sticker is not yet earned.</summary>
    public static string LevelClass(int level) => level switch
    {
        1 => "bronze",
        2 => "silver",
        3 => "gold",
        4 => "glitter",
        5 => "shimmer",
        _ => ""
    };
}

/// <summary>What the reward card needs to show a sticker upgrade.</summary>
/// <param name="Game">The game whose icon is on the sticker.</param>
/// <param name="FromLevel">Level before this finish, 0 when the sticker was still a question mark.</param>
/// <param name="ToLevel">Level after this finish, at most <see cref="StickerBook.MaxLevel"/>.</param>
public sealed record StickerReward(GameInfo Game, int FromLevel, int ToLevel);
