# MyKidsSTEM

A free learning app for a child around 4 years old. Short games in Danish speech, played in a browser on a tablet held on its side. The subjects are math, letters, shapes and colours, logic, nature and music.

Play it at <https://troelsmortensen.github.io/MyKidsSTEM/>.

## Play

- Open the address in Chrome, turn the tablet on its side, and tap a game.
- 🔊 repeats the instruction. 🔔 turns sound off.
- Finishing a game gives a star and a sticker. Progress stays in that browser only.

The app uses the tablet's own voice. If it is silent or does not sound Danish, install Danish voice data for the speech engine in the Android settings.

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

A push to `master` publishes the app to GitHub Pages. The workflow can also be started by hand from the Actions tab. Details are in [docs/architecture.md](docs/architecture.md).

## Docs

| File | What it is |
|------|------------|
| [docs/srs.md](docs/srs.md) | What the app is for, and the task list |
| [docs/architecture.md](docs/architecture.md) | How the code is organised, and how to add a game |
| [docs/GameIdeas.md](docs/GameIdeas.md) | What each game does, and ideas not built yet |
| [docs/testing.md](docs/testing.md) | How to check the app by hand |
| [docs/todo.md](docs/todo.md) | Short notes of work still to do |
| [docs/rules.md](docs/rules.md) | Short notes of rules still to apply |
