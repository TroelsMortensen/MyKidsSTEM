using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.Shop;

public partial class ShopPage
{
    private const int MaxCoins = 10;

    // Price range and the coins in the purse.
    private static readonly (int Min, int Max, int[] Coins)[] Levels =
        [(1, 3, [1]), (3, 5, [1]), (4, 6, [1, 2]), (5, 8, [1, 2, 5]), (7, 10, [1, 2, 5])];

    private readonly Deck<(string Glyph, string Name)> _things = new(
    [
        ("🍦", "Isen"), ("🧸", "Bamsen"), ("🎈", "Ballonen"), ("🍎", "Æblet"),
        ("🚗", "Bilen"), ("⚽", "Bolden"), ("📖", "Bogen"), ("🍩", "Donutten")
    ]);

    private readonly List<int> _paid = [];
    private int[] _coins = [];
    private string _thing = "";
    private int _price;
    private int _play;

    protected override string GameId => "math/shop";

    protected override void SetupRound()
    {
        _play++;
        _paid.Clear();
        (var min, var max, _coins) = Levels[Round];
        _price = Chance.Between(min, max);
        (_thing, var name) = _things.Draw();
        Prompt = $"{name} koster {Danish.Number(_price)} {(_price == 1 ? "krone" : "kroner")}. Læg pengene på disken!";
    }

    private async Task PayAsync(DropResult drop)
    {
        if (Locked || _paid.Count >= MaxCoins) return;
        _paid.Add(int.Parse(drop.Item));
        await Audio.PlayAsync(Sound.Drop);
    }

    private async Task TakeBackAsync()
    {
        if (Locked || _paid.Count == 0) return;
        _paid.RemoveAt(_paid.Count - 1);
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task CheckAsync() => _paid.Sum() == _price ? CorrectAsync("Tak for handlen!") : WrongAsync("till");
}
