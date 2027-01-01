using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.DressUp;

/// <summary>Listen to which clothes to wear: "en rød hue og gule bukser". Choose a colour, then tap the garment.</summary>
public partial class DressUpPage
{
    /// <param name="One">Danish, as in "en rød hue".</param>
    /// <param name="Many">Danish, as in "røde bukser".</param>
    private sealed record Colour(string One, string Many, string Css);

    private sealed record Garment(string Name, bool IsPlural, string Path)
    {
        public string In(Colour colour) => IsPlural ? $"{colour.Many} {Name}" : $"en {colour.One} {Name}";
    }

    private static readonly Colour[] Colours =
        [new("rød", "røde", "#ef4444"), new("blå", "blå", "#2f86ea"), new("gul", "gule", "#ffd21f"), new("grøn", "grønne", "#35b04a")];

    private static readonly Garment[] Garments =
    [
        new("hue", false, "M58 56Q58 12 100 12Q142 12 142 56L148 58V70H52V58Z"),
        new("trøje", false, "M66 114H134L168 160L148 178L134 158V198H66V158L52 178L32 160Z"),
        new("bukser", true, "M66 198H134L140 264H107L100 220L93 264H60Z"),
        new("støvler", true, "M60 264H93V292H44Q44 274 60 272ZM107 264H140V272Q156 274 156 292H107Z")
    ];

    private static readonly int[] Levels = [1, 2, 2, 3, 4];

    private readonly Dictionary<Garment, Colour> _wanted = [];
    private readonly Dictionary<Garment, Colour> _worn = [];
    private Colour _chosen = Colours[0];

    protected override string GameId => "shapes/dress-up";

    protected override void SetupRound()
    {
        _worn.Clear();
        _wanted.Clear();
        foreach (var garment in Chance.Shuffled(Garments).Take(Levels[Round]).OrderBy(garment => Array.IndexOf(Garments, garment)))
            _wanted[garment] = Colours[Chance.Between(0, Colours.Length - 1)];

        var clothes = _wanted.Select(pair => pair.Key.In(pair.Value)).ToArray();
        Prompt = clothes.Length == 1
            ? $"Jeg vil gerne have {clothes[0]} på!"
            : $"Jeg vil gerne have {string.Join(", ", clothes[..^1])} og {clothes[^1]} på!";
    }

    private async Task ChooseAsync(Colour colour)
    {
        _chosen = colour;
        if (!Locked) await Audio.SpeakAsync(colour.One);
    }

    private async Task WearAsync(Garment garment)
    {
        if (Locked) return;
        _worn[garment] = _chosen;
        await Audio.PlayAsync(Sound.Drop);
        _ = Audio.SpeakAsync(garment.In(_chosen));
    }

    /// <summary>Clothes that nobody asked for do no harm.</summary>
    private Task CheckAsync() => _wanted.All(pair => _worn.GetValueOrDefault(pair.Key) == pair.Value)
        ? CorrectAsync("Tak! Nu er jeg fin!")
        : WrongAsync("child");
}
