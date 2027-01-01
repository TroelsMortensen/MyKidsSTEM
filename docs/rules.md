# MyKidsSTEM — Rules for every game

Conventions to follow when implementing a game. These apply across the library. What the app is for is in [srs.md](srs.md). How the code is organised is in [architecture.md](architecture.md). What each game does is in [GameIdeas.md](GameIdeas.md).

## Instruction

- Every game shows a short Danish text that explains what to do.
- The voice reads that text aloud in Danish.
- 🔊 is a small button that reads the text aloud again.
- If sound is off, or the device has no Danish voice, a grown-up can read the shown text aloud.

## How a game works

1. The game shows and speaks the Danish instruction. 🔊 repeats it.
2. The child plays a short round. Most games have about five rounds, and later rounds are a little harder.
3. A right answer brings confetti and the next round. A finished round is a star in the game bar.
4. A wrong answer wobbles. Nothing is taken away, and the child may try again.
5. After two misses in the same round, the game shows a hint.
6. Finishing the last round of a completable game gives one star for that game, up to five, and upgrades that game's sticker. The reward card first shows the previous sticker look, then morphs to the new one.
7. The reward screen offers play again, or home.

Some games have nothing to get wrong, so the wobble and the hint do not apply: *Vendespil* and *Lydvendespil* never count a mistake, *Vandrøret*, *Trafikprop*, *Drej brikkerne* and *Solens skygge* have no wrong moves and show a hint after a number of moves instead, the swap games have no wrong moves, and *Skriv bogstaver*, *Labyrint*, *Slå takten*, the free-play tiles, *Xylofon*, *Tegn selv*, *Klisterbilledet* and *Lav en sang* have no wrong answers. *Tegn selv*, *Klisterbilledet* and *Lav en sang* are a single round, and the child decides when it is finished. The drawing, the sticker picture and the song are not saved.

## Stickers

- Every completable game has one sticker. The picture is that game's home-tile emoji. A new completable game must be given a sticker slot by being added to `GameCatalog` with a sticker.
- The sticker book shows a question mark until that game has been finished once. After that it shows the emoji, with a ring that improves on later finishes of the same game.
- The five rings, in order, are slim bronze, silver with a little shine, gold, glitter, and a shimmer in the subject colour. After shimmer, later finishes leave the sticker as shimmer.
- The home tile shows up to five stars, one for each finish, matching the sticker ring.
- Tapping a sticker slot, won or still a question mark, opens that game.
- A game with nothing to complete has no sticker and no stars. Today that is *Tegn selv*, *Klisterbilledet* and *Lav en sang*. Those games keep their ✓ ending, confetti, cheer, play again and home. Mark them `HasSticker: false` in `GameCatalog`.
- Exploration games that finish when every tile has been heard, such as *Talfliser* and *Bogstavfliser*, do earn a sticker. *Xylofon* earns a sticker when a chosen song has been played through.

## Play

- **Landscape only.** Held upright, a game is covered by a "turn your tablet" picture and keeps the round. Home stays available. The home page and the sticker book work both ways. A website cannot force the tablet to rotate, so Android auto-rotate must be on.
- Large tap targets suitable for a young child.
- Prefer symbols and glyphs over sentences.
- **Wrong answer:** a gentle wobble, then try again. After two misses the game shows a hint. Unlimited tries.
- **Choosing a number:** always ten numbers to choose from, so the answer cannot easily be guessed. They stand in counting order, except in *Lyt efter tallet*, where the child must recognise the number.
- **Finished completable game:** one star for that game (five at most) and that game's sticker, with the ring for the new star count.
- *Høj eller lav?*, *Hvilket instrument?*, *Hurtig eller langsom?*, *Lav en sang*, *Op eller ned?* and *Lydvendespil* need sound. With sound off they show a button that turns it on.
- Browsers block sound until the first touch. A game opened by its address stays quiet until then, and then the instruction is spoken.

## Shared game bar

Every game uses the shared game bar: 🔊, a star for each finished round, and the mascot. The slim top bar of the app stays visible above it, and on a game page it shows that game's home-tile emoji and Danish title in the centre.
