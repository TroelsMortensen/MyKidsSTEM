# Game name in the top bar

Date: 2027-01-01  
Related: [docs/srs.md](../../docs/srs.md) Task 14

## What changed

On each game page, the centre of the slim top bar now shows that game's home-tile emoji and Danish title. A grown-up can see which game is open when the app is played without browser chrome, or as an installed PWA.

Home, the sticker book and sound stay where they were. Tapping the name does nothing. Home, the sticker book and the not-found page show no game name.

## Why

The browser tab already used the game title, but that tab is hidden in the usual play setup. The tile name and emoji are the same labels used on the home page, so the open game is easy to find again later.

`MainLayout` looks up the current address in `GameCatalog`. Game pages do not send a title of their own. `FindByRoute` returns null for addresses that are not a game, so the centre stays empty.

## Touched surface

- [BlazorUI/Layout/MainLayout.razor](../../BlazorUI/Layout/MainLayout.razor) — centre label with the catalog glyph and title
- [BlazorUI/Layout/MainLayout.razor.cs](../../BlazorUI/Layout/MainLayout.razor.cs) — `NavigationManager.LocationChanged` and `RefreshGame`
- [BlazorUI/Layout/MainLayout.razor.css](../../BlazorUI/Layout/MainLayout.razor.css) — three-column bar; the label ignores taps
- [BlazorUI/Shared/Services/GameCatalog.cs](../../BlazorUI/Shared/Services/GameCatalog.cs) — `FindByRoute`
- Docs: [docs/srs.md](../../docs/srs.md), [docs/architecture.md](../../docs/architecture.md), [docs/rules.md](../../docs/rules.md), [README.md](../../README.md)

```mermaid
flowchart LR
  route[Current address]
  layout[MainLayout]
  catalog[GameCatalog]
  bar[Top bar centre]
  route --> layout
  layout --> catalog
  catalog -->|tile emoji and Danish title| bar
```

## How to verify

- Open a game: the top bar centre shows the same emoji and title as the home tile.
- Open a long title such as *Hurtig eller langsom?* and check it sits between the buttons.
- Tap the name: the game stays open.
- Home, stickers and sound still work. Those screens, and a missing address, show no game name.

## Follow-ups

- Check on the real Android tablet, including a long title.
