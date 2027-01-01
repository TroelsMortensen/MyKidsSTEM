using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.BubblePop;

/// <summary>Pop only the bubbles that match the round. The others stay, and nothing is lost by waiting.</summary>
public partial class BubblePopPage
{
    private sealed record Bubble(int Id, string Face, string Kind);

    private static readonly (string Prompt, string Kind, int Count, int Extra)[] Levels =
    [
        ("Pop alle de blå bobler!", "blue", 4, 4),
        ("Pop alle boblerne med bogstavet S!", "letter", 4, 5),
        ("Pop alle de røde bobler!", "red", 5, 5),
        ("Pop alle boblerne med tallet 3!", "three", 4, 6),
        ("Pop alle de gule bobler!", "yellow", 6, 6)
    ];

    private readonly List<Bubble> _bubbles = [];
    private readonly HashSet<int> _popped = [];
    private string _kind = "blue";
    private int _wanted;
    private int _play;

    protected override string GameId => "logic/bubble-pop";

    public override int TotalRounds => Levels.Length;

    protected override void SetupRound()
    {
        _play++;
        _popped.Clear();
        _bubbles.Clear();
        var (prompt, kind, count, extra) = Levels[Round];
        _kind = kind;
        _wanted = count;
        Prompt = prompt;

        var id = 0;
        foreach (var _ in Enumerable.Range(0, count)) _bubbles.Add(Make(id++, true));
        foreach (var _ in Enumerable.Range(0, extra)) _bubbles.Add(Make(id++, false));
        var mixed = Chance.Shuffled(_bubbles);
        _bubbles.Clear();
        _bubbles.AddRange(mixed);
    }

    private Bubble Make(int id, bool match) => _kind switch
    {
        "letter" => new(id, match ? "S" : Chance.Shuffled("ABCDEFGHKMNOPRT")[0].ToString(), match ? "letter" : "other"),
        "three" => new(id, match ? "3" : Chance.Between(1, 9) is var n && n == 3 ? "4" : n.ToString(), match ? "three" : "other"),
        "red" => new(id, match ? "🔴" : Chance.Shuffled(["🔵", "🟡", "🟢", "🟣"])[0], match ? "red" : "other"),
        "yellow" => new(id, match ? "🟡" : Chance.Shuffled(["🔵", "🔴", "🟢", "🟣"])[0], match ? "yellow" : "other"),
        _ => new(id, match ? "🔵" : Chance.Shuffled(["🔴", "🟡", "🟢", "🟣"])[0], match ? "blue" : "other")
    };

    private bool Matches(Bubble bubble) => bubble.Kind == _kind;

    private async Task PopAsync(Bubble bubble)
    {
        if (Locked || _popped.Contains(bubble.Id)) return;
        if (!Matches(bubble))
        {
            await WrongAsync(bubble.Id.ToString());
            return;
        }

        _popped.Add(bubble.Id);
        await Audio.PlayAsync(Sound.Pop);
        if (_popped.Count == _wanted) await CorrectAsync();
    }
}
