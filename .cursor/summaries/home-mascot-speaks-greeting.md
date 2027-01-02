# Home mascot speaks the greeting

Date: 2027-01-01  
Related: [docs/srs.md](../../docs/srs.md), [docs/architecture.md](../../docs/architecture.md)

## What changed

On the home page, the purple mascot is now a button. Tapping it speaks **Hej! Hvad vil du lege?** with the same Danish text-to-speech used in the games. The speech bubble still shows that sentence. Sound off, or a missing Danish voice, stays silent as elsewhere in the app.

## Why

The greeting is already on screen for a child who cannot yet read it. Making the mascot the tap target keeps the home page glyph-first and uses `AudioService.SpeakAsync`, so the voice, mute setting, and first-touch speech rules stay the same as in the games.

The shown heading and the spoken line share one `Greeting` constant, so they cannot drift apart. The mascot in the game bar is unchanged.

## Touched surface

- [BlazorUI/Pages/Home.razor](../../BlazorUI/Pages/Home.razor) — mascot wrapped in a button
- [BlazorUI/Pages/Home.razor.cs](../../BlazorUI/Pages/Home.razor.cs) — `Greeting`, `Audio`, `SayHelloAsync`
- [BlazorUI/Pages/Home.razor.css](../../BlazorUI/Pages/Home.razor.css) — button keeps the 8rem mascot height
- [docs/srs.md](../../docs/srs.md), [docs/architecture.md](../../docs/architecture.md) — home mascot tap is documented

```mermaid
flowchart LR
  tap[Tap home mascot]
  home[Home.SayHelloAsync]
  audio[AudioService.SpeakAsync]
  speech[js/audio.js Danish voice]
  tap --> home --> audio --> speech
```

## How to verify

- Open `/` and tap the purple mascot: the device says *Hej! Hvad vil du lege?*
- Tap it again: the greeting is spoken again
- Turn sound off, tap the mascot: nothing is spoken
- Open a game tile and return home: the mascot still speaks
- The mascot in a game's top bar still does nothing when tapped

## Follow-ups

- The speech bubble is not a tap target. Only the mascot speaks.
- As with the rest of the app, browsers may stay quiet until the first real touch.
