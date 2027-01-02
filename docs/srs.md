# MyKidsSTEM — Software Requirements Specification

Living product and requirements document for MyKidsSTEM. Update this file as goals and tasks change. How the code is organised is in [architecture.md](architecture.md). What to follow in every game is in [rules.md](rules.md). What each game does is in [GameIdeas.md](GameIdeas.md). How to play, run and publish it is in the [README](../README.md).

## Purpose

MyKidsSTEM is a free, gamified learning app for a child around **4 years old**. It covers **math, letters, shapes and colours, logic, nature, music and coding**, and more subjects can be added.

Inspiration: short, playful learning sessions in the spirit of apps like [Albert](https://hejalbert.dk/). A mix of simple challenges and game feel, suitable for preschool attention spans.

## Goals

- Deliver short, enjoyable learning sessions in a browser, on a tablet held on its side.
- Offer a large library of games across the seven subjects. The library now has **167 games**.
- Keep the child UI **symbol- and glyph-first**. Use Danish speech, and Danish text only where words are necessary.
- Keep the codebase structured so new subjects and games can be added cleanly (see [architecture.md](architecture.md) and [rules.md](rules.md)).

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

The home page lists games from one place, `GameCatalog`. A tile shows the game's **icon**, the Danish title, and, for a completable game, up to five stars.

| Subject | Danish title | Games |
|---------|--------------|------:|
| Math | Tal | 31 |
| Letters | Bogstaver | 30 |
| Shapes and colours | Former og farver | 22 |
| Logic | Tænk | 27 |
| Nature | Natur | 21 |
| Music | Musik | 22 |
| Coding | Kodning | 21 |

More ideas are in [GameIdeas.md](GameIdeas.md), grouped into those still open, those partly covered, and those already covered.

## Tech stack

| Item | Choice |
|------|--------|
| UI app | Blazor WebAssembly (`BlazorUI`) |
| Runtime | .NET 10 |
| Host | GitHub Pages (static files, no backend). Published at <https://troelsmortensen.github.io/MyKidsSTEM/>. See `.github/workflows/deploy-pages.yml`. The published app is an installable PWA and can run offline after the first online visit. |
| Main device | Android tablet (Chrome), touch first, held on its side |
| Speech | The device's own Danish voice |
| Pictures | Each game has an SVG icon in `BlazorUI/wwwroot/icons/`, named after the game page without `Page` (`CountTheThings.svg` for *Tæl med*). Home tiles, the game name in the top bar, and stickers use that icon. Inside a game, pictures are still mostly emoji drawn by the device, plus a few drawn shapes and the mascot. The home-screen and browser icons come from `app-icon.png`. |
| Docs | The [README](../README.md), and `docs/` (this SRS, architecture, game ideas, todo, rules) |

## Screens

| Screen | Route | What it is |
|--------|-------|------------|
| Home | `/` | Greeting, mascot that speaks the greeting when tapped, and the seven subjects with their game tiles |
| Sticker book | `/stickers` | One slot per completable game, grouped by subject. Unearned stickers are question marks. Tapping a slot opens that game. |
| A game | `/{subject}/{game}` | The game, with the shared game bar |
| Missing page | any other address | A short "not found" page with a way home |

Every screen keeps the same slim top bar: home, the sticker book, and sound on or off. On a game page the centre of that bar also shows the game's icon and Danish title, so a grown-up can see which game is open when the browser tab is hidden.

## Playing a game

Every game follows the conventions in [rules.md](rules.md): a shown and spoken Danish instruction, 🔊 to hear it again, short rounds, gentle mistakes, hints, rewards, and landscape play. Games that have nothing to get wrong are listed there too.

## UX principles

- Slim **top bar** with home, the sticker book and sound on or off. On a game page the centre shows the same icon and Danish title as the home tile. Tapping that name does nothing.
- Front page is a **tile layout**, grouped by subject. A tile opens that game. A completable game shows how many times it has been finished, up to five stars. Tapping the mascot speaks *Hej! Hvad vil du lege?*
- The home page and the sticker book work with the tablet held upright or on its side. Games are played on its side; see [rules.md](rules.md).
- Large tap targets suitable for a young child.
- Prefer symbols and glyphs over sentences.

## Progress

- Saved only in the browser that is playing, under `mykidsstem.progress.v2`.
- Each finished completable game adds one star for that game, up to five, and upgrades that game's sticker ring. How a finished game rewards the child is in [rules.md](rules.md).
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

Structural rules, folder layout, routing, and the ask-first living-document process live in [architecture.md](architecture.md). Conventions that every game must follow live in [rules.md](rules.md). Follow those guides when implementing. If something is unclear, ask before inventing a pattern.

## Task tracker

Work is tracked as numbered tasks with nested checkboxes. When a new game or feature is planned, add a task subsection that describes **what** and **how it should work**, then break it into sub-tasks. Mark items `[x]` when done. Follow [architecture.md](architecture.md) and [rules.md](rules.md). If anything is unclear, ask first and update the docs.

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

Build the app in one go: shared foundation plus 27 games. How each game plays is listed in [GameIdeas.md](GameIdeas.md).

- [x] Shared round flow, hints, rewards and mascot (`GamePageBase`, `GameFrame`)
- [x] Danish speech and sound effects, touch drag and drop, local progress, central game list
- [x] Math (11), Letters (6), Shapes (2), Logic (4), Nature (2), Music (2)
- [x] Sticker book and sound on/off in the top bar
- [x] GitHub Pages deployment workflow
- [ ] Test on the real Android tablet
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

### Task 13 — Installable / offline app

Make the published app a PWA so a parent can install it from Chrome on the tablet. After the first online visit it can open without Wi-Fi. A new version is used after the installed app is fully closed.

**Expected result:** Chrome offers Install app / Add to Home screen. Launching from the home screen opens without the address bar. Games still load under `/MyKidsSTEM/`.

- [x] Manifest, icons from `app-icon.png`, and the official Blazor service worker
- [x] GitHub Pages base path rewritten before publish, so the service worker integrity hashes stay valid
- [x] Docs updated for install and offline use
- [ ] Install and try offline on the real Android tablet

### Task 14 — Game name in the top bar

The app is often played with the browser chrome hidden, or as an installed PWA, so the game's name is not visible in a tab.

**Expected result:** on each game page, the centre of the top bar shows that game's home-tile emoji and Danish title. Home, the sticker book and sound stay as they are. Tapping the name does nothing. Home, the sticker book and the not-found page show no game name.

- [x] Look up the current address in `GameCatalog` from `MainLayout`
- [x] Show the matching tile emoji and Danish title in the centre of the top bar, with no tap action
- [x] Leave the home, sticker-book and sound controls unchanged
- [x] Update the living docs
- [ ] Check on the real Android tablet, including a long title such as *Hurtig eller langsom?*

### Task 15 — A sticker for each completable game

The old book of 60 unrelated stickers filled quickly. Each completable game now has its own sticker, pictured with the home-tile emoji.

**Expected result:** finishing a completable game adds a star, up to five, and upgrades that game's sticker ring: bronze, silver, gold, glitter, then shimmer in the subject colour. The reward card shows the previous look, then morphs to the new one. Games with nothing to complete keep their ✓ ending and earn neither a star nor a sticker. Saved progress starts over under a new storage key.

- [x] One sticker per completable game, question mark until first earned
- [x] Five home stars and five sticker rings
- [x] Reward card morphs from the previous sticker look to the new one
- [x] *Tegn selv*, *Klisterbilledet* and *Lav en sang* have no sticker and no stars
- [x] New save format `mykidsstem.progress.v2`; old progress is not read
- [x] Living docs updated, including the rule that every new completable game brings a sticker slot
- [ ] Check the rings, the morph and five stars on the real Android tablet

### Task 16 — Games from the latest idea list

Build the ideas at the bottom of [GameIdeas.md](GameIdeas.md), add a coding subject, and grow the library with more programming games.

**Expected result:** 167 games, a seventh subject *Kodning*, and the living docs brought up to date.

- [x] Finish and wire the games that were already started: colour mixing, letter grid, robot programming, and the other unfinished folders
- [x] Math: *Tal og mængde*, *Hop i takt*, *Hvor mange?*, *Broen*
- [x] Letters: *Find bogstavet*, *Stav ordet*, *Hvilket bogstav?*, *Find ordene*, *Hør og find*, *Sidste bogstav*, *Sæt sætningen*, *Billedbogen*, *Imellem*
- [x] Shapes: *Farvegryden*, *Samme farve*, *Pixelbilleder*, *Malebogen*, *Tryllebrættet*, *Klæd på*, *Mal efter bogstav*, *Fold papiret*
- [x] Logic: *Den store labyrint*, *Talsudoku*, *Fem forskelle*, *Kig først*, *Skruerne løs*, *Boblerne*, *Kun frugt!*, *Pusle-prik*
- [x] Nature: *Gemt i naturen*, *Planeterne*, *Drivhuset*, *Træk vejret*
- [x] Music: the piano, orchestra, suitcase, sound-board, flags and loud/fast games from the idea list
- [x] Coding subject with robot programming, driving, loops, if-then, filters, recipes, lamps, binary cards, secret codes, sorting, painting, stars, queues, stacks and traffic lights
- [x] Living docs updated
- [ ] Try the new games on the real Android tablet, with sound

### Task 17 — Game icons

The home tiles, the game name in the top bar, and the stickers used emoji, which did not always match the game.

**Expected result:** each game has an SVG named after its page in `BlazorUI/wwwroot/icons/`. Home tiles, the centre of the top bar while a game is open, and stickers show that icon. Unearned stickers stay question marks. Pictures inside a game stay as they are. A new game brings its icon file with it.

- [x] Name each icon after the game page, without the `Page` suffix
- [x] Show the icon on the home tile, in the top bar, and on the sticker and reward card
- [x] Keep subject heading emoji, top-bar home / stickers / sound emoji, and in-game pictures
- [x] Cache the SVG files in the published service worker, so offline play still shows the icons
- [x] Living docs updated
- [ ] Check the icons on the real Android tablet, including the sticker book and a game's top bar

## Later / parked

Not designed yet. Revisit when ready, and promote into a numbered task when we start:

- More games: ideas still open, or only partly covered, are in [GameIdeas.md](GameIdeas.md)
- Recorded voice in place of the browser voice
- Letter sounds (phonics) in addition to letter names
- Difficulty that adapts to the child (today each game simply gets harder round by round)
- Parent page (reset progress, choose subjects, type the child's name for *My name*)
- Playing games with the tablet held upright
