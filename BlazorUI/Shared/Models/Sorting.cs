namespace BlazorUI.Shared.Models;

/// <param name="Background">CSS background of the bin.</param>
public sealed record SortBin(string Id, string Name, string Glyph, string Background);

/// <param name="Glyph">Must be unique on the board.</param>
/// <param name="Line">Danish line spoken when the item lands in the right bin.</param>
public sealed record SortItem(string Glyph, string Name, string BinId, string Line);
