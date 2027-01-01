# MyKidsSTEM — Software Requirements Specification

Living product and requirements document for MyKidsSTEM. Update this file as goals and tasks change. How the code is organised is in [architecture.md](architecture.md). What each game does is in [GameIdeas.md](GameIdeas.md). How to check the app is in [testing.md](testing.md). How to play, run and publish it is in the [README](../README.md).

## Purpose

MyKidsSTEM is a free, gamified learning app for a child around **4 years old**. It covers **math, letters, shapes and colours, logic, nature and music**, and more subjects can be added.

Inspiration: short, playful learning sessions in the spirit of apps like [Albert](https://hejalbert.dk/). A mix of simple challenges and game feel, suitable for preschool attention spans.

## Goals

- Deliver short, enjoyable learning sessions in a browser, on a tablet held on its side.
- Offer a large library of games across the six subjects. The library now has **104 games**.
- Keep the child UI **symbol- and glyph-first**. Use Danish speech, and Danish text only where words are necessary.
- Keep the codebase structured so new subjects and games can be added cleanly (see [architecture.md](architecture.md)).

## Non-goals (for now)

- Monetization or subscriptions
- User accounts / login
- Saving progress on a server or across devices. Stars, stickers and the sound setting live in this browser's local storage only.
- A parent dashboard
- Dense, text-heavy UI
- Timers, scores that can go down, or any way to lose a game
- Playing the games with the tablet held upright. The home page and the sticker book still work that way.

## Users

| Role | Role in product |
|------|-----------------|
| Child (primary) | Plays games from the home tile grid |
| Parent (secondary) | Opens the app, may read a shown instruction aloud, and can turn sound off. There is no parent page. |

## Library

The home page lists games from one place, `GameCatalog`. A tile shows an **emoji**, the Danish title, and up to three stars.

| Subject | Danish title | Games |
|---------|--------------|------:|
| Math | Tal | 26 |
| Letters | Bogstaver | 20 |
| Shapes and colours | Former og farver | 13 |
| Logic | Tænk | 18 |
| Nature | Natur | 16 |
| Music | Musik | 11 |

More ideas are in [GameIdeas.md](GameIdeas.md), grouped into those still open, those partly covered, and those already covered.

## Tech stack

| Item | Choice |
|------|--------|
| UI app | Blazor WebAssembly (`BlazorUI`) |
| Runtime | .NET 10 |
| Host | GitHub Pages (static files, no backend). Published at <https://troelsmortensen.github.io/MyKidsSTEM/>. See `.github/workflows/deploy-pages.yml`. |
| Main device | Android tablet (Chrome), touch first, held on its side |
| Speech | The device's own Danish voice |
| Pictures | Emoji drawn by the device, plus a few drawn shapes and the mascot. No icon files. |
| Docs | The [README](../README.md), and `docs/` (this SRS, architecture, game ideas, testing, todo, rules) |

## Screens

| Screen | Route | What it is |
|--------|-------|------------|
| Home | `/` | Greeting, mascot, and the six subjects with their game tiles |
| Sticker book | `/stickers` | Won stickers, and empty places for the ones still to win. Tapping a won sticker makes a sound. |
| A game | `/{subject}/{game}` | The game, with the shared game bar |
| Missing page | any other address | A short "not found" page with a way home |

Every screen keeps the same slim top bar: home, the sticker book, and sound on or off.

## How a game works

1. The game speaks a Danish instruction. 🔊 repeats it.
2. The child plays a short round. Most games have about five rounds, and later rounds are a little harder.
3. A right answer brings confetti and the next round. A finished round is a star in the game bar.
4. A wrong answer wobbles. Nothing is taken away, and the child may try again.
5. After two misses in the same round, the game shows a hint.
6. Finishing the last round gives one star for that game, up to three, and the next sticker. When the sticker book is full, the reward is a trophy.
7. The reward screen offers play again, or home.

Some games have nothing to get wrong, so the wobble and the hint do not apply: *Vendespil* and *Lydvendespil* never count a mistake, *Vandrøret*, *Trafikprop*, *Drej brikkerne* and *Solens skygge* have no wrong moves and show a hint after a number of moves instead, the swap games have no wrong moves, and *Skriv bogstaver*, *Labyrint*, *Slå takten*, the free-play tiles, *Xylofon*, *Tegn selv*, *Klisterbilledet* and *Lav en sang* have no wrong answers. *Tegn selv*, *Klisterbilledet* and *Lav en sang* are a single round, and the child decides when it is finished. The drawing, the sticker picture and the song are not saved.

## UX principles

- Slim **top bar** with home, the sticker book and sound on or off.
- Front page is a **tile layout**, grouped by subject. A tile opens that game and shows how many times it has been finished.
- **Games are played in landscape only.** Held upright, a game is covered by a "turn your tablet" picture and keeps the round. Home stays available. The home page and the sticker book work both ways. A website cannot force the tablet to rotate, so Android auto-rotate must be on.
- Large tap targets suitable for a young child.
- Prefer symbols and glyphs over sentences.
- **Wrong answer:** a gentle wobble, then try again. After two misses the game shows a hint. Unlimited tries.
- **Choosing a number:** always ten numbers to choose from, so the answer cannot easily be guessed. They stand in counting order, except in *Lyt efter tallet*, where the child must recognise the number.
- **Finished game:** one star for that game (three at most) and a new sticker for the sticker book. The book holds 60 stickers.
- **Speech:** instructions are spoken in Danish. If sound is off, or the device has no Danish voice, the line is shown as text so a grown-up can read it aloud.
- *Høj eller lav?*, *Hvilket instrument?*, *Hurtig eller langsom?*, *Lav en sang*, *Op eller ned?* and *Lydvendespil* need sound. With sound off they show a button that turns it on.
- Browsers block sound until the first touch. A game opened by its address stays quiet until then, and then the instruction is spoken.

## Progress

- Saved only in the browser that is playing, under `mykidsstem.progress.v1`.
- Each finished game adds one star for that game, up to three, and one sticker, until the book of 60 is full.
- The sound setting is saved with them.
- Unreadable saved data does not stop the app. It starts from zero.
- Clearing the site's data, or playing in another browser or on another device, starts over.

## Language

| Audience | Language |
|----------|----------|
| Developer docs, code, file names | English |
| User-visible strings | Danish |
| Child-facing preference | Symbols and glyphs over text |

## Architecture

Structural rules, folder layout, routing, and the ask-first living-document process live in [architecture.md](architecture.md). Follow that guide when implementing. If something is unclear, ask before inventing a pattern.

## Task tracker

Work is tracked as numbered tasks with nested checkboxes. When a new game or feature is planned, add a task subsection that describes **what** and **how it should work**, then break it into sub-tasks. Mark items `[x]` when done. Follow [architecture.md](architecture.md). If anything is unclear, ask first and update the docs.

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

**Expected result:** `/` shows a child-friendly tile grid. Tiles navigate to game routes.

- [x] Rework `Pages/Home.razor` into a tile grid layout (markup only in `.razor`)
- [x] Add `Home.razor.cs` / `Home.razor.css` as needed
- [x] Define a tile entry shape (`GameInfo`: id/route, title, glyph) in one central game list
- [x] Add at least one tile wiring to prove navigation
- [x] Keep tap targets large; prefer symbols/glyphs over text on tiles

### Task 4 — First math game scaffold

Create the first subject/game folder under `Features/Math/...` so the architecture is real in the repo. The later games replaced the placeholder.

- [x] Agree game folder/page name and document the route (`/math/{game-slug}`)
- [x] Create `Features/Math/{Game}/` with `{Game}Page.razor`, `.razor.cs`, `.razor.css`
- [x] Add empty or minimal `Components/` under the game folder as needed
- [x] Register `@page` route following `/{subject}/{game-slug}`
- [x] Add a home tile for the game
- [x] Placeholder content only until gameplay was designed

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
- [x] GitHub Pages deployment workflow
- [ ] Test on the real Android tablet, see [testing.md](testing.md)
- [x] First deployment to GitHub Pages

### Task 7 — More games

Grow the library from 27 to 49 games by building the ideas left over from Task 6. How each one plays is listed in [GameIdeas.md](GameIdeas.md).

- [x] Math (+5), Letters (+3), Shapes (+3), Logic (+4), Nature (+4), Music (+3)
- [x] Shared sorting board and finger-drawing surface
- [x] 20 more stickers, 60 in all
- [x] All games laid out for landscape only
- [ ] Test the new games on the real Android tablet, especially the sound of the music games

### Task 8 — Keep the living docs current

Bring the docs in line with the app as it stands, including the 49 games and landscape-only play.

- [x] Update this SRS with the library, screens, game flow, progress and landscape
- [x] Update [architecture.md](architecture.md) to the structure that exists now
- [x] Confirm [GameIdeas.md](GameIdeas.md) lists every built game, and only unbuilt ideas after that

### Task 9 — Even more games

Grow the library from 49 to 64 games with ways of playing it did not have yet. How each one plays is listed in [GameIdeas.md](GameIdeas.md).

- [x] Math (+2): *Prik til prik*, *Vippen*
- [x] Letters (+2): *Bogstavjagt*, *Klap ordet*
- [x] Shapes (+3): *Puslespil*, *Perleplade*, *Tegn selv*
- [x] Logic (+2): *Frugtsudoku*, *Find forskellen*
- [x] Nature (+3): *Hvem spiser hvad?*, *Min krop*, *Sorter skrald*
- [x] Music (+3): *Lav en sang*, *Bank, bank!*, *Hurtig eller langsom?*
- [ ] Test the new games on the real Android tablet

### Task 10 — Games from the idea list

Go through the collected ideas in [GameIdeas.md](GameIdeas.md), find out which are already covered, and build a selection of the rest.

**Expected result:** 20 more games, 84 in all, and a mark at every idea that is covered or partly covered.

- [x] Compare every idea with the built games and mark it in GameIdeas.md
- [x] Math: *Den hemmelige kasse*, *Hvor lang er den?*, *Del pizzaen*, *Hvad er klokken?*
- [x] Letters: *Æ, Ø eller Å?*, *En eller et?*, *Sæt ord sammen*, *Hvor er musen?*, *Skøre sætninger*
- [x] Shapes: *Hvilken brik passer?*, *Mal efter tal*
- [x] Logic: *Vandrøret*, *Trafikprop*, *Skattekortet*
- [x] Nature: *Årstiderne*, *Hvem gik her?*, *Hvordan har de det?*, *Over vejen*
- [x] Music: *Op eller ned?*, *Lydvendespil*
- [ ] Try the new games on the real Android tablet, with sound

### Task 11 — More games from the idea list

Build another selection of the ideas in [GameIdeas.md](GameIdeas.md), again with ways of playing the library did not have. Ideas that need recorded sounds, a parent page or real reading are left for later.

**Expected result:** 20 more games, 104 in all, and the marks in GameIdeas.md brought up to date.

- [x] Math: *Tiere og enere*, *Går det op?*, *Dobbelt op*, *Huskesedlen*
- [x] Letters: *Modsat*, *En eller flere?*, *Find ordet*, *Hvilket monster?*
- [x] Shapes: *Formdetektiven*, *Drej brikkerne*, *Klisterbilledet*
- [x] Logic: *Jeg ser noget*, *To ringe*, *Ret vejen*, *Talmaskinen*, *Tandhjul*
- [x] Nature: *Solens skygge*, *Pak kufferten*, *Ugedagstoget*
- [x] Music: *Køkkenrytmer*
- [ ] Try the new games on the real Android tablet, with sound

### Task 12 — Ten numbers to choose from

Three or four possible answers made it too easy to guess.

**Expected result:** every game where the child chooses a number offers ten.

- [x] *Tæl med*, *Lyt efter tallet*, *Terninger*, *Tiervenner*, *Den hemmelige kasse*, *Hvad er klokken?*, *Dobbelt op*, *Talmaskinen* and *Bank, bank!*
- [x] A layout for ten answers in `GameFrame`, still with large buttons
- [ ] Check on the real Android tablet that the buttons are easy to hit

## Later / parked

Not designed yet. Revisit when ready, and promote into a numbered task when we start:

- More games: ideas still open, or only partly covered, are in [GameIdeas.md](GameIdeas.md)
- Recorded voice in place of the browser voice
- Letter sounds (phonics) in addition to letter names
- Difficulty that adapts to the child (today each game simply gets harder round by round)
- Installable / offline app
- Parent page (reset progress, choose subjects, type the child's name for *My name*)
- Playing games with the tablet held upright
