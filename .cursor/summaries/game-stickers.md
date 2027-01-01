# A sticker for each completable game

Date: 2027-01-01  
Related: [docs/srs.md](../../docs/srs.md) Task 15, [docs/rules.md](../../docs/rules.md)

## What changed

Each completable game now has its own sticker, pictured with the home-tile emoji. The sticker book shows a question mark until that game is finished once. Later finishes upgrade the same sticker's ring: bronze, silver, gold, glitter, then a shimmer in the subject colour. Home tiles show five stars instead of three. Games with nothing to complete still end with ✓, confetti and play again / home, but they earn no star and no sticker.

Saved progress starts over under `mykidsstem.progress.v2`. The old book of 60 unrelated stickers is gone.

## Why

The old shared book filled after 60 finishes, while the library has 104 games. The new book is a map of which games have been played, and how far each one has gone. Nothing-to-solve games were left out because the child decides the end, so a sticker would not mean the game was completed.

Settled choices from the discussion:

- One sticker per game, ring changes, no extra copies
- Question marks until earned
- Five levels, home stars match
- Reward card morphs from the previous look to the new one
- After shimmer, the sticker stays shimmer and the reward card still appears
- Shimmer uses the subject colour and a self-running animation
- *Tegn selv*, *Klisterbilledet* and *Lav en sang* have no sticker and no stars
- Exploration tiles and *Xylofon* keep a sticker
- Hard reset of saved progress was accepted

## Touched surface

- Catalog and save: [GameInfo.cs](../../BlazorUI/Shared/Models/GameInfo.cs), [GameCatalog.cs](../../BlazorUI/Shared/Services/GameCatalog.cs), [ProgressStore.cs](../../BlazorUI/Shared/Services/ProgressStore.cs), [StickerBook.cs](../../BlazorUI/Shared/Models/StickerBook.cs)
- Shared UI: [StickerBadge.razor](../../BlazorUI/Shared/Components/StickerBadge.razor), [GamePageBase.cs](../../BlazorUI/Shared/Components/GamePageBase.cs), [GameFrame.razor](../../BlazorUI/Shared/Components/GameFrame.razor), [GameTile.razor](../../BlazorUI/Shared/Components/GameTile.razor)
- Pages: [Stickers.razor](../../BlazorUI/Pages/Stickers.razor)
- Docs: [rules.md](../../docs/rules.md), [srs.md](../../docs/srs.md), [architecture.md](../../docs/architecture.md), [GameIdeas.md](../../docs/GameIdeas.md), [README.md](../../README.md)

## Flow

```mermaid
flowchart TD
  Finish[Game finished]
  Finish --> Check{Has sticker?}
  Check -->|no| Cheer[Cheer card with game emoji]
  Check -->|yes| Record[Add one star, up to five]
  Record --> Card[Reward card shows previous ring]
  Card --> Morph[Morph to new ring]
```

## How to verify

- Home tiles for completable games show five stars. *Tegn selv*, *Klisterbilledet* and *Lav en sang* show none.
- The sticker book has 101 slots, grouped by subject. Unearned slots are `?` and still open the game.
- Finish *Bogstavfliser*: the reward starts as `?` or the previous ring, then becomes bronze, then silver on a second finish.
- Finish *Tegn selv*: cheer card with the crayon emoji, no star saved.
- After five finishes, the sticker stays shimmer.

## Follow-ups

- Check the rings, morph and five stars on the real Android tablet.
- Better game icons can replace emoji later; the sticker uses whatever the home tile uses.
