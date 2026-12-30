namespace BlazorUI.Shared.Models;

/// <summary>Random helpers for setting up rounds.</summary>
public static class Chance
{
    public const int FontCount = 8;

    /// <summary>Inclusive at both ends.</summary>
    public static int Between(int min, int max) => Random.Shared.Next(min, max + 1);

    public static T[] Shuffled<T>(IEnumerable<T> items)
    {
        var result = items.ToArray();
        Random.Shared.Shuffle(result);
        return result;
    }

    /// <summary>Shuffles until the order differs from the original. Needs at least two distinct items.</summary>
    public static T[] Scrambled<T>(IReadOnlyList<T> items)
    {
        T[] result;
        do result = Shuffled(items);
        while (result.SequenceEqual(items));
        return result;
    }

    /// <summary>The answer plus distinct wrong options drawn from the pool, in random order.</summary>
    public static T[] Options<T>(T answer, IEnumerable<T> pool, int count) =>
        Shuffled(Shuffled(pool.Where(item => !Equals(item, answer)).Distinct()).Take(count - 1).Append(answer));

    /// <summary>
    /// Ten numbers in counting order with the answer among them: 1 to 10, or any ten in a row when the answers go higher.
    /// </summary>
    public static int[] TenNumbers(int answer, int highest = 10) =>
        Enumerable.Range(Between(int.Max(1, answer - 9), int.Min(answer, highest - 9)), 10).ToArray();

    /// <summary>A font class (see app.css) different from the current one.</summary>
    public static int NextFont(int current = -1)
    {
        int next;
        do next = Random.Shared.Next(FontCount);
        while (next == current);
        return next;
    }
}

/// <summary>Deals items in random order without repeats, reshuffling when it runs out.</summary>
public sealed class Deck<T>(IEnumerable<T> items)
{
    private readonly T[] _items = items.ToArray();
    private readonly Queue<T> _queue = new();

    public T Draw()
    {
        if (_queue.Count == 0)
            foreach (var item in Chance.Shuffled(_items)) _queue.Enqueue(item);
        return _queue.Dequeue();
    }

    /// <summary>Deals distinct items. The count must not exceed the deck size.</summary>
    public T[] Draw(int count)
    {
        if (_queue.Count < count) _queue.Clear();
        return Enumerable.Range(0, count).Select(_ => Draw()).ToArray();
    }
}
