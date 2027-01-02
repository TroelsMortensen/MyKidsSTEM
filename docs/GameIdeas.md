# MyKidsSTEM — Games

What each of the 167 built games does, then the collected ideas, grouped by whether a game already plays that way. Home-page titles are in `BlazorUI/Shared/Services/GameCatalog.cs`. Each game's icon is `BlazorUI/wwwroot/icons/{PageName}.svg`. Follow [architecture.md](architecture.md) when adding a game. The conventions every game follows, including landscape-only play, are in [rules.md](rules.md).

Built games follow [rules.md](rules.md): a Danish instruction, short rounds that mostly get harder, a wobble on a wrong answer, a hint after two misses, and, when the game can be completed, a star and that game's sticker at the end. Games are played with the tablet on its side. A few games have nothing to get wrong; those exceptions are listed there too. *Tegn selv*, *Klisterbilledet*, *Lav en sang*, *Tryllebrættet*, *Mange instrumenter* and *Orkestret* have nothing to complete, so they earn no star and no sticker.

## Built

### Math

| Game | Route | How it plays |
|------|-------|--------------|
| Talfliser | `math/number-tiles` | Tap tiles 0–10, then 11–20, to hear them. The font changes on every tap. |
| Tæl med | `math/count-the-things` | Count 1–10 things and tap the number. Tapping a thing counts aloud. |
| Lyt efter tallet | `math/hear-the-number` | A number from 0 to 10 is said until the matching tile is tapped. |
| Fodr monsteret | `math/feed-the-monster` | Give the monster the number of treats it asks for, then press ✓. |
| Tal på plads | `math/order-numbers` | Drag scrambled numbers into the right order. The first one is already placed. |
| Byt tallene | `math/swap-numbers` | Drag one number onto another to swap them until the row is in order. |
| Hvem er størst? | `math/brick-compare` | Tap the taller brick tower, or `=` if they are equal. |
| Byg plus | `math/brick-addition` | Build the sum of two brick towers. |
| Byg minus | `math/brick-subtraction` | Build the difference. |
| Hvad mangler? | `math/brick-missing-addend` | Build the missing part of an addition. |
| Hvad forsvandt? | `math/brick-missing-subtrahend` | Build the part that was taken away. |
| Terninger | `math/dice-match` | Tap the number of dots on one die, later the total on two. |
| Kænguruhop | `math/kangaroo-jump` | The kangaroo stands on a line from 0 to 10. Tap where it lands after hopping forward, then backward. |
| Del lige | `math/share-fairly` | Share the treats so that everyone gets the same number, then press ✓. |
| Tiervenner | `math/ten-friends` | How many eggs are missing before the tray holds ten? |
| Butikken | `math/shop` | Pay the price with coins of 1, 2 and 5 kroner, then press ✓. The price is at most 10. |
| Prik til prik | `math/dot-to-dot` | Connect the numbers in order, up to 12, by tapping or by pulling a finger. A picture appears. |
| Vippen | `math/balance` | Put weights of 1, 2, 3 and 5 on the seesaw until it is level with the animal on the other side. |
| Den hemmelige kasse | `math/mystery-box` | Balls drop into a closed box one by one, later in two colours. How many are inside? Tapping the box shows them falling again. |
| Hvor lang er den? | `math/measure` | Lay blocks along a worm, a pencil or a toothbrush until they are just as long, then press ✓. |
| Del pizzaen | `math/pizza-slices` | Which pizza gives every friend one slice of the same size? Halves, thirds and quarters. |
| Hvad er klokken? | `math/clock` | Whole hours. Three times the child sets the short hand, then three times reads it. |
| Tiere og enere | `math/tens-and-ones` | Build the numbers from 11 to 20 with sticks of ten and single cubes, then press ✓. Ten cubes turn into a stick. |
| Går det op? | `math/odd-even` | Can two frogs share the strawberries evenly, or is one left over? 👍 or 👎. |
| Dobbelt op | `math/doubles` | A ladybird has the same dots on both wings, but only one wing is shown. How many in all? |
| Huskesedlen | `math/shopping-list` | Put exactly what the list says in the basket, then press ✓. |
| Tal og mængde | `math/number-pairs` | A memory game: the number 4 belongs with four apples. |
| Hop i takt | `math/skip-count` | Chalk squares skip by 2, then 5, then 10. Tap the missing number. |
| Hvor mange? | `math/estimation` | A jar flashes with balls. Få, nogle eller mange? Then count together. |
| Broen | `math/bridge-planks` | Lay planks of 1, 2 and 3 until they span the gap exactly. |

### Letters

| Game | Route | How it plays |
|------|-------|--------------|
| Bogstavfliser | `letters/letter-tiles` | Tap A–Å to hear them. Each tile shows both cases, like `A a`, in one font. Font and colour change on every tap. |
| Lyt efter bogstavet | `letters/hear-the-letter` | A letter is said until the matching tile is tapped. |
| Første bogstav | `letters/first-letter` | Which letter does the picture's word begin with? |
| Store og små | `letters/match-cases` | Drag each lower-case letter to its capital. |
| Bogstavtoget | `letters/order-letters` | Drag a piece of the alphabet into order. The first letter is already placed. |
| Byt bogstaverne | `letters/swap-letters` | Swap letters until they are in order. |
| Skriv bogstaver | `letters/trace-letter` | Pull a little sun along the strokes of a letter. |
| Rim | `letters/rhymes` | Which picture rhymes with the word? |
| Byg ordet | `letters/build-word` | Put the letters of a three- or four-letter word in place. The first one is given, and no extra letters are offered. |
| Bogstavjagt | `letters/letter-hunt` | Find every copy of one letter among many, in different fonts and later in both cases. |
| Klap ordet | `letters/syllables` | Clap once for every syllable in the word, then press ✓. Tapping the picture says the word slowly. |
| Æ, Ø eller Å? | `letters/danish-vowels` | Hear a word, and find which of the three letters is in it. The letter may be anywhere in the word. |
| En eller et? | `letters/en-or-et` | Drag each thing to *en* or *et*. The whole phrase is said when it lands. |
| Sæt ord sammen | `letters/compound-words` | Hear a compound word and find the missing half. The last three rounds ask for the first half. |
| Hvor er musen? | `letters/where-is-it` | On, under, beside, in, in front of or behind? Tap the picture that fits the sentence. |
| Skøre sætninger | `letters/silly-sentences` | *Grisen spiser is på månen!* Find who, what and where among the pictures. |
| Modsat | `letters/opposites` | Hear a word, and find the picture of its opposite. |
| En eller flere? | `letters/one-or-many` | *En and* or *ænder*? Tap the picture with one or with several. |
| Find ordet | `letters/word-search` | A word hides in a square of letters, across at first and later downwards. Tap its letters. |
| Hvilket monster? | `letters/which-monster` | *Stort, glad og stribet.* Listen to the whole description. The last rounds use the word *ikke*. |
| Find bogstavet | `letters/letter-grid` | A letter is said. Find it in a grid. Fonts stay ordinary: Fredoka, Patrick Hand, Playfair Display and Special Elite. Look-alike letters such as B/P are not mixed in the same grid. |
| Stav ordet | `letters/spell-word` | Spell the whole word. No letter is given, and some tiles do not belong. |
| Hvilket bogstav? | `letters/missing-letter` | A word with a hole. Vowels first, then other letters. |
| Find ordene | `letters/word-hunt` | Several short words hide in one square. Pull the finger from the first letter to the last. |
| Hør og find | `letters/hear-and-match` | One card says a word, the other shows the picture. |
| Sidste bogstav | `letters/last-letter` | Which letter does the word end with? |
| Sæt sætningen | `letters/sentence-scramble` | Picture cards of a short sentence, jumbled. Tap them into order. |
| Billedbogen | `letters/picture-book` | A tiny book with one missing word on each page. |
| Imellem | `letters/between-where` | Where is the mouse? *Imellem* is one of the answers. |

