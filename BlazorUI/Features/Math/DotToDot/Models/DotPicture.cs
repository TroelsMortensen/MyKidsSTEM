using BlazorUI.Shared.Components;

namespace BlazorUI.Features.Math.DotToDot.Models;

/// <summary>An outline to connect, on a 160 × 100 sheet. The last dot joins up with the first by itself.</summary>
/// <param name="Name">Danish, with its article.</param>
/// <param name="Detail">SVG path drawn on top of the finished picture.</param>
public sealed record DotPicture(string Name, string Colour, string Detail, DrawPoint[] Dots)
{
    // Keep neighbouring dots at least 17 apart: each is drawn 14 wide.

    public static IReadOnlyList<DotPicture> Few { get; } =
    [
        new("et hus", "#ff8f3d", "M72 90 V64 H88 V90",
            [new(50, 90), new(50, 45), new(80, 12), new(110, 45), new(110, 90)]),
        new("en drage", "#f2609f", "M80 8 V92 M46 42 H114",
            [new(80, 8), new(114, 42), new(80, 92), new(46, 42)])
    ];

    public static IReadOnlyList<DotPicture> Some { get; } =
    [
        new("en båd", "#2f98ea", "M80 58 H114",
            [new(80, 10), new(114, 58), new(134, 58), new(114, 88), new(46, 88), new(26, 58), new(80, 58)]),
        new("en fisk", "#ff8f3d", "M46 46 h.1 M66 40 Q74 50 66 60",
            [new(20, 50), new(55, 20), new(100, 40), new(136, 20), new(136, 80), new(100, 60), new(55, 80)]),
        new("en krone", "#ffc53d", "M50 76 H110",
            [new(36, 90), new(28, 28), new(55, 52), new(80, 12), new(105, 52), new(132, 28), new(124, 90)])
    ];

    public static IReadOnlyList<DotPicture> More { get; } =
    [
        new("en raket", "#ff5d5d", "M80 34 a8 8 0 1 0 .1 0",
            [new(80, 6), new(99, 32), new(99, 64), new(118, 90), new(80, 78), new(42, 90), new(61, 64), new(61, 32)]),
        new("en kat", "#8a63f0", "M66 50 h.1 M94 50 h.1 M72 66 Q80 76 88 66",
            [new(44, 10), new(66, 30), new(94, 30), new(116, 10), new(120, 58), new(98, 90), new(62, 90), new(40, 58)]),
        new("et hjerte", "#f2609f", "M54 34 Q56 28 62 28",
            [new(80, 92), new(46, 62), new(34, 34), new(54, 12), new(80, 30), new(106, 12), new(126, 34), new(114, 62)]),
        new("en bil", "#35c46a", "M41 74 a9 9 0 1 0 18 0 a9 9 0 1 0 -18 0 M101 74 a9 9 0 1 0 18 0 a9 9 0 1 0 -18 0 M80 32 V46",
            [new(20, 74), new(20, 50), new(44, 46), new(60, 22), new(100, 22), new(116, 46), new(140, 52), new(140, 74)])
    ];

    public static IReadOnlyList<DotPicture> Many { get; } =
    [
        new("en stjerne", "#ffc53d", "M72 48 h.1 M88 48 h.1 M73 57 Q80 64 87 57",
            [new(80, 6), new(92, 36), new(124, 38), new(99, 58), new(107, 90), new(80, 72), new(53, 90), new(61, 58), new(36, 38), new(68, 36)]),
        new("et juletræ", "#35b96a", "M80 26 h.1 M72 50 h.1 M92 52 h.1 M60 60 h.1 M80 62 h.1",
            [new(80, 4), new(112, 38), new(94, 38), new(126, 70), new(90, 70), new(90, 94), new(70, 94), new(70, 70), new(34, 70), new(66, 38), new(48, 38)]),
        new("en sommerfugl", "#2f98ea", "M80 38 V64 M80 38 Q77 24 68 20 M80 38 Q83 24 92 20",
            [new(80, 38), new(110, 8), new(140, 22), new(124, 50), new(132, 84), new(100, 86), new(80, 64), new(60, 86), new(28, 84), new(36, 50), new(20, 22), new(50, 8)])
    ];
}
