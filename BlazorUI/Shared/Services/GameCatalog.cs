using BlazorUI.Shared.Models;

namespace BlazorUI.Shared.Services;

/// <summary>The one list of subjects and games. The home page is built from it.</summary>
public static class GameCatalog
{
    public static IReadOnlyList<SubjectInfo> Subjects { get; } =
    [
        new("math", "Tal", "🔢",
        [
            new("math/number-tiles", "Talfliser", "7️⃣"),
            new("math/count-the-things", "Tæl med", "🐞"),
            new("math/hear-the-number", "Lyt efter tallet", "👂"),
            new("math/feed-the-monster", "Fodr monsteret", "🍪"),
            new("math/order-numbers", "Tal på plads", "🧩"),
            new("math/swap-numbers", "Byt tallene", "🔀"),
            new("math/brick-compare", "Hvem er størst?", "⚖️"),
            new("math/brick-addition", "Byg plus", "➕"),
            new("math/brick-subtraction", "Byg minus", "➖"),
            new("math/brick-missing-addend", "Hvad mangler?", "🧱"),
            new("math/brick-missing-subtrahend", "Hvad forsvandt?", "🎩"),
            new("math/dice-match", "Terninger", "🎲"),
            new("math/kangaroo-jump", "Kænguruhop", "🦘"),
            new("math/share-fairly", "Del lige", "🍰"),
            new("math/ten-friends", "Tiervenner", "🔟"),
            new("math/shop", "Butikken", "🛒"),
            new("math/dot-to-dot", "Prik til prik", "✨"),
            new("math/balance", "Vippen", "🤸"),
            new("math/mystery-box", "Den hemmelige kasse", "📦"),
            new("math/measure", "Hvor lang er den?", "📏"),
            new("math/pizza-slices", "Del pizzaen", "🍕"),
            new("math/clock", "Hvad er klokken?", "🕒"),
            new("math/tens-and-ones", "Tiere og enere", "🧮"),
            new("math/odd-even", "Går det op?", "🍓"),
            new("math/doubles", "Dobbelt op", "✌️"),
            new("math/shopping-list", "Huskesedlen", "🧾")
        ]),
        new("letters", "Bogstaver", "🔤",
        [
            new("letters/letter-tiles", "Bogstavfliser", "🅰️"),
            new("letters/hear-the-letter", "Lyt efter bogstavet", "🎧"),
            new("letters/first-letter", "Første bogstav", "🐱"),
            new("letters/match-cases", "Store og små", "🐘"),
            new("letters/order-letters", "Bogstavtoget", "🚂"),
            new("letters/swap-letters", "Byt bogstaverne", "🔁"),
            new("letters/trace-letter", "Skriv bogstaver", "✏️"),
            new("letters/rhymes", "Rim", "🎤"),
            new("letters/build-word", "Byg ordet", "📝"),
            new("letters/letter-hunt", "Bogstavjagt", "🔠"),
            new("letters/syllables", "Klap ordet", "👏"),
            new("letters/danish-vowels", "Æ, Ø eller Å?", "🏘️"),
            new("letters/en-or-et", "En eller et?", "📬"),
            new("letters/compound-words", "Sæt ord sammen", "🔗"),
            new("letters/where-is-it", "Hvor er musen?", "🐁"),
            new("letters/silly-sentences", "Skøre sætninger", "🤪"),
            new("letters/opposites", "Modsat", "🌗"),
            new("letters/one-or-many", "En eller flere?", "🦆"),
            new("letters/word-search", "Find ordet", "🔍"),
            new("letters/which-monster", "Hvilket monster?", "👾")
        ]),
        new("shapes", "Former og farver", "🎨",
        [
            new("shapes/shape-sorter", "Form i hul", "🔷"),
            new("shapes/colour-mixer", "Bland farver", "🖌️"),
            new("shapes/sort-colours", "Sorter farver", "🌈"),
            new("shapes/mirror", "Spejlbillede", "🦋"),
            new("shapes/build-picture", "Byg et billede", "🏡"),
            new("shapes/jigsaw", "Puslespil", "🖼️"),
            new("shapes/bead-board", "Perleplade", "📿"),
            new("shapes/free-drawing", "Tegn selv", "🖍️", HasSticker: false),
            new("shapes/fitting-piece", "Hvilken brik passer?", "🗝️"),
            new("shapes/colour-by-number", "Mal efter tal", "👩‍🎨"),
            new("shapes/shape-detective", "Formdetektiven", "🕵️"),
            new("shapes/turn-tiles", "Drej brikkerne", "🔄"),
            new("shapes/sticker-scene", "Klisterbilledet", "🏞️", HasSticker: false)
        ]),
        new("logic", "Tænk", "💡",
        [
            new("logic/memory", "Vendespil", "🃏"),
            new("logic/patterns", "Hvad kommer nu?", "🚦"),
            new("logic/shadow-match", "Find skyggen", "🌘"),
            new("logic/robot-path", "Hjælp robotten", "🤖"),
            new("logic/maze", "Labyrint", "🧀"),
            new("logic/odd-one-out", "Hvem passer ikke?", "🙃"),
            new("logic/by-size", "Lille til stor", "🐻"),
            new("logic/what-disappeared", "Hvad er væk?", "🙈"),
            new("logic/picture-sudoku", "Frugtsudoku", "🍇"),
            new("logic/spot-difference", "Find forskellen", "🔎"),
            new("logic/pipes", "Vandrøret", "🚰"),
            new("logic/traffic-jam", "Trafikprop", "🚒"),
            new("logic/treasure-map", "Skattekortet", "🗺️"),
            new("logic/i-spy", "Jeg ser noget", "👀"),
            new("logic/two-rings", "To ringe", "⭕"),
            new("logic/fix-the-path", "Ret vejen", "🐿️"),
            new("logic/number-machine", "Talmaskinen", "🏭"),
            new("logic/gears", "Tandhjul", "⚙️")
        ]),
        new("nature", "Natur", "🌱",
        [
            new("nature/animal-homes", "Hvor bor dyret?", "🦊"),
            new("nature/sink-or-float", "Flyder det?", "⛵"),
            new("nature/growing", "Se det vokse", "🌻"),
            new("nature/weather", "Vejret", "☔"),
            new("nature/day-night", "Dag eller nat?", "🌙"),
            new("nature/magnet", "Magneten", "🧲"),
            new("nature/who-eats", "Hvem spiser hvad?", "🐰"),
            new("nature/body", "Min krop", "👃"),
            new("nature/recycling", "Sorter skrald", "♻️"),
            new("nature/seasons", "Årstiderne", "🍂"),
            new("nature/footprints", "Hvem gik her?", "👣"),
            new("nature/feelings", "Hvordan har de det?", "😢"),
            new("nature/crossing", "Over vejen", "🚸"),
            new("nature/shade", "Solens skygge", "⛱️"),
            new("nature/packing", "Pak kufferten", "🧳"),
            new("nature/weekdays", "Ugedagstoget", "📅")
        ]),
        new("music", "Musik", "🎵",
        [
            new("music/animal-choir", "Dyrekoret", "🐸"),
            new("music/xylophone", "Xylofon", "🎶"),
            new("music/drum-beat", "Slå takten", "🥁"),
            new("music/high-low", "Høj eller lav?", "🐭"),
            new("music/instruments", "Hvilket instrument?", "🎺"),
            new("music/song-maker", "Lav en sang", "🎼", HasSticker: false),
            new("music/knock-knock", "Bank, bank!", "🚪"),
            new("music/fast-slow", "Hurtig eller langsom?", "🐢"),
            new("music/up-down", "Op eller ned?", "🎢"),
            new("music/sound-memory", "Lydvendespil", "🎁"),
            new("music/kitchen-beat", "Køkkenrytmer", "🍳")
        ])
    ];

    public static IEnumerable<GameInfo> StickerGames =>
        Subjects.SelectMany(subject => subject.Games).Where(game => game.HasSticker);

    public static GameInfo Get(string gameId) =>
        Subjects.SelectMany(subject => subject.Games).First(game => game.Id == gameId);

    /// <summary>Finds the game whose route matches a base-relative path, or null when the address is not a game.</summary>
    public static GameInfo? FindByRoute(string relativePath)
    {
        var path = relativePath.Split('?', '#')[0].Trim('/');
        return Subjects.SelectMany(subject => subject.Games)
            .FirstOrDefault(game => game.Id.Equals(path, StringComparison.OrdinalIgnoreCase));
    }
}
