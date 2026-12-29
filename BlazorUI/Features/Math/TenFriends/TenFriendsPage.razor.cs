using BlazorUI.Shared.Models;

namespace BlazorUI.Features.Math.TenFriends;

public partial class TenFriendsPage
{
    // How many are missing.
    private static readonly (int Min, int Max)[] Levels = [(1, 2), (3, 4), (5, 5), (6, 7), (2, 9)];

    private int[] _options = [];
    private int _filled;
    private int _play;

    protected override string GameId => "math/ten-friends";

    protected override void SetupRound()
    {
        _play++;
        var (min, max) = Levels[Round];
        var missing = Chance.Between(min, max);
        _filled = 10 - missing;
        _options = Chance.Options(missing, Enumerable.Range(1, 9), Round < 2 ? 3 : 4);
        Prompt = $"Der er {Danish.Number(_filled)} æg. Hvor mange mangler, før der er ti?";
    }

    private Task PickAsync(int option) => option == 10 - _filled
        ? CorrectAsync($"{Danish.Number(_filled)} og {Danish.Number(option)} er ti!")
        : WrongAsync(option.ToString());
}
