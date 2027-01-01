using BlazorUI.Shared.Models;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Letters.PictureBook;

/// <summary>A tiny picture book with one missing word on each page. Pick the chip and hear the page read back.</summary>
public partial class PictureBookPage
{
    private sealed record Chip(string Glyph, string Word);

    private sealed record Page(string Picture, string Before, string After, Chip Answer, Chip[] Others)
    {
        public string Full => $"{Before} {Answer.Word} {After}".Trim();
    }

    private static readonly Page[][] Books =
    [
        [
            new("🐱", "Katten sidder på", "", new("🛏️", "sengen"), [new("🌳", "træet"), new("🚗", "bilen")]),
            new("🥛", "Så drikker den", "", new("🥛", "mælk"), [new("🍎", "æble"), new("🧦", "sok")]),
            new("😴", "Til sidst", "katten.", new("😴", "sover"), [new("🏃", "løber"), new("🎵", "synger")])
        ],
        [
            new("🌧️", "Det", "ude.", new("🌧️", "regner"), [new("☀️", "skinner"), new("❄️", "sner")]),
            new("☂️", "Pigen tager sin", "på.", new("☂️", "paraply"), [new("🎩", "hat"), new("👟", "sko")]),
            new("😊", "Nu bliver hun ikke", ".", new("💧", "våd"), [new("🔥", "varm"), new("🧊", "kold")])
        ],
        [
            new("🌱", "Drengen planter et", "", new("🌰", "frø"), [new("🪨", "sten"), new("🚗", "bil")]),
            new("💧", "Han giver det", "", new("💧", "vand"), [new("🧃", "saft"), new("🎨", "maling")]),
            new("🌻", "Snart vokser en", "op.", new("🌻", "blomst"), [new("🏠", "hus"), new("🐶", "hund")])
        ]
    ];

    private Page[] _book = Books[0];
    private int _page;
    private Chip[] _options = [];
    private int _play;

    protected override string GameId => "letters/picture-book";

    public override int TotalRounds => Books.Length;

    private Page Current => _book[_page];

    protected override void SetupRound()
    {
        _play++;
        _page = 0;
        _book = Books[Round];
        Deal();
        Prompt = "Hvilket ord mangler i bogen?";
    }

    private void Deal() => _options = Chance.Shuffled(Current.Others.Append(Current.Answer));

    private async Task PickAsync(Chip chip)
    {
        if (Locked) return;
        if (chip != Current.Answer)
        {
            await WrongAsync(chip.Word);
            return;
        }

        await Audio.SpeakAsync(Current.Full);
        if (_page + 1 == _book.Length)
        {
            await CorrectAsync("Sikke en fin historie!");
            return;
        }

        _page++;
        Deal();
        Prompt = "Hvilket ord mangler nu?";
        _ = SayPromptAsync();
        StateHasChanged();
        await Audio.PlayAsync(Sound.Drop);
    }
}
