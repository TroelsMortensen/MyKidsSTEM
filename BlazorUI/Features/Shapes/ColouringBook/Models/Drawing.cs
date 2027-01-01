namespace BlazorUI.Features.Shapes.ColouringBook.Models;

/// <summary>A line drawing, 300 × 200.</summary>
/// <param name="Name">Danish, with its article.</param>
/// <param name="Details">Lines drawn on top that cannot be coloured, such as eyes.</param>
/// <param name="Areas">SVG paths to colour. Later ones lie on top of earlier ones.</param>
public sealed record Drawing(string Name, string Details, params string[] Areas)
{
    public static IReadOnlyList<Drawing> All { get; } =
    [
        new("en bil", "M128 108h12M180 108h12",
            "M0 0H300V200H0Z",
            "M0 152H300V200H0Z",
            Circle(44, 36, 22),
            "M26 138V106Q28 94 48 91L82 88L110 48H194L228 88L258 93Q274 98 274 118V138Z",
            "M120 58H150V88H98Z",
            "M160 58H188L212 88H160Z",
            Circle(88, 138, 25),
            Circle(214, 138, 25)),
        new("en sommerfugl", "M146 46Q134 22 118 24M154 46Q166 22 182 24",
            "M0 0H300V200H0Z",
            "M148 90Q120 16 60 30Q20 46 50 92Q90 118 148 100Z",
            "M152 90Q180 16 240 30Q280 46 250 92Q210 118 152 100Z",
            "M148 104Q96 112 76 140Q76 184 112 176Q140 160 148 110Z",
            "M152 104Q204 112 224 140Q224 184 188 176Q160 160 152 110Z",
            Circle(90, 64, 15),
            Circle(210, 64, 15),
            "M141 72Q150 56 159 72V150Q150 168 141 150Z",
            Circle(150, 56, 14)),
        new("en snegl", "M54 86L44 58M66 84L72 56M44 58v.1M72 56v.1M48 116Q56 122 66 118",
            "M0 0H300V200H0Z",
            "M0 164H300V200H0Z",
            "M40 158Q28 98 58 84Q84 80 86 110Q88 134 120 140H250Q274 146 268 166H56Q42 168 40 158Z",
            Circle(172, 96, 58),
            Circle(172, 96, 38),
            Circle(172, 96, 18)),
        new("en lagkage", "M96 152v.1M130 158v.1M170 158v.1M204 152v.1",
            "M0 0H300V200H0Z",
            "M36 174H264L242 190H58Z",
            "M60 120H240V174H60Z",
            "M84 76H216V120H84Z",
            "M60 118H240V134Q225 150 210 134Q195 150 180 134Q165 150 150 134Q135 150 120 134Q105 150 90 134Q75 150 60 134Z",
            "M113 46H125V76H113Z", "M144 46H156V76H144Z", "M175 46H187V76H175Z",
            "M119 20Q131 36 119 44Q107 36 119 20Z", "M150 20Q162 36 150 44Q138 36 150 20Z", "M181 20Q193 36 181 44Q169 36 181 20Z"),
        new("en hval", "M84 104v.1M60 124Q72 132 84 128",
            "M0 0H300V200H0Z",
            "M0 138Q25 126 50 138T100 138T150 138T200 138T250 138T300 138V200H0Z",
            "M40 112Q50 52 140 54Q220 58 232 112Q250 108 256 78Q270 96 292 86Q288 130 244 142Q200 178 120 168Q48 160 40 112Z",
            "M43 126Q90 142 150 138Q184 138 212 152Q170 172 120 168Q54 160 43 126Z",
            "M122 53Q108 22 82 34Q104 4 128 24Q152 4 174 34Q148 22 134 53Z",
            "M128 134Q120 158 142 164Q166 160 160 138Z")
    ];

    private static string Circle(int x, int y, int radius) =>
        $"M{x - radius} {y}a{radius} {radius} 0 1 0 {2 * radius} 0a{radius} {radius} 0 1 0 {-2 * radius} 0Z";
}
