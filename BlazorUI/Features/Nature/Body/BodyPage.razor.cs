using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Nature.Body;

/// <summary>Tap the part of the body that is asked for: first in a face, then on a whole child.</summary>
public partial class BodyPage
{
    private const int FaceRounds = 3;

    /// <summary>A place to tap, by its centre, in the drawing's own units.</summary>
    private readonly record struct Area(int X, int Y, int Width, int Height);

    /// <param name="Name">Danish definite form ("næsen").</param>
    private sealed record Part(string Name, params Area[] Areas);

    private static readonly Part[] FaceParts =
    [
        new("håret", new Area(100, 44, 116, 50)), new("øjet", new Area(70, 102, 38, 36), new Area(130, 102, 38, 36)),
        new("øret", new Area(24, 114, 38, 46), new Area(176, 114, 38, 46)), new("næsen", new Area(100, 124, 26, 30)),
        new("munden", new Area(100, 162, 62, 36)), new("kinden", new Area(54, 140, 34, 30), new Area(146, 140, 34, 30))
    ];

    private static readonly Part[] BodyParts =
    [
        new("hovedet", new Area(100, 42, 74, 72)), new("maven", new Area(100, 134, 58, 34)),
        new("armen", new Area(52, 116, 34, 36), new Area(148, 116, 34, 36)), new("hånden", new Area(28, 156, 38, 38), new Area(172, 156, 38, 38)),
        new("knæet", new Area(81, 206, 34, 32), new Area(119, 206, 34, 32)), new("foden", new Area(73, 245, 42, 28), new Area(127, 245, 42, 28))
    ];

    private readonly Deck<Part> _face = new(FaceParts);
    private readonly Deck<Part> _body = new(BodyParts);
    private Part _answer = FaceParts[0];

    protected override string GameId => "nature/body";

    public override int TotalRounds => 2 * FaceRounds;

    private bool IsFace => Round < FaceRounds;

    private Part[] Parts => IsFace ? FaceParts : BodyParts;

    protected override void SetupRound()
    {
        _answer = (IsFace ? _face : _body).Draw();
        Prompt = $"Hvor er {_answer.Name}?";
    }

    private async Task PickAsync(Part part)
    {
        if (Locked) return;
        if (part == _answer)
        {
            await CorrectAsync($"Ja! Det er {part.Name}!");
            return;
        }

        var answer = _answer;
        await WrongAsync(part.Name);

        // Name what was tapped, except on the second miss, when the question is being repeated just now.
        if (!Locked && Misses != 2 && answer == _answer) await Audio.SpeakAsync($"Det er {part.Name}. Hvor er {_answer.Name}?");
    }
}