### Shapes and colours

| Game | Route | How it plays |
|------|-------|--------------|
| Form i hul | `shapes/shape-sorter` | Drag shapes into matching holes. |
| Bland farver | `shapes/colour-mixer` | Mix two paints to match the colour of the blob. White is one of the paints. |
| Sorter farver | `shapes/sort-colours` | Drag things to the basket of the same colour. |
| Spejlbillede | `shapes/mirror` | Paint the other wing of the butterfly so that the two match. |
| Byg et billede | `shapes/build-picture` | Place shapes to build a house, a boat, a rocket or an ice cream. Pieces are not turned. |
| Puslespil | `shapes/jigsaw` | Put a picture together from 4, 6, 9 and then 12 square pieces. |
| Perleplade | `shapes/bead-board` | Copy a bead picture: choose a colour, tap the pegs, then press ✓. |
| Tegn selv | `shapes/free-drawing` | A blank sheet and eight colours, with one stroke width and nothing to solve. ✓ when the drawing is done. |
| Hvilken brik passer? | `shapes/fitting-piece` | One large puzzle piece, and three to six that nearly fit. The bumps differ in shape, in or out, and height. |
| Mal efter tal | `shapes/colour-by-number` | Choose a paint with a number and tap the same number in the drawing. A number is the same colour in every picture. Four pictures. |
| Formdetektiven | `shapes/shape-detective` | A shape behind a curtain tells about its corners and sides. Which one is it? |
| Drej brikkerne | `shapes/turn-tiles` | A picture is cut into tiles that have been turned. Tap a tile to turn it a quarter. |
| Klisterbilledet | `shapes/sticker-scene` | Put stickers on a meadow, a sea, a night sky or a snowy hill. Nothing to solve. ✓ when the picture is done. |
| Farvegryden | `shapes/colour-cauldron` | Mix up to eight drops of five paints. Every new colour goes on the shelf. |
| Samme farve | `shapes/match-colour` | Mix exactly the colour that is shown. |
| Pixelbilleder | `shapes/pixel-art` | Copy a small picture onto squared paper, like a bead board with more colours. |
| Malebogen | `shapes/colouring-book` | Colour a drawing in any colours. When every part has one, the name is said. |
| Tryllebrættet | `shapes/magic-board` | A black board with glowing brushes and stamps. Nothing to solve. |
| Klæd på | `shapes/dress-up` | *En rød hue og gule bukser.* Choose a colour, then tap the garment. |
| Mal efter bogstav | `shapes/colour-by-letter` | Like *Mal efter tal*, but the fields hold A, B, C, Æ, Ø and Å. |
| Fold papiret | `shapes/origami` | Three taps fold a square into a hat, a boat or a plane. |

### Logic

| Game | Route | How it plays |
|------|-------|--------------|
| Vendespil | `logic/memory` | Find the pairs: 3, 4, then 6. A wrong pair is part of the game. |
| Hvad kommer nu? | `logic/patterns` | Continue the pattern on the caterpillar. |
| Find skyggen | `logic/shadow-match` | Tap the thing that casts the shadow. |
| Hjælp robotten | `logic/robot-path` | Plan a route with arrows, then run it. A first taste of programming. |
| Labyrint | `logic/maze` | Lead the mouse to the cheese with a finger. A new random maze every time. |
| Hvem passer ikke? | `logic/odd-one-out` | Three things belong together. Tap the one that does not. |
| Lille til stor | `logic/by-size` | Tap the animals from smallest to largest. |
| Hvad er væk? | `logic/what-disappeared` | Look for as long as you like, then find what vanished behind the curtain. |
| Frugtsudoku | `logic/picture-sudoku` | Fill the open places so that every row and column has each fruit once. 3 × 3, then 4 × 4. |
| Find forskellen | `logic/spot-difference` | Two pictures are nearly the same. Tap the one, two or three things that differ. |
| Vandrøret | `logic/pipes` | Turn the pipes until the water reaches the plant. The water shows how far it gets. There is always a way through. |
| Trafikprop | `logic/traffic-jam` | Slide the cars away so that the fire engine can get out. Drag a car, or tap it to send it as far as it can go. |
| Skattekortet | `logic/treasure-map` | *Under frøen, ud for æblet.* Later with letters and numbers, as on a real map. |
| Jeg ser noget | `logic/i-spy` | *Jeg ser to ting, der kan flyve.* Find them all in a mixed pile. |
| To ringe | `logic/two-rings` | One ring is for a colour, the other for a shape. What fits both goes in the middle. |
| Ret vejen | `logic/fix-the-path` | Signs lead the squirrel to the nut, but one points the wrong way. Find it and turn it. Two are wrong in the last round. |
| Talmaskinen | `logic/number-machine` | The machine does the same to every number. See it twice, then guess the third. |
| Tandhjul | `logic/gears` | Find the gear that fits the gap, and the whole row turns. |
| Den store labyrint | `logic/big-maze` | A larger maze. Dragging from the middle of the trail cuts the trail back to that cell. |
| Talsudoku | `logic/number-sudoku` | A 4 × 4 square. Every row and column holds 1, 2, 3 and 4 once. |
| Fem forskelle | `logic/five-differences` | Two pictures. Later rounds hide five differences. |
| Kig først | `logic/peek-memory` | Cards lie face up. A ring counts down from 10, or tap when ready. Then find the pairs. |
| Skruerne løs | `logic/unscrew` | Unscrew the top board first, then the next. |
| Boblerne | `logic/bubble-pop` | Pop only the bubbles that match: blue, the letter S, and so on. |
| Kun frugt! | `logic/slice-only` | Tap only the things that belong. Nothing falls on a timer. |
| Pusle-prik | `logic/nonogram` | Numbers at the edge say how many squares belong to the picture. |

### Nature

| Game | Route | How it plays |
|------|-------|--------------|
| Hvor bor dyret? | `nature/animal-homes` | Drag animals to the sea, the farm or the forest. |
| Flyder det? | `nature/sink-or-float` | Guess whether a thing floats or sinks, then watch. |
| Se det vokse | `nature/growing` | Put the stages of a butterfly, a chestnut, a sunflower, a hen or a person in order. |
| Vejret | `nature/weather` | It rains, snows or the sun shines. What goes with the weather? |
| Dag eller nat? | `nature/day-night` | Which animals are awake by day, and which by night? |
| Magneten | `nature/magnet` | Which things stick to a magnet? |
| Hvem spiser hvad? | `nature/who-eats` | Drag each food to the animal that eats it. |
| Min krop | `nature/body` | Where is the nose? Tap parts of a face, then of a whole child. A wrong tap is named. |
| Sorter skrald | `nature/recycling` | Drag rubbish to food waste, paper or metal. |
| Årstiderne | `nature/seasons` | Drag things to spring, summer, autumn or winter. |
| Hvem gik her? | `nature/footprints` | Tracks in the snow. A dog, a hen, a duck, a horse, a boy, a snake or a car? |
| Hvordan har de det? | `nature/feelings` | Something happens to a child. Which face fits: glad, sad, angry, scared or tired? The feeling is named afterwards. |
| Over vejen | `nature/crossing` | Wait for green, later for an empty road. Once it is safe it stays safe, so there is no hurry. |
| Solens skygge | `nature/shade` | Move the sun until the shadow of the tree falls on the hot dog. |
| Pak kufferten | `nature/packing` | What is needed at the beach, in the snow, in a tent, at grandma's or for football? The silly things stay at home. |
| Ugedagstoget | `nature/weekdays` | What comes after Monday? Couple the days to the train in order. |
| Gemt i naturen | `nature/camouflage` | Find the animal that blends into bark, leaves or snow, then hear why. |
| Planeterne | `nature/planets` | Put the sun and the first planets in order. |
| Drivhuset | `nature/greenhouse` | Keep water, sun and soil in the happy middle for three days. The plant does not die. |
| Træk vejret | `nature/breathe` | Breathe with a bubble: in, hold, out. Three times. |

