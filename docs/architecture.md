# MyKidsSTEM — Architecture

Living architectural guide for the MyKidsSTEM Blazor WebAssembly app. Update this document when decisions change; do not invent patterns in code that are not covered here without agreement first.

## Ask-first rule

If you are building something and it is unclear how to approach it based on the rules in this document, **stop and ask** before implementing. Agree on a design together, then document the decision here (before or alongside the implementation) so future work can follow it.

Silent invention of new layers, catalogs, persistence, or cross-cutting services is not allowed.

## UI shell

- **Layout**: slim top bar + main content (`@Body`). Replace the template sidebar layout with this kid-facing shell.
- **Top bar**: Home (`/`), sticker book (`/stickers`) and sound on/off.
- **Front page**: tile grid of games. Clicking a tile navigates to that game’s page.
- **Game pages**: use the same layout (top bar remains visible).
- **Home tiles**: built from the central game list, `Shared/Services/GameCatalog.cs`. See [Adding a game](#adding-a-game).

## Adding a game

1. Add a line to `GameCatalog`. The id is both the route and the saved-progress key, so do not rename it later.
2. Create `Features/{Subject}/{Game}/{Game}Page.razor` with `@page "/{id}"` and `@inherits GamePageBase`, and wrap the content in `<GameFrame Game="this">`.
3. In the code-behind, set `GameId`, override `TotalRounds` if it is not 5, and set up each round and its Danish `Prompt` in `SetupRound()`.
4. Report answers with `CorrectAsync()` and `WrongAsync(key)`. Use `StateClass(key, isAnswer)` on answer elements to get the wobble, hint and confirmation styling.
5. Give components that hold their own round state a `@key` that changes every round.
6. Test it as described in [testing.md](testing.md).

A new subject also needs a `.subject-{id}` colour block in `wwwroot/css/app.css`.
## Target folder structure

Target layout under `BlazorUI/` (folders are created as features are built; this describes the intended structure):

```text
BlazorUI/
  Features/
    Math/
      CountTheThings/          # illustrative example only
        CountTheThingsPage.razor
        CountTheThingsPage.razor.cs
        CountTheThingsPage.razor.css
        Components/
        Models/                # when game-specific
        Services/              # when game-specific
    Spelling/                  # future subject
  Shared/
    Components/                # cross-game UI (tiles, big buttons, feedback)
    Services/                  # cross-cutting services when introduced
    Models/                    # shared contracts when needed
  Layout/
    MainLayout.razor           # slim top bar + @Body
  Pages/
    Home.razor                 # front page, built from GameCatalog; root route
    Stickers.razor             # sticker book
  Program.cs                   # DI registration for shared services
```
## Ownership rules

| Area | Owns | Must not |
|------|------|----------|
| `Features/{Subject}/` | One curriculum subject (`Math`, `Spelling`, …) | Hold cross-subject shared UI |
| `Features/{Subject}/{Game}/` | One game: routable page + small components; optional game-local Models/Services | Reference another game’s folder |
| `Shared/` | Reusable UI and cross-cutting services/models used by more than one game | Become a dumping ground for one-off game logic |
| `Pages/Home.razor` | Root route and game tiles | Host game play UI |
| `Layout/MainLayout.razor` | Shell chrome (top bar + content region) | Game-specific logic |

Prefer small components under each game’s `Components/` folder rather than large monolithic page files.

## Routing conventions

| Route | Page |
|-------|------|
| `/` | `Pages/Home.razor` |
| `/{subject}/{game-slug}` | Game page under `Features/...` |
| `/stickers` | `Pages/Stickers.razor` |

Example: `/math/count-the-things` → `Features/Math/CountTheThings/CountTheThingsPage.razor`.

Subject and game segments in the URL are lowercase kebab-case.

## Naming

- **Folders and types**: English PascalCase matching the game or subject name (e.g. `CountTheThings`, `CountTheThingsPage`).
- **Route slugs**: kebab-case (e.g. `count-the-things`).
- **All developer-facing identifiers and file names**: English.

## Language boundary

| Context | Language |
|---------|----------|
| Docs, code, file/folder names, identifiers | English |
| User-visible UI strings (when introduced) | Danish |
| Preference for the child UI | Symbols and glyphs over text |

## Razor, CSS, and code-behind

- **CSS**: prefer **local stylesheets** colocated with the component or page (`ComponentName.razor.css` / scoped CSS). Avoid dumping game- or component-specific rules into a global stylesheet when a local sheet will do. Shared look-and-feel that truly applies app-wide may live in a global CSS file; ask first if the boundary is unclear.
- **Logic**: prefer **code-behind classes** (`ComponentName.razor.cs` as a partial class) over `@code { ... }` blocks at the bottom of `.razor` files. Keep the Razor file focused on markup; put C# in the code-behind.

## Dependency injection

- Register **shared** services in `Program.cs`.
- Keep **game-specific** helpers local to the game folder when possible.
- Register a game helper in DI only if it is reused or must be injected; do not invent service layers without need (ask first if unsure).

## Navigation and ownership

```mermaid
flowchart TD
  Home[HomeTiles] -->|navigate| GamePage[GamePage]
  GamePage -->|Home button| Home
  GamePage --> GameComponents[GameComponents]
  GamePage --> SharedComponents[SharedComponents]
  GameComponents -.->|no cross-game refs| OtherGame[OtherGameFolder]
```

## Shared building blocks

| Piece | Responsibility |
|-------|----------------|
| `GamePageBase` | Rounds, spoken prompt, retry, hint after two misses, reward |
| `GameFrame` | Speaker button, progress dots, mascot, captions, confetti, reward screen, "turn your tablet" cover |
| `AudioService` + `wwwroot/js/audio.js` | Danish speech (browser voices) and generated sound effects; no audio files |
| `DragArea` + `wwwroot/js/drag.js` | Touch drag and drop, always with tapping as an alternative |
| `DrawSurface` + `wwwroot/js/draw.js` | An SVG that reports where the finger is, for tracing and mazes |
| `ProgressStore` | Stars, stickers and the sound setting in local storage |
| `Danish`, `Chance`, `Deck<T>` | Danish words, random round setup, dealing without repeats |
| `OrderBoard`, `SwapBoard`, `SortBoard`, `ListenTiles`, `ExploreTiles`, `BrickEquation` | Mechanics used by more than one game |
| `SoundNeeded` | A "turn the sound on" button for games that cannot be played by eye; shown only when sound is off |

Rules worth knowing:

- **Links and script imports are relative** (`href="stickers"`, not `/stickers`), because GitHub Pages serves the app from a sub-path.
- **Do not use native HTML drag and drop**; it is unreliable on touch screens. Use `DragArea`.
- **Inside `Features/`, write `int.Max` or `System.Math`**: the `Features.Math` namespace hides `System.Math`.
- **New types stored as JSON** must be added to the source-generated `ProgressJson` context, or the trimmed published build may fail to read them.
- **Changing the saved format** needs a new version in the storage key (`mykidsstem.progress.v1`) or code that still reads the old one.
- **Sounds a child must hear** start in `AfterPromptAsync()`, which runs when the instruction has been spoken. Do not guess with a fixed delay; voices differ in speed.
- **Design games for landscape only.** If a game has a question and a set of answers, use `<GameFrame SideBySide="true">` instead of stacking them. Limit large sizes by both height and width, such as `min(24vh, 14vw)`, or they will not fit squarer tablets.
- **Decimals in SVG or CSS** must be written with the invariant culture. On a Danish device `1.5` otherwise becomes `1,5`, which the browser rejects. Use whole numbers, or `DrawPoint.ToString()`.
- **SVG `<text>` does not work in Razor**, which has its own `<text>` tag. Use HTML inside `foreignObject`.
- **`OrderBoard` items must be distinct**, so *Byg ordet* cannot use words with a repeated letter.
- **Add stickers only at the end** of the list in `StickerBook`. Children keep the stickers they have won by position.
- **Emoji**: stay with Emoji 12 (2019) or older, so older Android tablets can show them.
- **Fonts** are bundled in `wwwroot/fonts` with their licences; nothing is loaded from other sites.

## Hosting

`.github/workflows/deploy-pages.yml` publishes to GitHub Pages when started by hand. It sets `<base href>` to the repository path and copies `index.html` to `404.html`, so that opening or reloading a game address works. Such addresses return status 404 along with the app; that is expected on Pages.

## Out of scope (document when introduced)

These are intentionally not designed yet. When we add any of them, ask first and extend this document:

- Progress shared between devices
- Accounts or parent mode
- Recorded audio
- Difficulty engine
- Multi-language resource system
