# MyKidsSTEM — Architecture

Living architectural guide for the MyKidsSTEM Blazor WebAssembly app. Update this document when decisions change. Do not invent patterns in code that are not covered here without agreement first.

How to play, run and publish the app is in the [README](../README.md). What the app is for, and how progress is saved, is in [srs.md](srs.md). What every game must follow is in [rules.md](rules.md). What each game does is in [GameIdeas.md](GameIdeas.md).

## Ask-first rule

If you are building something and it is unclear how to approach it based on the rules in this document, **stop and ask** before implementing. Agree on a design together, then document the decision here (before or alongside the implementation) so future work can follow it.

Silent invention of new layers, catalogs, persistence, or cross-cutting services is not allowed.

## What runs where

The app is a static site. The browser downloads it once and runs the games on the device. There is no server code and no database. After the first online visit, the published PWA can start from the service-worker cache.

```mermaid
flowchart LR
  Browser[Tablet browser]
  Cache[Service worker cache]
  App[Blazor app]
  Speech[Device Danish voice]
  Storage[Browser local storage]
  Browser --> Cache
  Cache --> App
  App --> Speech
  App --> Storage
```

| Kind | Lives in | Examples |
|------|----------|----------|
| Pages the child sees | `Pages/`, `Layout/`, each game's page | Home, sticker book, a game |
| Rules of one game | That game's folder under `Features/` | Which answer is right, how a round gets harder |
| Shared game behaviour | `Shared/Components`, `Shared/Services`, `Shared/Models` | Rounds, speech, dragging, saved stars |
| Browser work C# cannot do well | `wwwroot/js/` | Speech, sound effects, touch dragging, finger drawing |
| Install and offline cache | `wwwroot/manifest.webmanifest`, service worker, icons | Home-screen install, start without Wi-Fi after the first visit |

`Program.cs` registers the two shared services, loads saved progress, then starts the app:

- `ProgressStore` and `AudioService` are singletons. They outlive a single page, so stars and the sound setting stay put while the child moves around.
- Progress is loaded before the first render, so the home tiles already show the right stars.
- Nothing else is registered. A helper used by one game stays in that game's folder.

## UI shell

- **Layout** (`MainLayout`): a painted sky, a slim top bar, then the page. There is no sidebar.
- **Top bar**: home (`/`), sticker book (`/stickers`) and sound on or off. The sound button also updates when a game turns sound on. On a game page, `MainLayout` looks up the current address in `GameCatalog` and shows that game's icon and Danish title in the centre. The label is not a link.
- **Front page** (`Pages/Home.razor`): a greeting and one tile per game, grouped by subject. The tiles come from `GameCatalog`. Tapping the mascot speaks the greeting.
- **Sticker book** (`Pages/Stickers.razor`): one slot per completable game, grouped by subject. The slot shows a question mark until that game has been finished, then the game's icon with the ring for its star count. Tapping a slot opens the game.
- **Game pages**: the same top bar stays visible, with the game's name and icon in the centre. Each game wraps its content in `GameFrame`.
- **Missing address**: `Pages/NotFound.razor`.

Links in the top bar are relative (`href=""`, `href="stickers"`), because GitHub Pages serves the app from a sub-path.

## Adding a game

Follow [rules.md](rules.md) for the conventions every game shares.

1. Add a line to `GameCatalog`. The id is both the route and the saved-progress key, so do not rename it later. The Danish title lives there too. Add `wwwroot/icons/{PageName}.svg`, named after the game page without `Page` (`CountTheThings.svg` for `CountTheThingsPage`). `GameInfo.IconSrc` finds that file from the route. *Køen* and *Stakken* are the exceptions: their pages are `QueueGame` and `StackGame`. A completable game gets a sticker automatically. Set `HasSticker: false` only when the child decides the end, so the game has nothing to complete.
2. Create `Features/{Subject}/{Game}/{Game}Page.razor` with `@page "/{id}"` and `@inherits GamePageBase`, and wrap the content in `<GameFrame Game="this">`.
3. In the code-behind, set `GameId`, override `TotalRounds` if it is not 5, and set up each round and its Danish `Prompt` in `SetupRound()`.
4. Report answers with `CorrectAsync()` and `WrongAsync(key)`. Use `StateClass(key, isAnswer)` on answer elements to get the wobble, hint and confirmation styling.
5. Give components that hold their own round state a `@key` that changes every round.
6. Design the layout for a tablet on its side. If the game has a question and a set of answers, use `<GameFrame Game="this" SideBySide="true">`.
7. If the child must hear something, play it from `AfterPromptAsync()`, which runs once the instruction has finished.
8. Add the game to [GameIdeas.md](GameIdeas.md).