### Music

| Game | Route | How it plays |
|------|-------|--------------|
| Dyrekoret | `music/animal-choir` | Listen to a short animal melody and repeat it. |
| Xylofon | `music/xylophone` | Play freely, or follow the glowing bar through *Blinke, blinke, stjerne lille* or *Mester Jakob*. |
| Slå takten | `music/drum-beat` | Hit the drum each time it jumps. |
| Høj eller lav? | `music/high-low` | Is the bear singing low or the mouse singing high? |
| Hvilket instrument? | `music/instruments` | Which instrument is playing? A wrong guess plays that one, for comparison. |
| Lav en sang | `music/song-maker` | Place notes on a grid and hear them as a song. Nothing to solve. ✓ when the song is done. |
| Bank, bank! | `music/knock-knock` | How many times is there a knock on the door? Then see who it was. The door also shakes, so the game works with sound off. |
| Hurtig eller langsom? | `music/fast-slow` | Footsteps behind a tree: the slow tortoise or the quick hare? |
| Op eller ned? | `music/up-down` | Does the tune climb the stairs or go down? Five notes at first, then fewer, down to two. |
| Lydvendespil | `music/sound-memory` | A memory game for the ears: find the two presents that hold the same instrument. |
| Køkkenrytmer | `music/kitchen-beat` | Copy the cook's rhythm for pot, spoon and hands on a grid of four beats, then press ✓. The rhythm stays visible, so the game works with sound off. |
| Melodi-følgeren | `music/melody-follow` | A figure hops along the piano through *Mester Jakob*, *Mariehønen Evigglad* or *Lille Peter Edderkop*. Piano, xylophone or bells. C-D-E or Do-Re-Mi. |
| Orkestret | `music/orchestra` | Turn players on and off to mix a little band. Nothing to solve. |
| Ram tonen | `music/pitch-piano` | A bird sings a note. Tap the matching key. Later, two notes in a row. |
| Lydkufferten | `music/sound-suitcase` | Open a suitcase, hear the sound, then hear the Danish word. |
| Gentag melodien | `music/piano-echo` | The piano blinks 2–4 keys. Play the same pattern back. |
| Støj eller musik? | `music/noise-or-music` | Is it music, or an everyday noise? |
| Mange instrumenter | `music/multi-instrument` | The same keys, many instruments. Nothing to solve. |
| Lydbilleder | `music/sound-board` | Picture cards. Tap one to hear the sound, then the word. |
| Flag | `music/flags` | Tap a flag to hear the country's name and a greeting. |
| Højt og hurtigt | `music/loud-fast` | Make a short tune loud or quiet, fast or slow, as asked. |

### Coding

| Game | Route | How it plays |
|------|-------|--------------|
| Robotten koder | `coding/robot-program` | Write a program of forward, turn and around, then run it. Later rooms have a key and a locked door. |
| Kør robotten | `coding/drive-robot` | Drive the robot with forward, back, left and right. |
| Gentag | `coding/loop-robot` | Only room for a few cards. The robot starts the program over until it arrives. |
| Trylleknappen | `coding/magic-button` | One card stands for several steps. |
| Find fejlen | `coding/bug-hunt` | A program with one wrong card. Run it, then tap the card to change it. |
| Hvor ender den? | `coding/where-does-it-end` | Read a program and tap the cell where the robot will stop. |
| Tegnerobotten | `coding/drawing-robot` | Write the program that draws the dotted figure. |
| Dansen | `coding/dance-loop` | Find the part that repeats, and how many times. |
| Hvis så | `coding/if-then` | If the toy fits the card, it goes left; else right. |
| Portene | `coding/filters` | Gates in a row. Which toys pass them all? |
| Opskriften | `coding/recipe` | Put everyday steps in order. The robot does exactly what it is told. |
| Lamperne | `coding/lamps` | Each switch turns several lamps. Get them all to shine. |
| Computerens tal | `coding/computer-numbers` | Cards with 1, 2, 4 and 8 dots. Turn the ones that make the number. |
| Hemmelig kode | `coding/secret-code` | Pictures stand for letters. Decode the word. |
| Sorteringsmaskinen | `coding/sorting-machine` | Look at two neighbours. Swap them, or leave them. |
| Lys-robotten | `coding/paint-robot` | Light every floor tile the robot can stand on. |
| Stjerne-ruten | `coding/star-run` | Collect every star, then reach the battery. |
| Køen | `coding/queue` | Help the animal that came first. |
| Stakken | `coding/stack` | Take the top plate first. |
| Trafiklys | `coding/traffic-lights` | The robot may only go when the light is green. |

## Ideas

Each idea was compared with the built games by how it plays. The wording of each idea is kept.

- **Still open:** nothing in the app plays this way yet.
- **Partly covered:** a built game is close. The note says what is different.
- **Covered:** the named game already plays this way. The scenery in the idea may differ.

Of the 147 ideas, 19 are still open, 48 are partly covered and 80 are covered.

### Still open

#### Letters and reading

- **My name:** arrange the letters of the child's own name. Needs a place where a parent can type the name.
- **Letter sounds:** as *Lyt efter bogstavet*, but with the sound a letter makes. Needs recorded sounds, since the browser voice only says letter names reliably.
- **Beginning Blend Cannon:** A cannon has launch pads labeled `bl`, `st`, `tr`, `cr`. Load the right blend to fire a word-ball (`_op`, `_ee`, `_ab`) into a matching target crate.
- **Digraph Detective:** A magnifying glass scans pictures (`ship`, `cheese`, `thumb`, `whale`). Drag the `sh`, `ch`, `th`, or `wh` lens over the word to reveal the hidden sound.
- **Same-Sound Picnic:** A blanket holds four items; three share a vowel or ending sound and one doesn't. Tap the picnic spoiler to clear the blanket.
- **Sight-Word Stepping Stones:** Cross a pond by tapping high-frequency words (`the`, `and`, `can`, `look`) as the narrator calls them—no picture crutches, pure recognition speed.
- **Action Verb Charades:** Animated silhouettes jump, climb, sniff, balance, or wave. Match the verb card to the motion, then swap the verb to change the animation.
- **Label the Room:** Drag word stickers (`door`, `lamp`, `rug`, `window`) onto hotspots in a cozy bedroom diagram, with optional audio hints for early readers.
- **Punctuation Postman:** Deliver envelopes stamped with `.`, `?`, or `!` to mailboxes beside sentences (*"Where is my hat"*, *"What a big cake"*, *"The dog naps"*).
- **Blødt D eller Hårdt D?:** En robot siger et ord højt (*dør*, *mad*, *danse*, *båd*, *hund*). Vælg om `d`'et skal smides i **hårdt d**-kassen eller **blødt d**-kassen – en kæmpe hjælp til tidlig dansk læsning.
- **Stumt D og Stumt H:** Små spøgelsesbogstaver gemmer sig i ord som *hund*, *mand*, *hval*, *hjem* og *hvem*. Tap på det bogstav, som man ikke kan høre, så det bliver gennemsigtigt og fniser.
- **Lang eller kort vokal?:** En bil kører over en lang bro eller en kort bump-vej, når ordet læses højt (*mose* vs. *mosse*, *kage* vs. *kat*, *sol* vs. *sok*). Vælg om vokal-lyden er lang eller kort.
- **Konsonantklynge-raketten:** Mange danske børn snubler over starten af ord som *skr-*, *str-*, *sp-*, *kn-* og *fr-*. Saml startlyden på raketten (*fr* + *ø*, *sk* + *o*, *st* + *ol*), så den kan lette.
- **Spørgsmålsord-skattejagt:** En detektiv mangler det rigtige `hv`-ord (*hvem*, *hvad*, *hvor*, *hvornår*, *hvorfor*). Match spørgsmålet med det rigtige svar (*"___ spiser bananen?" → "Aben!"*).

