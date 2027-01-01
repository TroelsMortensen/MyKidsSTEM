using BlazorUI.Features.Shapes.MagicBoard.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.MagicBoard;

/// <summary>A black board with glowing brushes, stamps and a mirror. Nothing to solve; the child decides when it is done.</summary>
public partial class MagicBoardPage
{
    private static readonly (Brush Brush, string Glyph, string Name)[] Brushes =
        [(Brush.Neon, "✨", "Neon"), (Brush.Chalk, "🖍️", "Kridt"), (Brush.Rainbow, "🌈", "Regnbue"), (Brush.Spray, "💨", "Spray"), (Brush.Glitter, "🎇", "Glimmer")];

    private static readonly string[] Stamps = ["⭐", "🌸", "🦄", "🐠", "🎈"];
    private static readonly string[] Colours = ["#ffffff", "#ff5d73", "#ffd93b", "#4ff08a", "#4cc9ff", "#c77dff"];

    private readonly List<Mark> _marks = [];
    private Mark? _current;
    private Brush _brush = Brush.Neon;
    private string? _stamp;
    private string _colour = Colours[4];
    private bool _mirror;
    private int _play;

    protected override string GameId => "shapes/magic-board";

    public override int TotalRounds => 1;

    protected override void SetupRound()
    {
        _play++;
        _marks.Clear();
        _current = null;
        Prompt = "Tegn på tryllebrættet! Prøv de forskellige pensler og stempler.";
    }

    private void ChooseBrush(Brush brush)
    {
        _brush = brush;
        _stamp = null;
    }

    private async Task DrawAsync(DrawEvent draw)
    {
        if (Locked) return;
        switch (draw.Phase)
        {
            case DrawPhase.Start when _stamp is not null:
                _marks.Add(Mark.Stamped(_stamp, draw.Point, _mirror));
                await Audio.PlayAsync(Sound.Pop);
                break;
            case DrawPhase.Start:
                _current = Mark.Started(_brush, _colour, draw.Point, _mirror);
                _marks.Add(_current);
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
        if (Locked || _marks.Count == 0) return;
        _marks.RemoveAt(_marks.Count - 1);
        _current = null;
        await Audio.PlayAsync(Sound.Drop);
    }

    private Task FinishBoardAsync() => CorrectAsync("Wauw! Det er ren trylleri!");
}
