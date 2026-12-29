using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.ShareFairly;

public partial class ShareFairlyPage
{
    private const int Tray = -1;

    private static readonly (int Friends, int Each)[] Levels = [(2, 1), (2, 2), (2, 3), (3, 2), (3, 3)];

    private readonly Deck<string> _faces = new(["🐻", "🐰", "🐱", "🐶", "🐼", "🦊", "🐵"]);
    private readonly Deck<(string Glyph, string Plural)> _foods = new(
        [("🍓", "jordbærrene"), ("🍪", "småkagerne"), ("🍎", "æblerne"), ("🍩", "donutsene"), ("🍬", "bolsjerne")]);

    private string[] _friends = [];
    private int[] _treats = []; // where each treat is: a friend's index, or Tray
    private string _treat = "";
    private int _each;
    private int _play;

    protected override string GameId => "math/share-fairly";

    protected override void SetupRound()
    {
        _play++;
        (var friends, _each) = Levels[Round];
        _friends = _faces.Draw(friends);
        _treats = Enumerable.Repeat(Tray, friends * _each).ToArray();
        (_treat, var plural) = _foods.Draw();
        Prompt = $"Del {plural}, så alle får lige mange!";
    }

    private int CountFor(int place) => _treats.Count(at => at == place);

    private async Task MoveAsync(DropResult drop)
    {
        var place = int.Parse(drop.Target);
        var piece = int.Parse(drop.Item);
        if (Locked || _treats[piece] == place) return;
        _treats[piece] = place;
        await Audio.PlayAsync(place == Tray ? Sound.Pop : Sound.Drop);
    }

    private Task CheckAsync() => Enumerable.Range(0, _friends.Length).All(friend => CountFor(friend) == _each)
        ? CorrectAsync($"Flot! De får {Danish.Number(_each)} hver!")
        : WrongAsync("friends");
}