#### Nature and the world

- **Animal sounds:** who says *muh*? Also needs recordings.
- **Volcano / Fizz Lab:** Mix baking-soda-style powders and color drops in a beaker to trigger safe, colorful foam eruptions and learn cause-and-effect states.
- **Sink-Drain Water Lock:** Open and close sluice gates along a canal to raise a boat to the next water level—an intuitive intro to engineering and volume.

#### Music, making and everyday life

- **Line-Width Painter:** Paint a simple drawing using only thick, medium, or thin strokes to feel how brush weight changes readability.
- **Table Manners / Turn Order:** Short comic dilemmas (*"Two kids grab the same ball"*) with 3 response choices—focus on positive, concrete actions rather than lecturing.

### Partly covered

- **Potion Brewing (Addition & Subtraction):** A cauldron needs exactly `7` glowing berries. Drop groups of berries from bowls labeled `1`, `2`, `3`, or scoop extras out if it overflows. Visualizes part-part-whole relationships. ◐ *Vippen* and *Butikken*: the child reaches a total with weights or coins. There is no cauldron, and nothing is scooped out.
- **Monster Shopkeeper:** A silly monster buys an item costing `6` coins and drops coins on the counter. The kid drags the matching amount—or counts up to give change. Great for subitizing and simple money math. ◐ *Butikken*: the child pays the price. Giving change is missing.
- **Slicing the Pizza (Intro Fractions):** Hungry animals want equal slices (`2` friends = halves, `4` friends = quarters). Drag a cutter or tap dashed lines to split the pizza fairly so every animal gets the same size. ◐ *Del pizzaen*: the child chooses a pizza that is already cut fairly.
- **Clock Tower Fixer:** A sleepy town clock needs to be set to whole or half hours (`"It's 3 o'clock—wake up the baker!"`). Spin the big hand and watch the sun/moon and town animations react to the time. ◐ *Hvad er klokken?*: whole hours only, and only the short hand.
- **Sound-Out Rocket:** A rocket is missing fuel cells corresponding to letters/phonemes of a short word (e.g., `S - O - L`). Dragging each letter into place plays its *phoneme* (not just its letter name); once filled, the rocket blends the word aloud and blasts off. ◐ *Byg ordet*: the letters are named. Letter sounds need recordings.
- **Feed the Letter Monster:** A picky monster only eats foods or objects starting with a specific sound (e.g., *"I only want things starting with /m/"*). Drag valid items into its mouth; wrong items get politely spat out with a funny giggle. ◐ *Første bogstav*: one picture at a time.
- **Word Builder Bridge:** A gap separates a character from a treat. Assemble the right word from letter tiles (with 1–2 distractor letters) to form the bridge planks. ◐ *Byg ordet*: only the letters of the word are offered.
- **First / Last Sound Race:** A character runs toward a finish line by hopping only on bubbles that end with the target sound (e.g., *"Ends with /t/: cat, dog, hat, sun"*). ◐ *Sidste bogstav*: the last letter. The last *sound* needs recordings.
- **Tracing Trails:** Trace letters, numbers, or zig-zags with a finger or mouse so a tiny car, bee, or paintbrush leaves a sparkling trail behind it. Include directional arrows so stroke order feels natural. ◐ *Skriv bogstaver*: letters only. Numbers and zig-zags are missing.
- **Hungry Caterpillar (Number Ordering):** A caterpillar's body segments show numbers with a few blanks (`2, __, 4, __, 6`). Drag the missing numbered leaves into place so it can wiggle off the screen. ◐ *Tal på plads*: the row has no blanks in the middle. The first number is already placed.
- **Elevator Rescue:** A tower shows floors `0` to `10` (or `-3` to `5` for an early peek at negative numbers). A prompt says *"Take the cat down 2 floors from 6"*—press the buttons or drag the elevator cable to the right floor. ◐ *Kænguruhop*: the same hop, sideways, and never below zero.
- **Color-by-Number Sum:** A simple line-art picture has tiny equations inside each region (`2 + 1`, `4 - 1`). Pick the paint bucket matching the answer to fill the scene. ◐ *Mal efter tal*: the regions hold numbers, and the child does no sums.
- **Missing Vowel Train:** A short word sits on a banner with its middle vowel missing (`C _ T`, `H _ T`, `P _ N`). Try dropping different vowels in to hear how the *real* sound changes and see which one matches the picture. ◐ *Æ, Ø eller Å?*: the child hears which of those three letters is in the word. No vowel is dropped in.
- **Sorting Basket (Categories):** Two labeled laundry baskets sit side by side (`Animals` vs. `Food`, or `Things that fly` vs. `Things that swim`). Rapidly toss falling items into the right basket to build vocabulary. ◐ The sorting games, such as *Hvor bor dyret?*: the things wait to be dragged. Nothing falls, because the games have no timers.
- **Compound Word Mashup:** Two picture tiles combine on a workbench (`SNOW` + `MAN`, `SOL` + `BRILLER`, `REGN` + `BUE`). Drag the two right halves together to fuse them into a brand-new picture. ◐ *Sæt ord sammen*: the child picks the missing half of a word that is spoken.
- **Blueprint Blocks (Spatial Rotation):** A simple 2D silhouette or tower blueprint sits on the left. Drag and rotate tangram-style blocks on the right to fill the outline. ◐ *Byg et billede*: the pieces fit as they are. *Drej brikkerne* turns square tiles, but builds no outline.
- **Sequencing Stories:** Three or four comic panels are shuffled out of order (e.g., *seed planted → sprout → flower → bee visits*). Drag them into the timeline slots from first to last, then play back the mini-story. ◐ *Se det vokse*: the stories are about growing.
- **Day & Night Routine:** A spinning dial switches between morning, afternoon, evening, and night. Drag activities (brushing teeth, eating lunch, stargazing, waking up) onto the right part of the day. ◐ *Dag eller nat?*: which animals are awake. The child's own day is missing.
- **Food Chain Stack:** Build a simple 3-layer stack showing who eats what (e.g., *grass → rabbit → fox*, or *sun → flower → bee*) to watch energy pulse up the chain. ◐ *Hvem spiser hvad?*: one animal and its food.
- **Animal Habitat Match:** Drag animals (penguin, camel, frog, squirrel) into the right biome (ice floe, desert, pond, forest). Wrong drops trigger a gentle, funny shiver/sweat animation and a hint. ◐ *Hvor bor dyret?*: the sea, the farm and the forest.
- **Recycle Factory:** Trash slides down a belt toward three bins (paper, glass/plastic, compost). Sort items into the right bin to power a small town windmill or garden. ◐ *Sorter skrald*: food waste, paper and metal.
- **Lifecycle Spinner:** Spin a circular wheel to step an organism through its stages (*egg → caterpillar → chrysalis → butterfly*, or *acorn → sapling → oak tree*). ◐ *Se det vokse*: the child puts the stages in order. There is no wheel.
- **Tangram Animal Studio:** Seven simple geometric pieces snap softly near a faint animal outline (cat, swan, boat). Flip or rotate pieces to bring the picture to life. ◐ *Byg et billede*: the pieces are placed, and they are not turned or flipped.
- **Ten-Frame Fireflies:** A glowing jar holds a `2x5` grid of slots. Tap to catch fireflies until the frame matches the target number, then group two jars to introduce teens (`10 + 4`). ◐ *Tiervenner*: the tray fills to ten. *Tiere og enere* builds the teens, with sticks and cubes.
- **Subitizing Flashcards:** A tray of dots appears for 1.5 seconds in dice, domino, or random clusters. Tap the matching numeral before the tray flips—builds instant quantity sense without counting one by one. ◐ *Terninger*: the dots stay visible.
- **Before & After Train:** A locomotive shows a number (`7`), and the caboose is empty. Drag the `6` car in front and the `8` car behind to couple the train. ◐ *Tal på plads*: the neighbours sit in a longer row.
- **Fraction Bakery:** Display cases show pies cut into halves, thirds, or quarters with a few slices sold. Match the order card (`"1/2 left"`, `"3/4 left"`) to the right tray. ◐ *Del pizzaen*: the pizzas are whole.
- **Measurement Ribbon:** Cut a virtual ribbon to match a sticker bar (e.g., `"as long as 4 shoes"`). Stretch or trim it with scissors until the ends align. ◐ *Hvor lang er den?*: the child measures with blocks.
- **Number Bond Pebbles:** A pebble sits in a top circle while two circles below hold parts. Drag stones between the bottom circles to find every way to split `8`. ◐ *Tiervenner* and *Hvad mangler?*: one split of a given number. The child does not find every way.
- **Vokal-skifte (Københaveri/lydleg):** Et kort ord mangler vokalen (*k_t*, *b_l*, *s_l*). Prøv at trække `a`, `e`, `i`, `o`, `u`, `y`, `æ`, `ø`, `å` ind én ad gangen og hør, hvordan ordet (og billedet!) ændrer sig. ◐ *Æ, Ø eller Å?*: only those three vowels, and none is dropped into the word.
- **Læse-stigen (Lix-let):** Start med 2-bogstavsord (*is, øl, ål, so, ko*), videre til lydrette 3-bogstavsord (*sol, kat, bil, mus, hat*) og derefter små sætninger (*"En kat sad i en sol"*). Børnene bygger bogstaveligt talt trin for trin op til et slot. ◐ *Byg ordet*: words of three and four letters, and no sentences.
- **Sammensatte ord-værkstedet:** Dansk elsker sammensatte ord! Kombiner to billedebrikker på et samlebånd (*sol* + *briller*, *regn* + *jakke*, *tand* + *børste*, *fod* + *bold*, *sne* + *mand*), og se det nye billede blive til. ◐ *Sæt ord sammen*: the child finds the missing half.
- **Danske mønter i kiosken:** Køb en is, et æble eller en ballon med rigtige danske mønter (`1 kr`, `2 kr`, `5 kr`, `10 kr`, `20 kr`). Træk mønter op på disken, indtil beløbet passer. ◐ *Butikken*: coins of 1, 2 and 5 kroner, and prices up to 10.
- **Halv i og kvart i (Uret på dansk):** Øv den danske måde at sige klokken på (*"halv tre"* = 2:30, *"kvart over fire"* = 4:15, *"fem i fem"* = 4:55). Drej viseren, og se solen/månen flytte sig. ◐ *Hvad er klokken?*: whole hours.
- **Kort-spil / Højeste tal:** En simpel version af *krig* mod en sød robot. Vend et kort med et tal (eller en lille regnestykke), og tryk på det højeste. ◐ *Hvem er størst?*: two brick towers, and no robot.
- **Årstider & Måneder-hjulet:** Drej et hjul gennem *forår, sommer, efterår, vinter*, og træk typiske danske ting på plads (*fastelavnsbolle, sommerferie/is, kastanjer, sne/jul*). ◐ *Årstiderne*: things of the four seasons. The months and the wheel are missing.
- **Trafiksikkerhed (På cykel og gåben):** Små kryds med fodgængerfelt, cykelsti og lyskurv. Vælg hvornår figuren må gå/cykle over, og hvor den skal kigge hen først. ◐ *Over vejen*: on foot.
- **Affaldssortering (Danske piktogrammer):** En rigtig god hverdagsleg med danske sorteringskategorier (*Madaffald, Papir/Pap, Plast, Glas, Restaffald*). Træk tingen i den rigtige spand. ◐ *Sorter skrald*: food waste, paper and metal.
- **Hvor bor dyret? (Dansk natur):** Sorter danske og kendte dyr i *Skoven* (ræv, egern, hjort), *Stranden/Havet* (sæl, krabbe, måge), *Bondegården* (ko, gris, høne) og *Haven* (pindsvin, snegl, mariehøne). ◐ *Hvor bor dyret?*: the sea, the farm and the forest. The garden is missing, and the hedgehog lives in the forest.
- **Hvem er størst/længst/tungest?:** Sammenlign tre kendte ting (f.eks. *et æble, en vandmelon, en vindrue*), og sæt dem i rækkefølge på en vægt eller en målepind. ◐ *Lille til stor*: size. *Vippen* compares weight in a different way.
- **Tempo Runner:** A character jogs to a steady drumbeat. Tap **slower**, **steady**, or **faster** controls to keep the runner synced with the metronome. ◐ *Hurtig eller langsom?*: the child listens. There is nothing to steer.
- **Call-and-Response Chant:** A friendly parrot sings a short 2-bar rhythmic motif; tap a single button on the beat to echo it back. ◐ *Dyrekoret*: the child echoes a melody by tapping the animals. *Slå takten* keeps a beat.
- **Body Clue Detective:** A character has clenched fists, crossed arms, or drooping shoulders. Pick which feeling matches and suggest a helpful next step. ◐ *Hvordan har de det?*: a short story and a face.
- **Season Tree:** Drag spring blossoms, summer leaves, autumn colors, and bare winter branches onto the same oak tree to match a month or holiday clue. ◐ *Årstiderne*: things of the season, sorted into four places.
- **Plural / Singular Workshop:** A machine has a `1` lever and a `2+` lever. Pull the lever to morph `cat → cats`, `bus → buses`, or `mouse → mice` while the illustration multiplies. ◐ *En eller flere?*: the child hears the word and finds the picture. There is no lever, and the word is not written.
- **Flertal-maskinen:** Træk i håndtaget for at skifte mellem `1` og `flere` (*en ko → flere køer*, *et hus → flere huse*, *en and → flere ænder*, *en fod → flere fødder*). Viser både stavning og ændring i vokal. ◐ *En eller flere?*: the change of vowel is heard. The spelling is not shown, and there is no lever.
- **Tillægsord-trylleriet:** En neutral figur står på scenen. Tryk på ordkort som *stor*, *lille*, *glad*, *våd*, *stribet*, *hurtig*, så figuren øjeblikkeligt ændrer sig til det, der står. ◐ *Hvilket monster?*: the child hears the words and finds the monster. The words do not change it.
- **Condition Gate (Color + Shape):** A robot guard asks for *"A ticket that is BLUE **and** a TRIANGLE"* (or *"NOT red"*). Pick the valid shapes from a tray to open the castle drawbridge. ◐ *Hvilket monster?*: up to three words, and *ikke*. Only one monster fits, and it is not about shapes.

