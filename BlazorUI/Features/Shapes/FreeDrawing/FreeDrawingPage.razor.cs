using BlazorUI.Shared.Components;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.FreeDrawing;

/// <summary>A blank sheet and big colours. Nothing to solve; the child decides when the drawing is done.</summary>
public partial class FreeDrawingPage
{
    private sealed class Stroke(string colour, DrawPoint start)
    {
        private DrawPoint _last = start;

        public string Colour { get; } = colour;

        // The start is there twice, so that a single tap leaves a dot.
        public string Points { get; private set; } = $"{start} {start}";

        public void ExtendTo(DrawPoint point)
        {
            if (_last.DistanceTo(point) < 0.6) return;
            _last = point;
            Points += $" {point}";
        }
    }

    private static readonly (string Name, string Colour)[] Crayons =
    [
        ("Rød", "#ef4444"), ("Orange", "#ff8f3d"), ("Gul", "#ffd21f"), ("Grøn", "#35b04a"),
        ("Blå", "#2f86ea"), ("Lilla", "#8a4fd0"), ("Lyserød", "#ff86bb"), ("Sort", "#2b2440")
    ];

    private readonly List<Stroke> _strokes = [];
    private Stroke? _current;
    private string _colour = Crayons[0].Colour;
    private int _play;

    protected override string GameId => "shapes/free-drawing";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _play++;
        _strokes.Clear();
        _current = null;
        Prompt = "Tegn lige, hvad du har lyst til!";
    }

    private void Draw(DrawEvent draw)
    {
        if (Locked) return;
        switch (draw.Phase)
        {
            case DrawPhase.Start:
                _current = new Stroke(_colour, draw.Point);
                _strokes.Add(_current);
                break;
            case DrawPhase.Move:
                _current?.ExtendTo(draw.Point);
                break;
            default:
                _current = null;
                break;
        }
    }

    private async Task UndoAsync()
    {
        if (Locked || _strokes.Count == 0) return;
        _strokes.RemoveAt(_strokes.Count - 1);
        _current = null;
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task FinishDrawingAsync() => CorrectAsync("Sikke en flot tegning!");
}
