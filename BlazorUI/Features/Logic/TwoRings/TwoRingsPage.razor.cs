using BlazorUI.Features.Logic.TwoRings.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.TwoRings;

/// <summary>One ring is for a colour, the other for a shape. What fits both goes in the middle, where they cross.</summary>
public partial class TwoRingsPage
{
    private const string Left = "left", Both = "both", Right = "right";
    private static readonly string[] Zones = [Left, Both, Right];

    // How many pieces belong in the left ring, in both, and in the right ring.
    private static readonly (int Left, int Both, int Right)[] Levels = [(1, 1, 1), (1, 1, 2), (2, 1, 2), (2, 2, 2)];

    private readonly HashSet<Piece> _placed = [];
    private readonly Deck<Hue> _hues = new(Piece.Hues);
    private readonly Deck<Form> _forms = new(Piece.Forms);
    private Piece[] _pieces = [];
    private Hue _hue = Piece.Hues[0];
    private Form _form = Piece.Forms[0];
    private int _play;

    protected override string GameId => "logic/two-rings";

    public override int TotalRounds => Levels.Length;

    private IEnumerable<Piece> Waiting => _pieces.Where(piece => !_placed.Contains(piece));

    protected override void SetupRound()
    {
        _play++;
        _placed.Clear();
        _hue = _hues.Draw();
        _form = _forms.Draw();

        var (left, both, right) = Levels[Round];
        var forms = Chance.Shuffled(Piece.Forms.Where(form => form != _form)).Take(left).Select(form => (_hue, form));
        var hues = Chance.Shuffled(Piece.Hues.Where(hue => hue != _hue)).Take(right).Select(hue => (hue, _form));
        var pieces = Chance.Shuffled(forms.Concat(hues).Concat(Enumerable.Repeat((_hue, _form), both)));
        _pieces = pieces.Select((piece, i) => new Piece($"{piece.Item1.Name}-{piece.Item2.Name}-{i}", piece.Item1, piece.Item2)).ToArray();
        Prompt = $"{_hue.Name} ting i den ene ring, {_form.Name} i den anden. Hvad skal være i midten?";
        Prompt = char.ToUpperInvariant(Prompt[0]) + Prompt[1..];
    }

    private string ZoneOf(Piece piece) => piece.Hue != _hue ? Right : piece.Form == _form ? Both : Left;

    private async Task DropAsync(DropResult drop)
    {
        var piece = _pieces.First(piece => piece.Id == drop.Item);
        if (Locked || _placed.Contains(piece)) return;
        if (ZoneOf(piece) != drop.Target)
        {
            await WrongAsync(piece.Id);
            return;
        }

        _placed.Add(piece);
        if (_placed.Count == _pieces.Length) await CorrectAsync($"Flot! {_hue.Name} {_form.Name} passer i begge ringe!");
        else await Audio.PlayAsync(Sound.Drop);
    }
}