### Covered

- **What time is it?** Set the hands of a clock to a whole hour. Better suited to a slightly older child. ✅ *Hvad er klokken?*
- **Match shapes:** one puzzle piece on the left, then show e.g. 6 different pieces on the right. Pick the one that fits. ✅ *Hvilken brik passer?*
- **Number Line Hopper:** A character stands on a stepping-stone path (0–10 or 0–20). A target number or simple equation (`3 + 2`) is read aloud; the kid taps stones to hop forward or backward to land on the right spot. ✅ *Kænguruhop*: the line runs from 0 to 10, and the hop is a plain count.
- **Balance Scale Lab:** A two-pan seesaw holds weights on the left (e.g., a `5` block and a `2` block). The kid drags combinations of blocks onto the right pan until the scale levels out and chimes. ✅ *Vippen*: one animal on a seesaw.
- **Pattern Train:** A freight train rolls in with shaped/colored cargo cars (`red circle, blue square, red circle, ___`). Drag the right car from the yard to complete the pattern and make the train whistle and depart. ✅ *Hvad kommer nu?*
- **Odd One Out (Sorting & Sets):** Four objects appear (e.g., three triangles and a circle, or three pairs of socks and a single glove). Tap the one that breaks the rule. ✅ *Hvem passer ikke?*
- **Mystery Box Counting:** An animated box shakes while `4` marbles drop inside one by one (with distinct clink sounds), then `2` more drop in. Ask how many are hiding inside before lifting the lid to reveal and verify. ✅ *Den hemmelige kasse*
- **Rhyme River:** Stepping stones show pictures/words floating in a stream. Only the stones that rhyme with the prompt word (e.g., *kat / hat / nat*) stay solid; non-rhymes splash gently if tapped. ✅ *Rim*
- **Syllable Drum:** A word is spoken aloud while an animal bounces. The kid taps a drum once per syllable to light up matching beats (e.g., `ba-na-na` = 3 taps). ✅ *Klap ordet*
- **Silly Sentence Mixer:** Three spinning slot-machine columns (`WHO` + `DOES WHAT` + `WHERE`). Kids read or listen to the resulting sentence (e.g., *"The dog sleeps on the moon"*) and tap the matching illustration—or assemble the slots to match a picture. ✅ *Skøre sætninger*: the child hears the sentence and finds who, what and where.
- **Uppercase / Lowercase Match:** Baby animals (lowercase) are separated from their parent animals (uppercase). Drag each baby back to its parent to trigger a reunion animation. ✅ *Store og små*
- **Arrow Bot Maze:** Guide a little robot across a small grid (4x4 or 5x5) to reach a star while avoiding puddles. The kid queues up arrow cards (`Up`, `Right`, `Right`, `Down`), hits **Play**, and watches the robot execute the program step by step. ✅ *Hjælp robotten*
- **Shadow Match:** A flashlight sweeps across a dark room showing only silhouettes of everyday objects or animals. Drag the real object onto its matching shadow. ✅ *Find skyggen*: the child taps the thing.
- **What Disappeared?:** Five toys sit on a shelf. A curtain drops for 2 seconds, one toy sneaks away, and the curtain rises. Tap the silhouette/choice of what's missing. ✅ *Hvad er væk?*: the child decides when the curtain falls.
- **Rhythm Echo:** A frog croaks a short 3–4 beat pattern on lily pads (varying color and pitch). Tap the lily pads back in the same order—great for working memory and auditory processing. ✅ *Dyrekoret*
- **Equal Groups Picnic:** Plates sit on a picnic blanket (e.g., `3` plates) and a basket holds `9` strawberries. Deal them out one by one so every plate has the same amount—a gentle, tactile intro to division and multiplication. ✅ *Del lige*
- **Measuring Worm:** An everyday object (a spoon, shoe, or pencil) sits above a row of paperclips or wooden blocks. Drag blocks end-to-end along the object to see *"How many blocks long is it?"* ✅ *Hvor lang er den?*
- **Sink or Float Tub:** Drop everyday items (a rubber duck, a key, a sponge, a stone) into a bathtub. Guess *sink* or *float* first, then watch the splash and physics settle. ✅ *Flyder det?*
- **Weather Wardrobe:** Look out the window to see rain, snow, blistering sun, or strong wind. Dress a character in appropriate clothes (rainboots, mittens, sunglasses) before they step outside. ✅ *Vejret*: the child picks the thing that fits. Wind is missing, and there are other fitting things besides clothes.
- **Color Mixing Cauldron:** Drop two primary paint blobs (red + yellow, blue + yellow, red + blue) into a mixing bowl, stir with a finger/mouse, and discover the resulting color before matching a target swatch. ✅ *Bland farver*: white is a paint too.
- **Pipe Plumber:** Water wants to flow from a tank to a thirsty flower. Tap curved and straight pipe tiles to rotate them until there's one unbroken path. ✅ *Vandrøret*
- **Mirror Symmetry Painter:** A grid is split down the middle with a dotted mirror line. One side shows a simple pixel butterfly or rocket; paint the mirrored squares on the other side to complete it. ✅ *Spejlbillede*
- **Tower of Order (Size Sorting):** Three to five nesting dolls, mushrooms, or Russian matryoshkas are scrambled. Line them up from shortest to tallest so they click into place and play an ascending xylophone scale. ✅ *Lille til stor*: the child taps the animals in order.
- **Traffic Jam Slide:** A tiny version of *Rush Hour* (just 3–4 blocks) on a `4x4` grid. Slide wooden logs or cars forward/backward to clear a path for the red fire truck to exit. ✅ *Trafikprop*: the later parks are larger.
- **Pitch Staircase:** Five monsters stand on stairs playing a 5-note scale. Listen to two notes and tap whether the second one went **higher** or **lower** (or arrange them from lowest to highest). ✅ *Op eller ned?*
- **Dot-to-Dot Constellation:** A starry night sky hides numbered dots (`1–10` or `1–20`). Connect them in order to reveal a glowing animal constellation that animates once finished. ✅ *Prik til prik*: up to 12 dots.
- **Emotion Mirror:** A short mini-scenario plays (*"Sam dropped his ice cream"* or *"Mia opened a surprise gift"*). Pick the matching facial expression (*happy, sad, surprised, angry*) and hear the emotion named. ✅ *Hvordan har de det?*: the faces are glad, sad, angry, scared and tired.
- **Slow-and-Steady Maze:** Guide a snail or ladybug along a winding garden path without bumping the hedges. Rewards smooth mouse/touch control without punishing timers. ✅ *Labyrint*
- **Coin Piggy Bank:** A piggy bank shows a price tag (e.g., `10` kr or `5` units). Drag coins of different denominations into the slot until the total hits the target without going over. ✅ *Butikken*: going over wobbles when the child presses ✓.
- **More, Less, Same Scales:** Two baskets of fruit sit beside a comparison dial (`<`, `=`, `>`). Pick the symbol showing which basket wins—or drag apples until both sides are equal. ✅ *Hvem er størst?*: two towers, and `=` on a tie.
- **Magnet Tester:** Touch a bar magnet to a tray of spoons, coins, feathers, corks, and nails. Sort items into **attracted** and **not attracted** bins. ✅ *Magneten*
- **Footprint Tracker:** Match paw prints, hooves, webbed feet, and bird tracks in mud to the animal that walked past. ✅ *Hvem gik her?*: also a boy's foot, a snake and a car.
- **Grid Coordinate Treasure:** A `4x4` pirate map labels rows `A–D` and columns `1–4`. Dig at `B3` to uncover clues and follow the trail to the chest. ✅ *Skattekortet*: pictures first, then letters and numbers.
- **Sequence Copycat (Simon):** Four colored lanterns pulse in a growing melody. Repeat the exact sequence—starting at 2 steps and climbing gently. ✅ *Dyrekoret*
- **Spot the Difference Cozy:** Two nearly identical cottage scenes have 3–5 subtle swaps (missing chimney, flipped flag, extra mushroom). Tap each difference to highlight it. ✅ *Find forskellen*: one, two or three differences, in a grid of things.
- **Xylophone Tune Maker:** Tap color-coded bars to play *Twinkle* or *Mary Had a Little Lamb* using glowing guide dots—then switch to free play. ✅ *Xylofon*
- **Instrument Spotter:** Hear a solo pluck, blow, or tap (guitar, flute, drum, piano) and pick the instrument family that made it. ✅ *Hvilket instrument?*
- **Sharing Fairly:** Three kids want to share cookies, crayons, or swings. Drag items until everyone has an equal share—or negotiate a turn order. ✅ *Del lige*
- **Æ, Ø og Å-detektiven:** Tre monstre bor i hver sit hus mærket `Æ`, `Ø` og `Å`. Træk billeder ind i det rigtige hus efter deres første eller mellemste lyd (*æble*, *øje*, *ål*, *pære*, *sø*, *båd*). ✅ *Æ, Ø eller Å?*: the child hears the word and taps the letter. The letter may sit anywhere in the word.
- **En eller Et? (Kønssortering):** To postkasser står klar: en blå til **en** (*en kat, en bold, en bil*) og en rød til **et** (*et hus, et æble, et træ*). Træk ordet i den rigtige kasse, og hør hele udtrykket læst højt. ✅ *En eller et?*
- **Rim-floden (danske rim):** Trædesten i en å har ord og billeder (*kat, hat, nat, bil*). Kun de sten, der rimer på det oplæste ord, bliver liggende; de andre plasker blidt. ✅ *Rim*
- **Stavelse-trommen:** Slå på en tromme én gang for hver stavelse i et dansk ord (*ka-ka-o*, *e-le-fant*, *skil-te-vag-ter*, *is*). Trommerne lyser op i takt. ✅ *Klap ordet*
- **Tier-vennernes bro:** To tal skal altid give `10` sammen for at bygge en bro (*3 + 7*, *4 + 6*, *1 + 9*). Et klassisk dansk indskolingsgreb pakket ind som et hurtigt puslespil. ✅ *Tiervenner*
- **Del lige over (Halvering):** En kanin og en hund skal dele `6`, `8` eller `10` gulerødder fuldstændig ligeligt. En blid, visuel intro til division og lige/ulige tal. ✅ *Del lige*: two friends, then three. Odd and even are not named.
- **Kodetegning (Stifinder):** Lær tidlig programmering uden tekst. Sæt pilekort (`Op`, `Ned`, `Venstre`, `Højre`) i rækkefølge for at få et egern hen til nødderne, uden at det rammer vandpytter. ✅ *Hjælp robotten*
- **Mønster-kæden:** En perlekæde mangler de sidste 2–3 perler i et farve- eller formmønster. Træk de rigtige perler på snoren, så kæden kan lukkes. ✅ *Hvad kommer nu?*: the child picks the next bead.
- **Shape Detective (Attributes):** A mystery shape hides behind a frosted window. Tap 1–2 clue buttons (*"How many corners?"*, *"Are all sides the same?"*) and pick the matching shape from a lineup. ✅ *Formdetektiven*: the shape says its clue itself, so there are no clue buttons.
- **Odd / Even Bridge:** Two frogs must share a pile of glowing bugs fairly with zero left over. If they can, the number is **even** and the bridge glows green; if one bug is left alone, it's **odd**. ✅ *Går det op?*: the words odd and even are not used.
- **Doubles Mirror:** Hold a magic mirror next to a row of beads (`3` beads on the left → `3` mirrored on the right) to reveal `3 + 3 = 6` as a visual shortcut. ✅ *Dobbelt op*: the two wings of a ladybird.
- **Tælle op til 20 (med ti-stænger):** Brug "smørstænger"/tiere og enere til visuelt at vise, at `14` er én ti'er og fire enere – og at `12` og `21` ikke er det samme. ✅ *Tiere og enere*: the numbers from 11 to 20, so `12` and `21` are not compared.
- **Opposite Elevator:** A character is on the "Hot" floor, "Big" floor, or "Fast" floor. Pull the lever to send them to the exact opposite word (e.g., *cold, small, slow*). ✅ *Modsat*: the child picks a picture.
- **Bug Fixer (Debugging):** A pre-built short path for a character has **one wrong arrow** that causes it to bonk into a wall. Run it, see where it fails, swap just the broken card, and rerun. ✅ *Ret vejen*: the arrows are signs on the ground.
- **I Spy (Visual Scanning):** A busy, cozy scene (a messy bedroom or forest clearing) asks the kid to find specific quantities or attributes (*"Find 3 red things"*, *"Find something round"*). ✅ *Jeg ser noget*: a pile of things in place of a scene.
- **Venn Diagram Picnic:** Two overlapping hoops represent two rules (e.g., *Red* and *Round*). Place a red square on the left, a blue ball on the right, and a **red ball** right in the overlapping middle. ✅ *To ringe*
- **Gear Train Builder:** A turning motor gear sits on the left and a spinning windmill flag on the right. Drag missing small and large gears into the pegboard gaps so they interlock and spin the flag. ✅ *Tandhjul*: there is no flag. The whole row turns.
- **Function Machine (Input → Output):** Drop a number or shape into a hopper (`in: 2`), watch gears clunk, and see what pops out (`out: 4`). Guess the hidden rule (`+2`, `x2`, or `color swap`). ✅ *Talmaskinen*: numbers only.
- **Ugedage-toget:** Syv togvogne med *mandag* til *søndag* er blevet blandet sammen. Koble dem i den rigtige rækkefølge, og sæt små klistermærker på (f.eks. *lørdagsslik*, *børnehave/skole*). ✅ *Ugedagstoget*: the first wagon is given, and each day has a picture. There are no stickers to add.
- **Shadow Length Sundial:** Move the sun across the sky from dawn to dusk and watch a tree's shadow stretch, shrink, and flip sides. Match a target shadow angle. ✅ *Solens skygge*: the shadow must fall on a dog.
- **Sticker Scene Builder:** Open-ended sandbox with reusable stickers, backgrounds, and a stamp tool—great as a cool-down card at the end of a session. ✅ *Klisterbilledet*: every sticker can be used many times. The picture is not saved.
- **Packing for the Trip:** A suitcase checklist for a beach weekend, camping trip, or grandma's visit. Pack essentials and spot silly extras (like a toaster). ✅ *Pak kufferten*
- **Grocery List Match:** A picture list shows `2 apples, 1 milk, 3 bananas`. Fill the cart without grabbing extra items on the endcaps. ✅ *Huskesedlen*
- **Beat Kitchen:** A 4-beat looping drum machine with cute kitchen sounds (pot lid, whisk, spoon, clap). Tap squares to build a rhythm and copy a simple 1-bar pattern shown by a chef. ✅ *Køkkenrytmer*: pot, spoon and clap. The rhythm plays once at a time.
- **Estimation Jar:** A jar flashes filled with either `3`, `10`, or `25` bouncy balls for two seconds. Pick the closest bucket (*a few / some / lots*) before pouring them out to count together. ✅ *Hvor mange?*: 3, 10 and 18 balls, and the jar stays a moment.
- **Skip-Count Hopscotch:** Chalk squares on a playground skip by `2s`, `5s`, or `10s` (`2, 4, __, 8, 10`). Hop along the painted numbers and tap the missing chalk mark. ✅ *Hop i takt*
- **Build-a-Book (Cloze Stories):** A tiny 3-sentence picture book has one blank word per page. Pick from 3 illustrated word chips to finish the sentence and hear the page read back with your choice. ✅ *Billedbogen*
- **Sentence Scramble:** Four illustrated word cards sit jumbled below a picture (`reads`, `The`, `a book`, `girl`). Tap or drag them into left-to-right order and hear the sentence spoken. ✅ *Sæt sætningen*: three picture cards, tapped into order.
- **Sound Memory Pairs:** Classic flip-card matching, but instead of matching two identical pictures, one card plays a word or animal sound and the other shows the matching image or letter. ✅ *Hør og find*
- **Preposition Hide-and-Seek:** A mischievous mouse hides *under* the chair, *behind* the lamp, *between* the books, or *on top of* the box. A voice reads the positional word and the kid taps where to look. ✅ *Hvor er musen?* and *Imellem*
- **Whispering Word Search:** A tiny `4x4` or `5x5` grid hides just 2–3 short, horizontal/vertical words with picture hints on the side. Highlight letters in a row to circle the word. ✅ *Find ordene*: the finger is pulled from the first letter to the last.
- **Looping Dance Party:** Like Arrow Bot, but introduces a `Repeat x3` bracket card so kids discover they can shorten a sequence instead of placing three identical steps. ✅ *Gentag*: the whole short program repeats until the robot arrives.
- **If-Then Sorter:** A conveyor belt sends colored packages past a diverter gate. Set a simple rule (*"If blue, send left; else send right"*) and watch the machine sort automatically. ✅ *Hvis så*
- **Pathway Bridge Builder:** A ravine has gaps of different widths. Pick plank lengths (`1`, `2`, `3`) and lay them end-to-end to span the chasm safely. ✅ *Broen*
- **Boolean Filter Belt:** Two gates sit in series on a factory line (`Small` → `Yellow`). Predict which toys make it to the packing crate at the end. ✅ *Portene*
- **Nonogram Mini (Picross Lite):** A `5x5` grid shows row/column counts at the edges. Fill squares logically to uncover a simple icon (heart, cup, anchor). ✅ *Pusle-prik*: each edge shows how many squares belong in that line.
- **Order-of-Operations Sandwich:** Build a burger from a recipe card where **order matters** (e.g., *toast bun → spread jam → add cheese → slice* vs. *flipping* a step that ruins the stack). ✅ *Opskriften*
- **Seed-to-Sprout Greenhouse:** Water, sunlight, and soil gauges sit next to a pot. Keep all three in the happy zone over a few days so the plant grows without wilting or drowning. ✅ *Drivhuset*: the plant does not die.
- **Camouflage Spotter:** A stick insect, leaf frog, or snow hare blends into bark, leaves, or snow. Tap to reveal it and learn *why* that coloration helps. ✅ *Gemt i naturen*
- **Solar System Builder:** Drag planets into orbit rings in order from the sun, adjusting relative size/temperature cues without overwhelming tables. ✅ *Planeterne*: the sun and the first planets, dragged into order.
- **Origami Fold Steps:** 3-step animated paper folds (square → triangle → boat/hat). Tap through each fold to watch the crease lines snap into place. ✅ *Fold papiret*
- **Calm-Down Bubble Breather:** Inhale as a bubble expands for 3–4 seconds, hold briefly, and pop/exhale as it shrinks—useful between high-energy mini-games. ✅ *Træk vejret*


