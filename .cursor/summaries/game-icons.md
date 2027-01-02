# Game icons instead of tile emoji

Date: 2027-01-02  
Related: [docs/srs.md](../../docs/srs.md) Task 17, [docs/look-and-feel.md](../../docs/look-and-feel.md)

## What changed

Home tiles, the game name in the top bar, stickers, and the reward card now show the drawn SVG for that game. Each file lives in `BlazorUI/wwwroot/icons/` and is named after the game page without `Page`, for example `CountTheThings.svg` for *Tæl med*. Unearned stickers are still question marks. Pictures inside a game, subject headings, and the top-bar home / stickers / sound buttons still use emoji.

The published service worker now caches `.svg` files, so the icons still appear when the installed app is opened offline.

## Why

The old tile emoji often did not match the game, and their look changed between Android, Windows and iPhone. The new icons were already generated, one per game, under those page names.

`GameInfo.IconSrc` builds `icons/{PageName}.svg` from the route. *Køen* and *Stakken* are the two exceptions: their pages are `QueueGame` and `StackGame`, because `Queue` and `Stack` are already used elsewhere. Tile emoji were removed from `GameCatalog`; the Danish title stays there.

## Touched surface

- Icons: [`GameIcon`](../../BlazorUI/Shared/Components/GameIcon.razor) draws the SVG. Used by [`GameTile`](../../BlazorUI/Shared/Components/GameTile.razor), [`MainLayout`](../../BlazorUI/Layout/MainLayout.razor), [`StickerBadge`](../../BlazorUI/Shared/Components/StickerBadge.razor) and [`GameFrame`](../../BlazorUI/Shared/Components/GameFrame.razor).
- Catalog: [`GameInfo`](../../BlazorUI/Shared/Models/GameInfo.cs) (`PageName`, `IconSrc`), [`GameCatalog`](../../BlazorUI/Shared/Services/GameCatalog.cs), [`StickerReward`](../../BlazorUI/Shared/Models/StickerBook.cs), [`ProgressStore`](../../BlazorUI/Shared/Services/ProgressStore.cs).
- Offline: [`service-worker.published.js`](../../BlazorUI/wwwroot/service-worker.published.js) includes `.svg`.
- Docs: SRS, architecture, rules, look-and-feel, GameIdeas.

```mermaid
flowchart LR
  Catalog[GameCatalog] --> Info[GameInfo.IconSrc]
  Info --> Icon[GameIcon]
  Icon --> Tile[Home tile]
  Icon --> Bar[Top bar]
  Icon --> Sticker[Sticker and reward]
```

## How to verify

- Open `/`: each tile shows its SVG, including *Køen* and *Stakken*.
- Open a game: the top bar centre shows the same icon and the Danish title.
- Open `/stickers`: unearned slots are question marks; earned slots show the game icon in the ring for that star count.
- Finish a completable game: the reward card shows that icon. Finish *Tegn selv*: the cheer card shows `FreeDrawing.svg`.

## Follow-ups

- Check the icons on the real Android tablet, including the sticker book and a game's top bar.
- Pictures inside the games are still emoji.
