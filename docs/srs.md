# MyKidsSTEM — Software Requirements Specification

Living product and requirements document for MyKidsSTEM. Update this file as goals and tasks change.

## Purpose

MyKidsSTEM is a free, gamified learning app for a child around **4 years old**. It covers **math, letters, shapes and colours, logic, nature and music**, and more subjects can be added.

Inspiration: short, playful learning sessions in the spirit of apps like [Albert](https://hejalbert.dk/) — mix of simple challenges and game feel, suitable for preschool attention spans.

## Goals

- Deliver short, enjoyable learning sessions on a browser (tablet-friendly).
- Start with basic math activities appropriate for ~age 4.
- Keep the child UI **symbol- and glyph-first**; use Danish text only where words are necessary.
- Keep the codebase structured so new subjects and games can be added cleanly (see architecture).

## Non-goals (for now)

- Monetization or subscriptions
- User accounts / login
- Saving progress on a server or across devices (stars and stickers live in the browser's local storage only)
- Parent dashboard
- Dense text-heavy UI
- Timers, scores that can go down, or any way to lose

## Users

| Role | Role in product |
|------|-----------------|
| Child (primary) | Plays games from the home tile grid |
| Parent (secondary) | May launch the app; no dedicated parent features yet |

## Tech stack

| Item | Choice |
|------|--------|
| UI app | Blazor WebAssembly (`BlazorUI`) |
| Runtime | .NET 10 |
| Host | GitHub Pages (static files, no backend); see the workflow in `.github/workflows/deploy-pages.yml` |
| Main device | Android tablet (Chrome), touch first |
| Docs | `docs/` (this SRS, architecture, game ideas, testing) |

## UX principles

- Slim **top bar** with a **Home** control that returns to the front page.
- Front page is a **tile layout** of games; a tile opens that game.
- **Games are played in landscape only.** Held upright, a game shows a "turn your tablet" picture and keeps the round. The home page and sticker book work both ways.
- Large tap targets suitable for a young child.
- Prefer symbols/glyphs over sentences.
- **Wrong answer:** a gentle wobble, then try again. After two misses the game shows a hint. Unlimited tries.
- **Finished game:** one star for that game (three at most) and a new sticker for the sticker book.
- **Speech:** instructions are spoken in Danish. If sound is off or the device has no Danish voice, the line is shown as text so a grown-up can read it aloud.

## Language

| Audience | Language |
|----------|----------|
| Developer docs, code, file names | English |
| User-visible strings | Danish |
| Child-facing preference | Symbols and glyphs over text |

## Architecture

Structural rules, folder layout, routing, and the ask-first living-document process live in [architecture.md](architecture.md). Follow that guide when implementing; if something is unclear, ask before inventing a pattern.

## Task tracker

Work is tracked as numbered tasks with nested checkboxes. When a new game or feature is planned, add a task subsection that describes **what** and **how it should work**, then break it into sub-tasks. Mark items `[x]` when done. Follow [architecture.md](architecture.md); if anything is unclear, ask first and update the docs.

### Task 1 — Docs

Establish living developer docs so structure and product intent stay agreed before (and while) building.

- [x] Create `docs/` folder
- [x] Write `docs/architecture.md` (shell, Features/Shared layout, conventions, ask-first rule)
- [x] Write `docs/srs.md` (purpose, goals, stack, UX/language, task tracker)
- [x] Document CSS preference: local stylesheets (`.razor.css`)
- [x] Document code-behind preference: `.razor.cs` partials instead of `@code` blocks
- [x] Rework task tracker into detailed subsections with sub-tasks

### Task 2 — Replace shell layout

Replace the Blazor template sidebar/nav shell with the kid-facing layout described in architecture: slim top bar + content area.

**Expected result:** every page (home and games) shows a slim top bar with a Home control that navigates to `/`. No sidebar / template nav.

- [x] Update `Layout/MainLayout.razor` to slim top bar + `@Body` (remove sidebar / `NavMenu` usage)
- [x] Add `MainLayout.razor.cs` if layout logic is needed (prefer code-behind over `@code`)
- [x] Style via `MainLayout.razor.css` (local stylesheet); strip or stop relying on template sidebar styles
- [x] Implement Home control in the top bar (navigates to `/`)
- [x] Verify home and a placeholder/game page both render inside the new shell

### Task 3 — Home tile grid

Front page is a tile layout of games. Tiles are built from `Shared/Services/GameCatalog.cs` (originally hardcoded; changed when the library grew).

**Expected result:** `/` shows a child-friendly tile grid. Tiles navigate to game routes. Until real games exist, tiles may point at placeholder routes or be limited to games that are ready.

- [x] Rework `Pages/Home.razor` into a tile grid layout (markup only in `.razor`)
- [x] Add `Home.razor.cs` / `Home.razor.css` as needed
- [x] Define a tile entry shape (`GameInfo`: id/route, title, glyph) in one central game list
- [x] Add at least one tile wiring (real game or temporary placeholder) to prove navigation
- [x] Keep tap targets large; prefer symbols/glyphs over text on tiles

### Task 4 — First math game scaffold

Create the first subject/game folder under `Features/Math/...` so the architecture is real in the repo. **Gameplay rules are not locked yet** — this task is structure + navigation only. When we design the actual game, add a new task (or extend this one) with how the game should work, then implement.

**Expected result:** a routable page under `Features/Math/{Game}/` reachable from a home tile, using code-behind + local CSS, with room for small components.

- [x] Agree game folder/page name (ask if not decided) and document the route (`/math/{game-slug}`)
- [x] Create `Features/Math/{Game}/` with `{Game}Page.razor`, `.razor.cs`, `.razor.css`
- [x] Add empty or minimal `Components/` under the game folder as needed
- [x] Register `@page` route following `/{subject}/{game-slug}`
- [x] Add hardcoded home tile linking to this game
- [x] Placeholder content only until gameplay is designed (no invented game rules)

### Task 5 — Retire template samples

Remove template demo pages/assets that conflict with the kid app shell and home-as-tile-grid model.

- [x] Remove or stop linking `Pages/Counter.razor`
- [x] Remove or stop linking `Pages/Weather.razor` and `wwwroot/sample-data/weather.json` if unused
- [x] Remove `Layout/NavMenu.razor` (+ CSS) if fully replaced by the new shell
- [x] Clean leftover template copy/styles that are no longer referenced
- [x] Confirm app builds and `/` + game route still work

### Task 6 — First full game library

Build the app in one go: shared foundation plus 27 games. How each game plays is listed in [GameIdeas.md](GameIdeas.md); how to check them is in [testing.md](testing.md).

- [x] Shared round flow, hints, rewards and mascot (`GamePageBase`, `GameFrame`)
- [x] Danish speech and sound effects, touch drag and drop, local progress, central game list
- [x] Math (11), Letters (6), Shapes (2), Logic (4), Nature (2), Music (2)
- [x] Sticker book and sound on/off in the top bar
- [x] GitHub Pages deployment workflow (started by hand)
- [ ] Test on the real Android tablet, see [testing.md](testing.md)
- [ ] First deployment to GitHub Pages

### Task 7 — More games

Grow the library from 27 to 49 games by building the ideas left over from Task 6. How each one plays is listed in [GameIdeas.md](GameIdeas.md).

- [x] Math (+5), Letters (+3), Shapes (+3), Logic (+4), Nature (+4), Music (+3)
- [x] Shared sorting board and finger-drawing surface
- [x] 20 more stickers, 60 in all
- [x] All games laid out for landscape only
- [ ] Test the new games on the real Android tablet, especially the sound of the music games

## Later / parked

Not designed yet; revisit when ready (promote into numbered tasks when we start them):

- More games: unbuilt ideas are at the bottom of [GameIdeas.md](GameIdeas.md)
- Recorded voice in place of the browser voice
- Letter sounds (phonics) in addition to letter names
- Difficulty that adapts to the child (today each game simply gets harder round by round)
- Installable / offline app
- Parent page (reset progress, choose subjects)