## Built from the latest idea list

- Larger colour mixing cauldron. ✅ *Farvegryden*
- Mix colours to match a shown colour. ✅ *Samme farve*
- Larger labyrinth; drag from the middle of a path to cut the trail back. ✅ *Den store labyrint*
- A 4x4 sudoku game. ✅ *Talsudoku* with numbers. *Frugtsudoku* already had a 4 × 4 picture grid.
- Lightbot-like robot programming, with a programming category. ✅ *Robotten koder* under *Kodning*
- Direct robot control. ✅ *Kør robotten*
- Five differences. ✅ *Fem forskelle*
- Hear a letter and find it in a grid, with ordinary fonts. ✅ *Find bogstavet*. Fonts: Fredoka (round), Patrick Hand (handwritten), Playfair Display (serifs), Special Elite (typewriter). Display fonts such as Lobster and Bangers are left out on purpose.
- Memory with a 10-second look and a circular countdown. ✅ *Kig først*. The child may also tap when ready.
- Something like a bead board. ✅ *Pixelbilleder*: copy a picture onto squared paper.

### Musik & Lyd (Piano Kids-inspireret)
- **Melodi-følgeren** ✅ *Melodi-følgeren*
- **Instrument-orkester** ✅ *Orkestret*
- **Tonehøjde-klaver** ✅ *Ram tonen*
- **Lyd-kufferten** ✅ *Lydkufferten*: generated sounds, then the Danish word. *Får* is not in the set.
- **Rytme-efterligning på tangenter** ✅ *Gentag melodien*
- **Støj vs. Musik** ✅ *Støj eller musik?*

