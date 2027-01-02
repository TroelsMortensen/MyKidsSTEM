# MyKidsSTEM — Look and feel

Living description of how the app looks and feels, for design work as the library grows. What the app is for is in [srs.md](srs.md). What every game must follow is in [rules.md](rules.md). How the code is organised is in [architecture.md](architecture.md).

MyKidsSTEM looks like a sunny toy box for a child around **4 years old**: big, round, colourful, and calm. It sits on a painted sky, speaks Danish, and lets pictures do most of the talking.

## Mood and world

The app feels outdoor and friendly. Every screen sits on the same backdrop: sky blue fading to pale cream, a yellow sun with a soft halo, slow white clouds, and two green hills. That scene stays put while the child plays, so home, the sticker book, and every game feel like the same place.

The in-app companion is **Plip**, a round purple alien with antennae, pink cheeks, and a waving arm. Plip breathes, cheers, and thinks along with the round. The home-screen icon is a different picture: a smiling gold star rising from an open book. Inside the app, Plip is the face the child actually meets.

## Shape language

Almost everything is chunky and tappable.

- Corners are generously rounded.
- Buttons look like little blocks: a light face, a thick coloured rim, and a solid drop-shadow “base” underneath.
- Pressing a control pushes it down and flattens the shadow, like a toy button.
- White outlines and cream cards keep pieces readable on the sky.
- Tap targets are large. Number answers are big squares; ten of them sit like telephone keys.

The home tiles are the clearest statement of this language: subject-coloured rounded squares, a large game icon, a short Danish title, and up to five pale stars that turn gold when the game has been finished.

## Colour

Ink is a deep plum. Success is green. Hint and pick-up glow is gold. The sky is the theme colour of the installed app.

| Token | Value | Use |
|-------|-------|-----|
| Ink | `#3a2a63` | Text, outlines, Plip’s eyes |
| Sky | `#7cd3ff` | Page background, theme colour |
| Sun | `#ffe45c` | Sun, card backs, heard stars |
| Success | `#35c46a` | Check button, right answers |
| Glow | `#ffd93b` | Hints, picked pieces, top-bar dots |
| Reward card | `#fffaf0` | Sticker book sheets, reward card |

Each subject owns a three-step colour: light face `--c1`, mid body `--c2`, dark base `--c3`. Those colours tint the speaker button, round dots, answer rims, reward card, and home tiles.

| Subject | Light | Mid | Dark |
|---------|-------|-----|------|
| Tal | `#ffc24d` | `#ff8f3d` | `#c8601a` |
| Bogstaver | `#ff9ac6` | `#f2609f` | `#b9346f` |
| Former og farver | `#b69bff` | `#8a63f0` | `#5d3bbd` |
| Tænk | `#6fc8ff` | `#2f98ea` | `#1b68ab` |
| Natur | `#8ee07a` | `#45b94f` | `#2b8135` |
| Musik | `#ff9d8a` | `#f0604f` | `#b23a2c` |
| Kodning | `#6fe0d0` | `#22b3a2` | `#14766b` |

A new subject needs its own `.subject-{id}` colour block in `wwwroot/css/app.css`.

Game pieces themselves often use softer pastels, wood, paper, or the real colours of the toy they stand for: xylophone bars, crayons, piano keys, a black magic board. Exploration tiles such as *Talfliser* use a short pastel set (`#fff3b8`, `#ffdcec`, `#dff5d8`, `#d9efff`, `#e9dfff`, `#ffe5d0`, `#d6f7f0`) with a white rim and the subject’s mid colour as the base.

## Type and pictures

The everyday face is **Fredoka**: round, bold, and childlike. Extra fonts appear only when a game is teaching that the same letter or number can look different. Display fonts such as Lobster and Bangers stay out of reading grids on purpose.

Each game has a drawn **SVG icon**, named after its page and kept in `wwwroot/icons`. Home tiles, the game name in the top bar, and stickers use that icon, so the picture stays the same on Android, Windows and iPhone. Stickers sit the icon inside a ring that grows from bronze to shimmer.

Inside a game, pictures are still mostly **emoji drawn by the device**, plus a few simple drawn shapes: bricks, pipes, a clock, a robot, Plip. Stay with Emoji 12 (2019) or older, so older Android tablets can show them. Device emoji keep those game pieces light, and they also change a little between devices.

The child-facing rule is **glyphs first**. Home, play-again, sound, and done are pictures. Danish words appear where a grown-up needs them: the greeting, subject names, game titles, and the spoken instruction when there is no Danish voice.

## Screens

**Top bar.** A slim frosted strip with a yellow dotted underline. Home on the left; sticker book and sound on the right. On a game page the centre shows that game’s icon and Danish title, for the grown-up. Tapping that name does nothing.

**Home.** Plip says *Hej! Hvad vil du lege?* Each subject is a translucent panel with a white name pill and a grid of tiles. Home works upright or on its side.

**Sticker book.** Cream sheets with a thick subject-coloured frame. Unearned stickers are dashed circles with a question mark.

**A game.** Landscape only. Under the top bar: speaker, round dots that become stars, and Plip. The play area sits in the middle of the sky. If the tablet is held upright, a “turn your tablet” cover appears and the round is kept.

**Reward.** A cream card with a subject-coloured rim, cheering Plip, the sticker or the game icon in a glow, then play again and home.

## Play feel

The tone is gentle.

- A right answer cheers, pops confetti, and fills a star.
- A miss wobbles. Nothing is taken away.
- After two misses the right piece glows gold.
- Dragged things lift and cast a plum shadow. A picked piece gets a gold outline.
- Motion is short and bouncy: pop-in, bob, cheer. Reduced-motion settings switch the bouncing off.

Sound matches the pictures. The Danish voice is slightly slow and a little high. Effects are small synthesised toys: a pop, a rising cheer, a two-note miss, a short fanfare. Instruments are generated the same way. There are no audio files.

## What to keep as the app grows

New screens should still feel like the same sunny toy box: sky behind, plum ink, rounded chunky controls, subject colours, large pictures, short Danish, Plip nearby, and rewards that add rather than take away.