A new subject also needs a `.subject-{id}` colour block in `wwwroot/css/app.css`. The id in the route and the id in `GameCatalog` must match.

A game-local component needs an `_Imports.razor` in that game's folder, so the page can use it. Games whose pieces are only used there do this today, for example *Butikken*, *Terninger* and *Byg et billede*.

## How a round runs

`GamePageBase` owns the flow. The game only sets up the round and says whether an answer was right.

1. `SetupRound()` chooses the question and sets `Prompt`.
2. The prompt is spoken. When it has finished, `AfterPromptAsync()` runs. Games that must be heard override that, instead of waiting a guessed number of seconds. Voices differ in speed.
3. A right answer locks the round, plays the reward sound, speaks praise, and either starts the next round or finishes the game.
4. A wrong answer increases `Misses`. From two misses, `ShowHint` is true until the next round.
5. Finishing a completable game records a star through `ProgressStore`, then `GameFrame` shows that game's sticker. The card starts on the previous ring, or on a question mark, and morphs to the new ring. A game with `HasSticker: false` still shows the reward screen, with no star and no sticker.
6. Leaving the game cancels anything still waiting. The lifetime token is cancelled and not disposed, because delayed work may still look at it.

`Locked` is true from a correct answer until the next round. Games ignore further taps while it is set, so a fast child cannot finish the same round twice.

## Folder structure

```text
BlazorUI/
  Features/
    Math/                 # Tal
    Letters/              # Bogstaver
    Shapes/               # Former og farver
    Logic/                # Tænk
    Nature/               # Natur
    Music/                # Musik
    Coding/               # Kodning
      <Game>/
        <Game>Page.razor
        <Game>Page.razor.cs
        <Game>Page.razor.css
        Components/       # when the game has its own small pieces
        Models/           # when the game has its own rules, e.g. a maze or a letter's strokes
        _Imports.razor    # when the page uses those local components
  Shared/
    Components/           # UI used by more than one game
    Services/             # GameCatalog, ProgressStore, AudioService
    Models/               # GameInfo, Danish, Chance, Deck, MazeMap, RobotWorld, PaintMixer, PianoKeys, Toy, stickers
  Layout/
    MainLayout.razor      # sky, top bar, page
  Pages/
    Home.razor
    Stickers.razor
    NotFound.razor
  Program.cs
  wwwroot/
    css/app.css           # colours, answer buttons, fonts. Not game layout.
    js/audio.js
    js/drag.js
    js/draw.js
    fonts/                # bundled, with their licences
    icons/                # one SVG per game, named after the game page
    manifest.webmanifest  # install name, colours, icons
    service-worker.js     # development: no offline cache
    service-worker.published.js
    icon-192.png
    icon-512.png
    icon-512-maskable.png
    favicon.png
```

## Ownership rules

| Area | Owns | Must not |
|------|------|----------|
| `Features/{Subject}/` | One curriculum subject, including coding | Hold UI that another subject also needs |
| `Features/{Subject}/{Game}/` | One game: its page, and optional local components, models or helpers | Reference another game's folder |
| `Shared/` | UI, services and models used by more than one game | Collect one-off game logic |
| `Pages/Home.razor` | The front page and its tiles | Host game play |
| `Layout/MainLayout.razor` | The top bar and the page around it | Game-specific logic |
| `wwwroot/css/app.css` | App-wide look: subject colours, answer buttons, fonts | A single game's layout |

Prefer a small component in the game's `Components/` folder over a large page. Move a component to `Shared/` only once a second game needs it. Ask first if that is unclear.

## Routing

| Route | Page |
|-------|------|
| `/` | `Pages/Home.razor` |
| `/{subject}/{game-slug}` | Game page under `Features/...` |
| `/stickers` | `Pages/Stickers.razor` |

Example: `/math/count-the-things` → `Features/Math/CountTheThings/CountTheThingsPage.razor`.

