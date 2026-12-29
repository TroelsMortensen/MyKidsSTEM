# MyKidsSTEM — Games

What each game does, followed by ideas that are not built yet. Follow [architecture.md](architecture.md) when adding one.

All built games share the same flow: a spoken Danish instruction, a few short rounds that mostly get harder, a wobble for a wrong answer, a hint after two misses, and a star plus a sticker at the end.

---

## Built

### Math

| Game | Route | How it plays |
|------|-------|--------------|
| Talfliser | `math/number-tiles` | Tap tiles 0–10, then 11–20, to hear them. The font changes on every tap. |
| Tæl med | `math/count-the-things` | Count 1–10 things and tap the number. Tapping a thing counts aloud. |
| Lyt efter tallet | `math/hear-the-number` | A number is said repeatedly until the matching tile is tapped. |
| Fodr monsteret | `math/feed-the-monster` | Give the monster the number of treats it asks for, then press ✓. |
| Tal på plads | `math/order-numbers` | Drag scrambled numbers into the right order. |
| Byt tallene | `math/swap-numbers` | Drag one number onto another to swap them until the row is in order. |
| Hvem er størst? | `math/brick-compare` | Tap the taller brick tower, or `=` if they are equal. |
| Byg plus | `math/brick-addition` | Build the sum of two brick towers. |
| Byg minus | `math/brick-subtraction` | Build the difference. |
| Hvad mangler? | `math/brick-missing-addend` | Build the missing part of an addition. |
| Hvad forsvandt? | `math/brick-missing-subtrahend` | Build the part that was taken away. |
| Terninger | `math/dice-match` | Tap the number of dots on one die, later on two. |
| Kænguruhop | `math/kangaroo-jump` | Where on the number line does the kangaroo land? Forward first, then backward. |
| Del lige | `math/share-fairly` | Share the treats so that everyone gets the same number, then press ✓. |
| Tiervenner | `math/ten-friends` | How many eggs are missing before the tray holds ten? |
| Butikken | `math/shop` | Pay the price with coins of 1, 2 and 5 kroner, then press ✓. |

### Letters

| Game | Route | How it plays |
|------|-------|--------------|
| Bogstavfliser | `letters/letter-tiles` | Tap A–Å to hear them. Font, case and colour change on every tap. |
| Lyt efter bogstavet | `letters/hear-the-letter` | A letter is said repeatedly until the matching tile is tapped. |
| Første bogstav | `letters/first-letter` | Which letter does the picture's word begin with? |
| Store og små | `letters/match-cases` | Drag each lower-case letter to its capital. |
| Bogstavtoget | `letters/order-letters` | Drag a piece of the alphabet into order. |
| Byt bogstaverne | `letters/swap-letters` | Swap letters until they are in order. |
| Skriv bogstaver | `letters/trace-letter` | Pull a little sun along the strokes of a letter. |
| Rim | `letters/rhymes` | Which picture rhymes with the word? |
| Byg ordet | `letters/build-word` | Put the letters of a short word in place. The first one is given. |

### Shapes and colours

| Game | Route | How it plays |
|------|-------|--------------|
| Form i hul | `shapes/shape-sorter` | Drag shapes into matching holes. |
| Bland farver | `shapes/colour-mixer` | Mix two paints to match the colour of the blob. |
| Sorter farver | `shapes/sort-colours` | Drag things to the basket of the same colour. |
| Spejlbillede | `shapes/mirror` | Paint the other wing of the butterfly so that the two match. |
| Byg et billede | `shapes/build-picture` | Place shapes to build a house, a boat, a rocket or an ice cream. |

### Logic

| Game | Route | How it plays |
|------|-------|--------------|
| Vendespil | `logic/memory` | Find the pairs: 3, 4, then 6. |
| Hvad kommer nu? | `logic/patterns` | Continue the pattern on the caterpillar. |
| Find skyggen | `logic/shadow-match` | Tap the thing that casts the shadow. |
| Hjælp robotten | `logic/robot-path` | Plan a route with arrows, then run it. A first taste of programming. |
| Labyrint | `logic/maze` | Lead the mouse to the cheese with a finger. A new random maze every time. |
| Hvem passer ikke? | `logic/odd-one-out` | Three things belong together. Tap the one that does not. |
| Lille til stor | `logic/by-size` | Tap the animals from smallest to largest. |
| Hvad er væk? | `logic/what-disappeared` | Look for as long as you like, then find what vanished behind the curtain. |

### Nature

| Game | Route | How it plays |
|------|-------|--------------|
| Hvor bor dyret? | `nature/animal-homes` | Drag animals to the sea, the farm or the forest. |
| Flyder det? | `nature/sink-or-float` | Guess whether a thing floats or sinks, then watch. |
| Se det vokse | `nature/growing` | Put the stages of a plant, a butterfly, a hen or a person in order. |
| Vejret | `nature/weather` | It rains, snows or the sun shines. What goes with the weather? |
| Dag eller nat? | `nature/day-night` | Which animals are awake by day, and which by night? |
| Magneten | `nature/magnet` | Which things stick to a magnet? |

### Music

| Game | Route | How it plays |
|------|-------|--------------|
| Dyrekoret | `music/animal-choir` | Listen to a short animal melody and repeat it. |
| Xylofon | `music/xylophone` | Play freely, or follow the glowing bar through a song. |
| Slå takten | `music/drum-beat` | Hit the drum each time it jumps. |
| Høj eller lav? | `music/high-low` | Is the bear singing low or the mouse singing high? |
| Hvilket instrument? | `music/instruments` | Which instrument is playing? A wrong guess plays that one, for comparison. |

---

## Ideas, not built

- **My name:** arrange the letters of the child's own name. Needs a place where a parent can type the name.
- **What time is it?** Set the hands of a clock to a whole hour. Better suited to a slightly older child.
- **Letter sounds:** as *Lyt efter bogstavet*, but with the sound a letter makes. Needs recorded sounds, since the browser voice only says letter names reliably.
- **Animal sounds:** who says *muh*? Also needs recordings.
- **Free drawing:** a blank sheet and big colours, with nothing to solve.
