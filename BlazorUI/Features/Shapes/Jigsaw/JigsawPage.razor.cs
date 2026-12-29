using BlazorUI.Features.Shapes.Jigsaw.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Shapes.Jigsaw;

/// <summary>A picture cut into squares. The finished picture shows faintly on the board as a guide.</summary>
public partial class JigsawPage
{
    private static readonly (int Columns, int Rows)[] Levels = [(2, 2), (3, 2), (3, 3), (4, 3)];

    private readonly Deck<Scene> _scenes = new(Scene.All);
    private Scene _scene = Scene.All[0];
    private bool[] _placed = [];
    private int[] _pieces = [];
    private int _columns;
    private int _rows;
    private int _play;

    protected override string GameId => "shapes/jigsaw";

    public override int TotalRounds => Levels.Length;

    private int HintPiece => _pieces.FirstOrDefault(piece => !_placed[piece], -1);

    protected override void SetupRound()
    {
        _play++;
        (_columns, _rows) = Levels[Round];
        _scene = _scenes.Draw();
        _placed = new bool[_columns * _rows];
        _pieces = Chance.Scrambled(Enumerable.Range(0, _placed.Length).ToArray());
        Prompt = "Saml puslespillet!";
    }

    private async Task PlaceAsync(DropResult drop)
    {
        var slot = int.Parse(drop.Target);
        if (Locked || _placed[slot]) return;
        if (drop.Item != drop.Target)
        {
            await WrongAsync(drop.Target);
            return;
        }

        _placed[slot] = true;
        await Audio.PlayAsync(Sound.Drop);
        if (_placed.All(placed => placed)) await CorrectAsync($"Flot! Det er {_scene.Name}!");
    }
}