Subject and game segments are lowercase kebab-case. An unknown address shows the not-found page.

## Naming

- **Folders and types**: English PascalCase matching the game or subject name, for example `CountTheThings` and `CountTheThingsPage`.
- **Route slugs**: kebab-case, for example `count-the-things`.
- **Developer-facing identifiers and file names**: English.
- **Text the child hears or sees**: Danish.

## Razor, CSS, and code-behind

- **CSS**: local stylesheets beside the component or page. App-wide rules stay in `wwwroot/css/app.css`.
- **Logic**: code-behind (`ComponentName.razor.cs`) rather than an `@code` block. The `.razor` file is the markup.
- **Landscape**: sizes that grow with the screen should be limited by both height and width, for example `min(24vh, 14vw)`. A size based on height alone overflows on a squarer tablet.
- **Side by side**: `GameFrame` with `SideBySide="true"` puts the first child on the left and the answers on the right, and makes the answer buttons larger. Stacked pieces inside one half go in a `column`.
- **Upright tablet**: `GameFrame` covers the game with *Vend din tablet!*. The round is kept. This is a cover, not a separate layout.

## Dependency injection

- Register **shared** services in `Program.cs`. Today that is only `ProgressStore` and `AudioService`.
- Keep **game-specific** helpers in the game folder. A maze generator belongs with the maze, not in DI.
- Do not invent service layers without need. Ask first if unsure.

## Navigation and ownership

```mermaid
flowchart TD
  Home[Home tiles] -->|open game| GamePage[Game page]
  GamePage -->|home| Home
  GamePage --> Frame[GameFrame]
  GamePage --> Local[Game components]
  GamePage --> Shared[Shared components]
  Local -.->|no cross-game refs| OtherGame[Another game]
  Frame --> Progress[ProgressStore]
  Frame --> Audio[AudioService]
```

## Shared building blocks

| Piece | Use it when |
|-------|-------------|
| `GamePageBase` | Every game. Rounds, spoken prompt, retry, hint, reward. |
| `GameFrame` | Every game. Speaker, round stars, mascot, caption, confetti, reward, turn-the-tablet cover. |
| `GameIcon` | The game's SVG icon, used on the home tile, the top bar, the sticker and the reward card. |
| `StickerBadge` | A circular sticker: question mark, or the game icon with its bronze, silver, gold, glitter or shimmer ring. |
| `AudioService` + `js/audio.js` | Speech and sounds. Effects and instruments are generated; there are no audio files. |
| `DragArea` + `js/drag.js` | Anything the child drags. A tap, then a tap on the target, always works too. |
| `DrawSurface` + `js/draw.js` | The child traces or draws on an SVG, as in *Skriv bogstaver*, *Labyrint*, *Prik til prik*, *Tegn selv* and *Trafikprop*. |
| `ProgressStore` | Reading or recording stars and the sound setting. A completable game's star count is also its sticker level. |
| `GameCatalog` | The list of subjects and games. The home page and the sticker book are built from it. |
| `Danish` | Spoken number words, letter names and praise. |
| `Chance`, `Deck<T>` | Random round setup, and dealing without repeats. |
| `OrderBoard` | Put distinct items into order. The first item starts in place. |
| `SwapBoard` | Swap items until the row is in order. There is no wrong move. |
| `SortBoard` | Drag each item to the bin it belongs in. |
| `ListenTiles` | Hear a symbol and tap the matching tile. |
| `ExploreTiles` | Tap every tile to hear it. The round ends when all have been heard. |
| `BrickEquation` | Build the missing part of a sum with bricks. |
| `SoundNeeded` | A game that cannot be played by eye. Shows "Slå lyden til" only while sound is off. |
| `StickerBook` | The five sticker levels, and the CSS name for each ring. |
| `PairBoard` | Turn two cards at a time and find the pairs. Two different cards are never a mistake. `ShowAll` leaves every card face up, as in *Kig først*. |
| `Piano` | White piano keys. The page plays the sound, so any instrument can be used. |
| `PaintBench` | A cauldron that takes several drops of paint. |
| `RobotBoard` | A room for the coding robots: walls, a key, a door and a battery. |
| `ProgramPanel` | Cards chosen so far, cards to choose from, clear and run. |
| `CardArt` | The picture of one program card. |
| `ToyArt` | A toy, or a rule about toys, for the sorting machines. |

