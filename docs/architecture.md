# MyKidsSTEM — Architecture

Living architectural guide for the MyKidsSTEM Blazor WebAssembly app. Update this document when decisions change; do not invent patterns in code that are not covered here without agreement first.

## Ask-first rule

If you are building something and it is unclear how to approach it based on the rules in this document, **stop and ask** before implementing. Agree on a design together, then document the decision here (before or alongside the implementation) so future work can follow it.

Silent invention of new layers, catalogs, persistence, or cross-cutting services is not allowed.

## UI shell

- **Layout**: slim top bar + main content (`@Body`). Replace the template sidebar layout with this kid-facing shell.
- **Top bar (current)**: Home control only. Home navigates to the front page (`/`). More top-bar chrome may be added later; keep the bar in place as the extension point.
- **Front page**: tile grid of games. Clicking a tile navigates to that game’s page.
- **Game pages**: use the same layout (top bar remains visible).
- **Home tile list**: **hardcoded** on `Pages/Home.razor`. Adding a game means:
  1. Create the game under `Features/{Subject}/{Game}/`
  2. Manually add a tile on the home page that links to the game route

There is no game catalog or registry until we explicitly decide to add one (ask first).

## Target folder structure

Target layout under `BlazorUI/` (folders are created as features are built; this describes the intended structure):

```text
BlazorUI/
  Features/
    Math/
      CountTheThings/          # illustrative example only
        CountTheThingsPage.razor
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
    Home.razor                 # hardcoded tile front page; root route
  Program.cs                   # DI registration for shared services
```

## Ownership rules

| Area | Owns | Must not |
|------|------|----------|
| `Features/{Subject}/` | One curriculum subject (`Math`, `Spelling`, …) | Hold cross-subject shared UI |
| `Features/{Subject}/{Game}/` | One game: routable page + small components; optional game-local Models/Services | Reference another game’s folder |
| `Shared/` | Reusable UI and cross-cutting services/models used by more than one game | Become a dumping ground for one-off game logic |
| `Pages/Home.razor` | Root route and hardcoded game tiles | Host game play UI |
| `Layout/MainLayout.razor` | Shell chrome (top bar + content region) | Game-specific logic |

Prefer small components under each game’s `Components/` folder rather than large monolithic page files.

## Routing conventions

| Route | Page |
|-------|------|
| `/` | `Pages/Home.razor` |
| `/{subject}/{game-slug}` | Game page under `Features/...` |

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

## Out of scope (document when introduced)

These are intentionally not designed yet. When we add any of them, ask first and extend this document:

- Persistence / progress storage
- Accounts or parent mode
- Audio pipeline
- Difficulty engine
- Game catalog / registry service
- Multi-language resource system
