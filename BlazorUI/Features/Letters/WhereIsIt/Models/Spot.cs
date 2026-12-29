namespace BlazorUI.Features.Letters.WhereIsIt.Models;

/// <summary>A place for the mouse beside a drawn thing.</summary>
/// <param name="Thing">table, box or tree; see PlaceArt.</param>
/// <param name="Words">Danish, for example "under bordet".</param>
/// <param name="X">Middle of the mouse, in percent of the picture.</param>
/// <param name="Y">Middle of the mouse, in percent of the picture.</param>
/// <param name="Behind">The thing is drawn on top of the mouse.</param>
public sealed record Spot(string Thing, string Words, int X, int Y, bool Behind = false)
{
    public static Spot OnTable { get; } = new("table", "på bordet", 40, 30);
    public static Spot UnderTable { get; } = new("table", "under bordet", 40, 75);
    public static Spot BesideTable { get; } = new("table", "ved siden af bordet", 86, 75);

    public static Spot InBox { get; } = new("box", "nede i kassen", 40, 43, Behind: true);
    public static Spot InFrontOfBox { get; } = new("box", "foran kassen", 40, 75);
    public static Spot BesideBox { get; } = new("box", "ved siden af kassen", 84, 75);

    public static Spot UpTree { get; } = new("tree", "oppe i træet", 42, 30);
    public static Spot BehindTree { get; } = new("tree", "bag ved træet", 55, 75, Behind: true);
    public static Spot InFrontOfTree { get; } = new("tree", "foran træet", 42, 76);
    public static Spot BesideTree { get; } = new("tree", "ved siden af træet", 85, 76);
}
