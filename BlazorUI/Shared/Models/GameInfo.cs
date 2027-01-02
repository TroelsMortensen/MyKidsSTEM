using System.Globalization;

namespace BlazorUI.Shared.Models;

/// <param name="Id">Both the saved-progress key and the route, e.g. <c>math/count-the-things</c>.</param>
/// <param name="Title">Danish title.</param>
/// <param name="HasSticker">False when the child decides the end, so the game has no sticker and no stars.</param>
public sealed record GameInfo(string Id, string Title, bool HasSticker = true)
{
    public string SubjectId => Id[..Id.IndexOf('/')];

    /// <summary>
    /// The game page name without the <c>Page</c> suffix. The icon file is <c>wwwroot/icons/{PageName}.svg</c>.
    /// </summary>
    public string PageName
    {
        get
        {
            var slug = Id[(Id.IndexOf('/') + 1)..];
            return slug switch
            {
                // These two folders are named QueueGame and StackGame, so Queue and Stack stay free.
                "queue" => "QueueGame",
                "stack" => "StackGame",
                _ => string.Concat(slug.Split('-').Select(ToPascal))
            };
        }
    }

    /// <summary>Relative URL of the game icon. Relative, because GitHub Pages serves the app from a sub-path.</summary>
    public string IconSrc => $"icons/{PageName}.svg";

    private static string ToPascal(string part) =>
        part.Length == 0 ? part : char.ToUpper(part[0], CultureInfo.InvariantCulture) + part[1..];
}

/// <param name="Id">Lowercase route segment; also picks the colours via <c>.subject-{Id}</c> in app.css.</param>
public sealed record SubjectInfo(string Id, string Title, string Glyph, IReadOnlyList<GameInfo> Games);
