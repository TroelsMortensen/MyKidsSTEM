namespace BlazorUI.Shared.Models;

/// <param name="Id">Both the saved-progress key and the route, e.g. <c>math/count-the-things</c>.</param>
/// <param name="Title">Danish title.</param>
/// <param name="Glyph">Emoji shown on the home tile.</param>
public sealed record GameInfo(string Id, string Title, string Glyph)
{
    public string SubjectId => Id[..Id.IndexOf('/')];
}

/// <param name="Id">Lowercase route segment; also picks the colours via <c>.subject-{Id}</c> in app.css.</param>
public sealed record SubjectInfo(string Id, string Title, string Glyph, IReadOnlyList<GameInfo> Games);
