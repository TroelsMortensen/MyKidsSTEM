# MyKidsSTEM

A free learning app for a child around 4 years old. Short games in Danish speech, played in a browser on a tablet held on its side. The subjects are math, letters, shapes and colours, logic, nature, music and coding.

Play it at <https://troelsmortensen.github.io/MyKidsSTEM/>.

## Play

- Open the address in Chrome, turn the tablet on its side, and tap a game.
- The top bar shows the game's name and icon while it is open.
- 🔊 repeats the instruction. 🔔 turns sound off.
- Finishing a completable game gives a star, up to five, and upgrades that game's sticker. Progress stays in that browser only.

If speech is silent, or an English voice is reading Danish words, install the Danish voice data on the tablet. See [Danish voice](#danish-voice).

## Install on the tablet

The published app can be installed from Chrome, so it opens from the home screen without the address bar.

1. Open <https://troelsmortensen.github.io/MyKidsSTEM/> in Chrome on the tablet, while the tablet is online.
2. Open the Chrome menu and choose **Install app** or **Add to Home screen**.
3. Launch **MyKidsSTEM** from the home screen.

After that first online visit, the installed app can open without Wi-Fi. A newly published version is used the next time the app is fully closed and opened again. Stars and stickers stay in that browser's storage, including the installed app. The current save is `mykidsstem.progress.v2`; progress from the older sticker book is not carried over.

## Danish voice

The app speaks with the tablet's own speech engine. Chrome on Android uses **Speech Recognition & Synthesis from Google**. The app asks that engine for a Danish voice. It does not ship a voice of its own.

If the Danish pack is missing, Chrome often falls back to the default English voice, so the child hears English reading Danish words. Installing Danish on the tablet fixes that for every game.

### Install Danish on the tablet

1. Open the tablet's **Settings** app. Go to **System → Languages & input → Text-to-speech output**. On a Samsung tablet the path is **Settings → General management → Text-to-speech**.
   You should see **Preferred engine** set to **Speech Recognition & Synthesis from Google** (sometimes named **Google Text-to-speech**), with a gear next to it.
2. Tap the gear, then tap **Install voice data**. A list of languages appears.
3. Find **Danish (Denmark)** / **Dansk (Danmark)** and download a voice. When it is installed, the download icon becomes a trash can, or the row says installed.
4. If the preferred engine was a Samsung voice instead of Google's, go back, set **Preferred engine** to **Speech Recognition & Synthesis from Google**, then repeat steps 2–3.
5. Swipe Chrome away from Recents so it fully closes, open it again, and reload the app.

On the **Text-to-speech output** screen, **Play** reads a sample in the tablet's language. After a game opens, 🔊 should now sound Danish.

If it still sounds English, check that Google's engine is preferred, that Danish is installed, and that Chrome was fully closed after the download.

### How the app chooses a voice

`BlazorUI/wwwroot/js/audio.js` loads the voices the browser offers and keeps a Danish one (`da`, `da-DK`). It prefers a voice whose name contains `natural`, otherwise the first Danish voice. Each spoken line is marked `da-DK`, and that Danish voice is used when one is found.

Chrome can hand over an empty voice list on the first page load, then fire `voiceschanged` when the list is ready. The app already listens for that event and looks up the voices again before it speaks. The usual reason speech still sounds English is that the tablet has no Danish voice installed. When no Danish voice is available, the game shows the spoken line as text so a grown-up can read it aloud.

## Run it on this computer

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
dotnet run --project BlazorUI
```

Open <http://localhost:5285>.

To open it on the tablet over your home Wi-Fi:

```powershell
dotnet run --project BlazorUI --no-launch-profile --urls http://0.0.0.0:5285
```

Find the computer's IPv4 address with `ipconfig`, then open `http://<that address>:5285` in Chrome on the tablet. Both devices must be on the same network.

## Publish

A push to `master` publishes the app to GitHub Pages. The workflow can also be started by hand from the Actions tab. The published build is a PWA: it includes the web app manifest, icons, and the offline service worker. Details are in [docs/architecture.md](docs/architecture.md).

## Docs

| File | What it is |
|------|------------|
| [docs/srs.md](docs/srs.md) | What the app is for, and the task list |
| [docs/rules.md](docs/rules.md) | What every game must follow |
| [docs/architecture.md](docs/architecture.md) | How the code is organised, and how to add a game |
| [docs/GameIdeas.md](docs/GameIdeas.md) | What each game does, and ideas not built yet |
| [docs/todo.md](docs/todo.md) | Short notes of work still to do |
