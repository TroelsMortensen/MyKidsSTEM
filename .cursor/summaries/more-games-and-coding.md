# More games, including a coding subject

Date: 2027-01-01  
Related: [docs/srs.md](../../docs/srs.md) Task 16, [docs/GameIdeas.md](../../docs/GameIdeas.md), [docs/rules.md](../../docs/rules.md)

## What changed

The library grew from 104 games to **167**. Home now lists seven subjects. The new seventh subject is **Kodning**, with 21 programming games. The ideas at the bottom of GameIdeas are built, and several earlier open ideas that fit age 4 were built as well.

The child can now mix more paint colours, find a spoken letter in a grid of ordinary fonts, play a larger maze that can be cut back, solve a 4×4 number sudoku, look at memory cards for ten seconds, program and drive a robot, and play a set of Danish music, letter, shape, logic and nature games. Nothing in these games takes a star away. Peek-memory uses a skippable look, and bubble/slice games wait for a tap.

Games with nothing to complete, so no sticker: *Tegn selv*, *Klisterbilledet*, *Lav en sang*, *Tryllebrættet*, *Mange instrumenter* and *Orkestret*. The sticker book has **161** slots.

## Why

The bottom of GameIdeas asked for those games, including a possible programming category. Coding became its own subject because the robot rooms, program cards and if-then games are a different way of playing from *Tænk*. Extra coding games cover loops, debugging, queues, stacks, painting floors, collecting stars and traffic lights. Ideas that need a parent page or recorded letter sounds were left open.

A few bugs found while checking were fixed: skip-count by tens needed Danish words for 30 and 40, the sun in *Mal efter bogstav* had rays that could not be painted, *Kig først* wrote a decimal with a comma on a Danish device, *Orkestret* is a concert the child ends, and *Flag* needs sound.

Letter-grid fonts stay ordinary: Fredoka, Patrick Hand, Playfair Display and Special Elite. Look-alike letters such as B and P are not mixed in the same grid.

## Touched surface

- Catalog and shared pieces: [`GameCatalog.cs`](../../BlazorUI/Shared/Services/GameCatalog.cs), [`Danish.cs`](../../BlazorUI/Shared/Models/Danish.cs), [`RobotWorld.cs`](../../BlazorUI/Shared/Models/RobotWorld.cs), `RobotBoard`, `ProgramPanel`, `PairBoard`, `PaintBench`, `Piano`, `audio.js`
- Coding: `Features/Coding/` — robot program, drive, loop, magic button, bug hunt, where it ends, drawing robot, dance, if-then, filters, recipe, lamps, computer numbers, secret code, sorting, paint robot, star run, queue, stack, traffic lights
- Other new or finished games live under `Features/Math`, `Letters`, `Shapes`, `Logic`, `Nature` and `Music`
- Docs: [`docs/srs.md`](../../docs/srs.md), [`docs/GameIdeas.md`](../../docs/GameIdeas.md), [`docs/architecture.md`](../../docs/architecture.md), [`docs/rules.md`](../../docs/rules.md), [`README.md`](../../README.md)

```mermaid
flowchart TD
  Home[Home: seven subjects] --> Catalog[GameCatalog]
  Catalog --> Game["/{subject}/{game}"]
  Game --> Frame[GameFrame]
  Frame --> Coding[Kodning robots and program cards]
  Frame --> Other[Math, letters, shapes, logic, nature, music]
  Frame --> Stickers[Sticker book: 161 completable games]
```

## How to verify

1. Run `dotnet run --project BlazorUI` and open `http://localhost:5285` with the window wider than it is tall.
2. Home should show Tal, Bogstaver, Former og farver, Tænk, Natur, Musik and Kodning.
3. Play one round of *Hop i takt*, *Robotten koder*, *Kør robotten*, *Trafiklys*, *Kig først*, *Talsudoku* and *Mal efter bogstav*.
4. Open the sticker book: seven headings, 161 slots. *Orkestret* should not appear there.

## Follow-ups

- Try the new games on the real Android tablet, with Danish speech and sound.
- Flag emoji show as country letters on Windows. Android usually draws the flags.
- Still open, on purpose: *My name*, recorded letter sounds, animal recordings, and the remaining reading ideas in GameIdeas.
