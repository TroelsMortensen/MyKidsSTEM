# MyKidsSTEM — Software Requirements Specification

Living product and requirements document for MyKidsSTEM. Update this file as goals and tasks change.

## Purpose

MyKidsSTEM is a free, gamified learning app for a child around **4 years old**. It starts with **math** and may expand into other subjects (including beyond STEM) later.

Inspiration: short, playful learning sessions in the spirit of apps like [Albert](https://hejalbert.dk/) — mix of simple challenges and game feel, suitable for preschool attention spans.

## Goals

- Deliver short, enjoyable learning sessions on a browser (tablet-friendly).
- Start with basic math activities appropriate for ~age 4.
- Keep the child UI **symbol- and glyph-first**; use Danish text only where words are necessary.
- Keep the codebase structured so new subjects and games can be added cleanly (see architecture).

## Non-goals (for now)

- Monetization or subscriptions
- User accounts / login
- Persistence or progress saving
- Parent dashboard
- Dense text-heavy UI
- Global soft-failure / feedback policy (define **per game** when each game is designed)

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
| Host | Browser (no backend required for current scope) |
| Docs | `docs/` (this SRS + architecture) |

## UX principles

- Slim **top bar** with a **Home** control that returns to the front page.
- Front page is a **tile layout** of games; a tile opens that game.
- Large tap targets suitable for a young child.
- Prefer symbols/glyphs over sentences.
- Game-specific feedback and failure behavior are decided when each game is designed (not locked globally here).

## Language

| Audience | Language |
|----------|----------|
| Developer docs, code, file names | English |
| User-visible strings (when added) | Danish |
| Child-facing preference | Symbols and glyphs over text |

## Architecture

Structural rules, folder layout, routing, and the ask-first living-document process live in [architecture.md](architecture.md). Follow that guide when implementing; if something is unclear, ask before inventing a pattern.

## Task tracker

- [x] Document architecture + SRS
- [ ] Replace template shell with kid layout (slim top bar + home)
- [ ] Home tile grid (hardcoded) wired for navigation
- [ ] First math game scaffold under `Features/Math/...`
- [ ] Remove or retire template Counter/Weather samples

## Later / parked

Not designed yet; revisit when ready:

- Concrete game ideas and subject roadmap
- Audio
- Progress / persistence
- Per-game feedback rules
- Extra top-bar chrome beyond Home
- Expanding beyond math