### Orange Studios-inspirerede spilidéer
- **Multi-instrument sandkasse** ✅ *Mange instrumenter*: piano, xylophone, bells, guitar, flute, trumpet, violin and drum. Harp and saxophone are not separate voices.
- **Følg-karakteren sange** ✅ *Melodi-følgeren*
- **Lyd-leksikon** ✅ *Lydbilleder*
- **Flag & Lande-lyd** ✅ *Flag*: name and greeting. No extra fact.
- **Stille / Højt & Hurtigt / Langsomt** ✅ *Højt og hurtigt*: two buttons, not a slider.
- **Tematisk malebog** ✅ *Malebogen*
- **Fri tegnetavle** ✅ *Tryllebrættet*
- **Farvelæg efter tal/bogstaver** ✅ *Mal efter tal* and *Mal efter bogstav*
- **Pixel-art** ✅ *Pixelbilleder*
- **Påklædning** ✅ *Klæd på*: listen, then colour the clothes.
- **Stav ordet** ✅ *Stav ordet*: letter names, not recorded phonemes.
- **Find ordet** ✅ *Find ordene*
- **Skriv bogstavet** ✅ *Skriv bogstaver* already traced letters.
- **Manglende bogstav** ✅ *Hvilket bogstav?*
- **Billede-til-billede vendespil** ✅ *Vendespil*
- **Lyd-til-billede match** ✅ *Hør og find*
- **Tal-til-mængde match** ✅ *Tal og mængde*
- **Skygge-match** ✅ *Find skyggen*
- **Skruerne løs** ✅ *Skruerne løs*
- **Boble-pop med mål** ✅ *Boblerne*: the bubbles wait; they do not fly away.
- **Parkér bilen** ✅ *Trafikprop*
- **Frugt-snitter** ✅ *Kun frugt!*: tap, with no timer.