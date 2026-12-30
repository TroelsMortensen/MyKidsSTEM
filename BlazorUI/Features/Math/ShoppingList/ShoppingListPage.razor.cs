using BlazorUI.Shared.Components;
using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Math.ShoppingList;

/// <summary>Fill the basket with exactly what the list says: the right things, and the right number of each.</summary>
public partial class ShoppingListPage
{
    private const int BasketSize = 12;

    /// <param name="One">Danish with its article ("et æble").</param>
    /// <param name="Many">Danish plural, said after a number.</param>
    private sealed record Good(string Glyph, string One, string Many);

    private sealed record Line(Good Good, int Count);

    /// <summary>A class, not a record: two apples in the basket are two different things.</summary>
    private sealed class Bought(Good good)
    {
        public Good Good { get; } = good;
    }

    // Lines on the list, the most of one thing, and how many kinds there are in the shop.
    private static readonly (int Lines, int Most, int Shelf)[] Levels = [(1, 3, 3), (2, 2, 4), (2, 4, 5), (3, 3, 5), (3, 4, 6)];

    private readonly Deck<Good> _goods = new(
    [
        new("🍎", "et æble", "æbler"), new("🍌", "en banan", "bananer"), new("🍐", "en pære", "pærer"), new("🍋", "en citron", "citroner"),
        new("🥕", "en gulerod", "gulerødder"), new("🥚", "et æg", "æg"), new("🍞", "et brød", "brød"), new("🧀", "en ost", "oste"),
        new("🐟", "en fisk", "fisk"), new("🍅", "en tomat", "tomater")
    ]);

    private readonly List<Bought> _basket = [];
    private Good[] _shelf = [];
    private Line[] _list = [];
    private int _play;

    protected override string GameId => "math/shopping-list";

    protected override void SetupRound()
    {
        _play++;
        _basket.Clear();
        var (lines, most, shelf) = Levels[Round];
        var goods = _goods.Draw(shelf);
        _list = goods.Take(lines).Select(good => new Line(good, Chance.Between(1, most))).ToArray();
        if (lines == 1) _list = [_list[0] with { Count = Chance.Between(2, most) }];
        _shelf = Chance.Shuffled(goods);

        var words = _list.Select(line => line.Count == 1 ? line.Good.One : $"{Danish.Number(line.Count)} {line.Good.Many}").ToArray();
        Prompt = $"Vi skal købe {(words.Length == 1 ? words[0] : $"{string.Join(", ", words[..^1])} og {words[^1]}")}!";
    }

    private int InBasket(Good good) => _basket.Count(bought => bought.Good == good);

    private int Wanted(Good good) => _list.FirstOrDefault(line => line.Good == good)?.Count ?? 0;

    private async Task TakeAsync(DropResult drop)
    {
        if (Locked || _basket.Count >= BasketSize) return;
        _basket.Add(new Bought(_shelf.First(good => good.Glyph == drop.Item)));
        await Audio.PlayAsync(Sound.Drop);
    }

    private async Task PutBackAsync(int index)
    {
        if (Locked || index >= _basket.Count) return;
        _basket.RemoveAt(index);
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task PayAsync() => _shelf.All(good => InBasket(good) == Wanted(good))
        ? CorrectAsync("Flot! Du huskede det hele!")
        : WrongAsync("basket");
}
