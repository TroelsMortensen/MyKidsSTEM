# MyKidsSTEM — Testing guide

How to check the app by hand, and what to look for. Start with the quick check. Use the rest before a release, or for the parts you changed.

| Situation | Do |
|-----------|----|
| Any small change | [Quick check](#2-quick-check) |
| Changed or added a game | [Every game](#3-every-game) and that game's row in [Game by game](#4-game-by-game) |
| Changed sound, dragging, progress or layout | The matching part of [Shared features](#5-shared-features) |
| Before publishing | Everything, on the real tablet, then [After publishing](#6-after-publishing) |

## 1. Setup

**On this computer**

```powershell
dotnet run --project BlazorUI
```

Open <http://localhost:5285>.

**On the tablet, over your home Wi-Fi**

```powershell
dotnet run --project BlazorUI --no-launch-profile --urls http://0.0.0.0:5285
```

1. Find the computer's IPv4 address with `ipconfig`.
2. On the tablet, open `http://<that address>:5285` in Chrome. Both devices must be on the same network.
3. If it does not load, allow `dotnet` through Windows Firewall for private networks.

**Danish voice on Android:** the app uses the tablet's own voice. If it is silent or sounds foreign, open the Android settings, search for "text-to-speech", and install Danish voice data for the speech engine.

**Start fresh:** in Chrome on the computer, press F12, open the Console, and run the line below. On the tablet, clear the site's data in Chrome's site settings instead.

```js
localStorage.removeItem('mykidsstem.progress.v1'); location.reload();
```

## 2. Quick check

About five minutes, with sound on:

- [ ] `dotnet build` finishes with 0 warnings and 0 errors.
- [ ] The home page shows six subjects and 104 tiles.
- [ ] *Tæl med*: you hear a Danish question, and the right answer gives confetti and the next round.
- [ ] *Tal på plads*: a number can be dragged into place with a finger.
- [ ] *Byg plus*: drag one brick, then **immediately** tap ✓. The tap must register.
- [ ] Finish one game: a sticker appears, and 🏠 leads home, where the tile has a gold star.
- [ ] Reload: the star is still there.

## 3. Every game

Play the game to the end, then again while making mistakes on purpose.

**Playing it right**
- [ ] The instruction is spoken at the start and makes sense in Danish.
- [ ] 🔊 repeats it.
- [ ] Each round fills a star at the top, and later rounds are harder.
- [ ] The last round ends with a sticker, 🔄 and 🏠. 🔄 starts from round one.

**Playing it wrong**
- [ ] A wrong answer wobbles and nothing is lost.
- [ ] After two misses the hint appears and actually helps.
- [ ] The hint is gone in the next round.
- [ ] The right answer still works after many wrong ones.
- [ ] When the answer is a number, there are ten to choose from, and each is easy to hit.

**Playing it like a four-year-old**
- [ ] Tap quickly and repeatedly on the right answer: only one round is completed.
- [ ] Tap with several fingers or a whole palm: nothing gets stuck.
- [ ] Tap during the confetti: nothing happens.
- [ ] Go home in the middle of a sentence or a melody: the sound stops.

**Layout**
- [ ] With the tablet on its side, everything is visible without scrolling.
- [ ] With the tablet upright, the game is covered by *Vend din tablet!*, and 🏠 still works. Turning it back continues the same round.

Some games have no wrong answers, so the hint checks do not apply: *Vendespil*, the swap games, the free-play tiles, *Xylofon*, *Skriv bogstaver*, *Labyrint*, *Slå takten*, *Tegn selv*, *Klisterbilledet* and *Lav en sang*. *Vandrøret*, *Trafikprop*, *Drej brikkerne* and *Solens skygge* have no wrong moves either, but show a hint after a number of moves. See below.

## 4. Game by game

### Math

| Game | Check in particular |
|------|---------------------|
| Talfliser | Font changes on every tap. Each heard tile gets a star. Round 2 shows 11–20. |
| Tæl med | Tapping things counts 1, 2, 3… in any order, and never the same thing twice. |
| Lyt efter tallet | The number repeats until answered. All fonts are readable, especially 1, 6, 7 and 9. |
| Fodr monsteret | Feed by dragging and by tapping. Tapping the box takes one treat back. Too many treats wobbles. The hint shows how many are needed. |
| Tal på plads | The first number is already placed. A number dropped outside the slots returns to the tray. |
| Byt tallene | Swap by dragging, and by tapping one and then the other. Cards in the right place turn green after a few swaps. |
| Hvem er størst? | Exactly one of the six rounds is a tie where `=` is right. The hint shows the numbers. |
| Byg plus / Byg minus | Tapping the built tower removes a brick. The hint outlines the right height. For minus, it also fades the bricks taken away. |
| Hvad mangler? / Hvad forsvandt? | The green tower is in the middle, and the finished sum is correct when read aloud. |
| Terninger | The dots are easy to count, and with two dice the answer is the total. |
| Kænguruhop | The kangaroo hops one stone at a time and lands on the tapped number. Rounds 4 and 5 go backward, and the arrows point left. |
| Del lige | Treats can be moved between plates and back to the tray. ✓ works only when the tray is empty. An unfair split wobbles and keeps the treats where they are. |
| Tiervenner | Eggs plus the answer make ten. The hint numbers the empty places. |
| Butikken | Pay by dragging and by tapping. Tapping the counter takes the last coin back. Different coins adding up to the price are accepted. The hint shows how much has been paid. |
| Prik til prik | Works by tapping and by pulling one long line. Only a touch on a later number counts as a miss, not a finger passing over it. |
| Vippen | The seesaw tilts towards the heavier side. When it is too heavy, tapping the weights takes the last one off. |
| Den hemmelige kasse | The balls fall slowly enough to count along. The answers can be tapped only when all of them have fallen. |
| Hvor lang er den? | The blocks end exactly where the thing ends. Tapping the row takes the last block back. |
| Del pizzaen | The unfair pizzas are clearly unfair. |
| Hvad er klokken? | Each number on the clock is easy to hit. A wrong tap moves the hand there, and then back to twelve. |
| Tiere og enere | The tenth cube turns the ten into a stick, and the total stays the same. Tapping the sticks or the cubes takes one back. 13 as thirteen cubes is accepted. |
| Går det op? | After an answer or a hint the strawberries lie on the plates, and one is left over when it does not work out. |
| Dobbelt op | The dots on the wing are easy to count. The hint shows the other wing. |
| Huskesedlen | Too many of a thing wobbles. Tapping a thing in the basket puts it back. The hint marks what is still missing. |

### Letters

| Game | Check in particular |
|------|---------------------|
| Bogstavfliser | All 29 letters are there, including Æ, Ø and Å. Each tile shows both cases, like `A a`, in the same font. Letter names sound right, and font and colour change on every tap. |
| Lyt efter bogstavet | Letters that sound alike (B/P/D, M/N) can be told apart on **your** tablet's voice. |
| Første bogstav | The picture clearly shows the spoken word. Tapping it repeats the word. |
| Store og små | Pairs work by dragging and by tapping. |
| Bogstavtoget | The train drives off when the letters are in place. |
| Byt bogstaverne | As *Byt tallene*. Try a round that includes Æ, Ø and Å. |
| Skriv bogstaver | The sun follows the finger. Straying stops it, and lifting the finger keeps what is done. The strokes run the way letters are taught in Danish schools. |
| Rim | The right pair really rhymes **when your tablet says it**, and the others do not. |
| Byg ordet | The word fits the picture. Tapping the picture repeats the word. |
| Bogstavjagt | The letter is recognisable in every font, also in lower case in rounds 4 and 5. |
| Klap ordet | The pauses between syllables sound right **on your tablet's voice** when the picture is tapped. Tapping the claps takes one back. |
| Æ, Ø eller Å? | The three letters can be told apart **on your tablet's voice**. |
| En eller et? | It is clear what each picture is called. The phrase is said when it lands. |
| Sæt ord sammen | The voice says the long word as one word. |
| Hvor er musen? | *Bag ved* and *ved siden af* are easy to tell apart. |
| Skøre sætninger | 🔊 and the large picture repeat the sentence. The three parts can be found in any order. |
| Modsat | Each picture clearly shows its word, and no other choice could also be the opposite. |
| En eller flere? | One and several can be told apart **on your tablet's voice**, such as *en and* and *ænder*. |
| Find ordet | The letters can be tapped in any order. No letter of the word is found anywhere else in the square. |
| Hvilket monster? | Big and small, glad and sad, striped and spotted are easy to tell apart. The little word *ikke* is clear in the last two rounds. |

### Shapes, logic, nature and music

| Game | Check in particular |
|------|---------------------|
| Form i hul | A shape dropped slightly beside its hole still lands. |
| Bland farver | The mixed colour is visible before a wrong mix is emptied. The same colour twice does not crash. |
| Sorter farver | Every thing clearly has the colour of one basket on **your** tablet, since emoji colours differ between systems. |
| Spejlbillede | The pattern must be mirrored, not copied. The hint marks the spots that are wrong. |
| Byg et billede | A piece dropped slightly beside its place still lands. The finished picture looks like what the voice says. |
| Puslespil | Every piece shows something that tells where it belongs. The last round has 12 pieces. |
| Perleplade | Tapping a bead with the same colour takes it off. The hint marks the pegs that are wrong. |
| Tegn selv | The line follows the finger without lagging, also in a drawing with many strokes. ↩️ removes the last stroke. |
| Hvilken brik passer? | Exactly one piece fits, and it slides into place. |
| Mal efter tal | Small places can be hit with a finger. The hint marks both a place and its paint. |
| Formdetektiven | Square and rectangle are easy to tell apart. The hint shows the shape blurred behind the curtain. |
| Drej brikkerne | A tile turns once per tap, also when tapped quickly. After many turns the tiles that are still wrong light up. |
| Klisterbilledet | A sticker lands where the finger is, and follows it until it is lifted. ↩️ removes the last one. Changing the place keeps the stickers. |
| Vendespil | A third card cannot be turned while two are showing. |
| Hvad kommer nu? | Only one answer continues the pattern. |
| Find skyggen | The shadow has a recognisable outline on **your** tablet, since emoji are drawn differently on each system. |
| Hjælp robotten | Driving into a cactus or off the board resets the robot but keeps the plan. Tapping an arrow in the plan removes it. |
| Labyrint | The mouse follows the finger, never through a hedge. Going back rolls up the trail. After lifting the finger four times without arriving, dots show the way. |
| Hvem passer ikke? | Only one thing can be the odd one out, and the reason given is true. |
| Lille til stor | The sizes are easy to tell apart, also in the last round. |
| Hvad er væk? | Nothing is hidden until 👀 is tapped. The vanished thing is among the choices, and the other choices were never on the table. |
| Frugtsudoku | The fruits are easy to tell apart. The hint marks both a place and the fruit that belongs there. |
| Find forskellen | A difference can be tapped in either picture. |
| Vandrøret | A pipe turns once per tap, also when tapped quickly. |
| Trafikprop | A car follows the finger, never through another car, and settles in a square. A tap also works. The hint comes after eight moves. |
| Skattekortet | The voice says the letter and the number clearly in rounds 4 and 5. |
| Jeg ser noget | Every thing clearly fits or does not fit, also the red and the yellow things on **your** tablet. |
| To ringe | The middle is big enough to hit. The hint marks both a shape and where it belongs. |
| Ret vejen | The squirrel stops where the way breaks and goes back to the start. The turned signs are kept. The hint marks the sign that is wrong. |
| Talmaskinen | Both examples follow the same rule. The hint shows the rule on the machines. |
| Tandhjul | The spare gears are drawn in the same size as the gap. The teeth fit into each other when the row turns. |
| Hvor bor dyret? | The spoken sentence matches the animal and the place. |
| Flyder det? | The thing floats or sinks as the answer says. |
| Se det vokse | The stages are recognisable, and the first one is already placed. |
| Vejret | Rain, snow and sun look different at a glance, and only one choice fits. |
| Dag eller nat? / Magneten | The spoken sentence matches the picture and the place it was dropped. |
| Hvem spiser hvad? | No food fits two of the animals. |
| Min krop | Small places such as the nose and the knee are easy to hit. A wrong tap says what was tapped. |
| Sorter skrald | The bins match what your child knows from home, since sorting differs a little between municipalities. |
| Årstiderne | The spoken sentence matches the picture and the season. |
| Hvem gik her? | The tracks are easy to tell apart. |
| Hvordan har de det? | The faces are clear on **your** tablet, since emoji are drawn differently on each system. |
| Over vejen | Tapping while a car comes only wobbles. It stays green until the child has crossed. |
| Solens skygge | The sun follows the finger, and the shadow falls on the other side. It is long when the sun is low. After three tries a faint sun shows the place. |
| Pak kufferten | It is clear what each thing is. Nothing silly could be useful on the trip. |
| Ugedagstoget | A wrong day is named. The third train goes on from Sunday to Monday. |
| Dyrekoret | Taps are ignored while the animals sing. A mistake replays the melody. 🎵 replays it too. |
| Xylofon | Notes sound at once when touched. ⭐ and 🔔 each lead through a whole song, and wrong notes do no harm. |
| Slå takten | The drum sounds the moment it is touched. A hit on the beat fills a note; hitting off the beat costs nothing. **Check on the tablet**, since sound delay varies, and Bluetooth speakers add a lot. |
| Høj eller lav? | The low tone is loud enough on the tablet's own speaker. The two tones are easy to tell apart, also in the last round. |
| Hvilket instrument? | The sounds are generated, not recorded. Check that you can recognise all five yourself before your child tries. |
| Lav en sang | The notes play in an even rhythm. ✓ becomes active once the song has been played to the end. |
| Bank, bank! | The door shakes once per knock, and the knocks are easy to count in the last round. |
| Hurtig eller langsom? | The two speeds are easy to tell apart, also in the last round. The feet move the same way for both. |
| Op eller ned? | The direction can be heard, also with only two notes. The hint shows the notes as steps. |
| Lydvendespil | Only one present sounds at a time. |
| Køkkenrytmer | The cook plays the rhythm after the instruction, and again when tapped. Pot, spoon and clap sound different. The hint marks the places that are wrong. |

*Høj eller lav?*, *Hvilket instrument?*, *Hurtig eller langsom?*, *Lav en sang*, *Op eller ned?* and *Lydvendespil* need sound. With sound off, they show a button that turns it on, also when you turn sound off in the middle of a round.

## 5. Shared features

### Sound
- [ ] 🔔 turns all sound off and 🔇 turns it on again. The choice survives a reload.
- [ ] With sound off, the instruction appears as text at the top of the game.
- [ ] Open a game address directly: it is silent until the first touch, then the instruction is spoken. Browsers require this.
- [ ] Lock the tablet during a game and unlock it: sound works again.

### Dragging
- [ ] The dragged item follows the finger and the page does not scroll with it.
- [ ] A tap directly after a drag always registers, on any button.
- [ ] Tapping an item and then its target works everywhere dragging does.
- [ ] On a computer, both the mouse and the keyboard (Tab and Enter) work.

### Progress
- [ ] A game shows one star per completion and stops at three.
- [ ] Every finished game adds one sticker until the book has 60. After that, the reward is a 🏆.
- [ ] Broken data does not stop the app: run `localStorage.setItem('mykidsstem.progress.v1', '{oops')`, then reload. The app starts from zero.

### Screens
Use the device toolbar in Chrome (F12, then Ctrl+Shift+M):

| Size | Stands for |
|------|------------|
| 1280 × 640 | Tablet on its side, with browser bars |
| 1024 × 700 | Tablet with a squarer screen, on its side |
| 800 × 1180 | Tablet upright: games ask to be turned; the home page and sticker book work |
| 390 × 760 | Phone upright: as the upright tablet. Phones on their side are too low for some games; scrolling down is fine there. |

## 6. After publishing

The published build is trimmed and runs from a sub-path, so it can fail where the local one works.

1. In the GitHub repository settings, under **Pages**, set the source to **GitHub Actions**. This is only needed once.
2. Push to `master`. The **Deploy to GitHub Pages** workflow runs by itself. It can also be started by hand from the **Actions** tab.
3. Check <https://troelsmortensen.github.io/MyKidsSTEM/>:
   - [ ] The home page loads with colours, fonts and the mascot.
   - [ ] Open a game and reload the page: the same game comes back. The browser tools show status 404 for that address, which is normal on GitHub Pages.
   - [ ] Finish a game and reload: the star is saved.
   - [ ] Speech and dragging work on the tablet.
4. If an old version appears, reload once more or clear the site's cached files.

## 7. Watching your child play

The checks above find faults. Only this one shows whether the games are any good. Sit beside your child, say as little as possible, and note:

- Which tile do they choose first, and which do they return to?
- Do they know what to do without your help?
- Do they get answers right by thinking, or by tapping everything?
- Where do they get stuck, bored or annoyed?
- Are the last rounds too hard?

One or two games per sitting is plenty. Adjust the levels at the top of each game's `.razor.cs` file.

## 8. Reporting a problem

Write down the game and round, what you did, what you expected, what happened, the device and its orientation, and whether sound was on. Red text in the browser console (F12) is worth copying too.