`SortBoard` takes `SortBin` and `SortItem`. Each item's emoji must be unique on that board, because the drag id is the emoji.

## Rules worth knowing

- **Links and script imports are relative** (`href="stickers"`, `./js/audio.js`), because GitHub Pages serves the app from a sub-path.
- **The service worker is registered with a relative URL** (`service-worker.js`), so it stays under `/<repository>/`. The manifest `start_url` and `scope` are `./` for the same reason.
- **Do not use native HTML drag and drop.** It is unreliable on touch screens. Use `DragArea`.
- **Touch is handled on purpose.** `drag.js` and `draw.js` stop the browser treating a drag as a scroll, which would otherwise swallow the next tap. Draggable items answer when the finger lifts. A normal `click` still covers the keyboard.
- **Inside `Features/`, write `int.Max` or `System.Math`.** The `Features.Math` namespace hides `System.Math`.
- **New types stored as JSON** must be added to the source-generated `ProgressJson` context, or the trimmed published build may fail to read them.
- **Changing the saved format** needs a new version in the storage key (`mykidsstem.progress.v2`), or code that still reads the old one. Saved data is a star count per game id, up to five, and whether sound is muted. The sticker ring is that same star count.
- **Sounds a child must hear** start in `AfterPromptAsync()`. Do not guess with a fixed delay.
- **A number is chosen among ten.** Use `Chance.TenNumbers(answer)`. With `SideBySide`, ten answers are laid out like the keys of a telephone.
- **Design games for landscape only.** Use `SideBySide` when a question and its answers would otherwise stack. Limit large sizes by both height and width.
- **Decimals in SVG or CSS** must use the invariant culture. On a Danish device `1.5` otherwise becomes `1,5`, which the browser rejects. Use whole numbers, or `DrawPoint.ToString()`.
- **SVG `<text>` does not work in Razor**, which has its own `<text>` tag. Use HTML inside `foreignObject`.
- **`OrderBoard` items must be distinct**, so *Byg ordet* cannot use a word with a repeated letter.
- **A new completable game gets a sticker** from its `GameCatalog` line. Do not add a separate sticker list. Games with nothing to complete set `HasSticker: false`.
- **Game icons**: one SVG per game in `wwwroot/icons/`, named after the page. Tiles, the top bar and stickers use `GameIcon`. A new game needs that file.
- **Emoji**: stay with Emoji 12 (2019) or older, so older Android tablets can show them. Most pictures inside a game are still emoji, drawn by the device, so their look differs between Android, Windows and iPhone.
- **Fonts** are bundled in `wwwroot/fonts` with their licences. Nothing is loaded from other sites.
- **Bootstrap is not used.** The template's Bootstrap files were removed.
- **Sound can fail quietly.** `AudioService` never throws for a missing voice or a blocked sound. A silent game is better than a crashed one.

## Hosting

`.github/workflows/deploy-pages.yml` publishes to GitHub Pages on every push to `master`. It can also be started by hand from the Actions tab. The published app is at <https://troelsmortensen.github.io/MyKidsSTEM/>.

The workflow:

1. Sets `<base href>` in `wwwroot/index.html`, and `const base` in `service-worker.published.js`, to the repository path. This happens **before** publish so the service worker integrity hashes match the published files.
2. Publishes `BlazorUI` in Release. That build is trimmed. Publish replaces `service-worker.js` with the contents of `service-worker.published.js` and writes `service-worker-assets.js`.
3. Copies `index.html` to `404.html`, so opening or reloading a game address still loads the app. That address returns status 404 together with the page. This is expected on Pages.
4. Adds `.nojekyll`, so Pages serves files whose names start with `_`, such as `_framework`.

The published service worker caches the app for offline use. Development (`dotnet run`) registers the empty `service-worker.js`, so edits show up without fighting a cache. A new published version is used after every installed window is closed.

Locally, `dotnet run --project BlazorUI` serves the app from `/`. How to open it on the tablet is in the [README](../README.md).

## Out of scope (document when introduced)

These are intentionally not designed yet. When we add any of them, ask first and extend this document:

- Progress shared between devices
- Accounts or a parent mode
- Recorded audio
- A difficulty engine
- A multi-language resource system
- A portrait layout for the games
