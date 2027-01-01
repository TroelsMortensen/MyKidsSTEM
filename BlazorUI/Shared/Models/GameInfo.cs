namespace BlazorUI.Shared.Models;

/// <param name="Id">Both the saved-progress key and the route, e.g. <c>math/count-the-things</c>.</param>
/// <param name="Title">Danish title.</param>
/// <param name="Glyph">Emoji shown on the home tile and on the game's sticker.</param>
/// <param name="HasSticker">False when the child decides the end, so the game has no sticker and no stars.</param>
public sealed record GameInfo(string Id, string Title, string Glyph, bool HasSticker = true)
{
    public string SubjectId => Id[..Id.IndexOf('/')];
}

/// <param name="Id">Lowercase route segment; also picks the colours via <c>.subject-{Id}</c> in app.css.</param>
public sealed record SubjectInfo(string Id, string Title, string Glyph, IReadOnlyList<GameInfo> Games);
