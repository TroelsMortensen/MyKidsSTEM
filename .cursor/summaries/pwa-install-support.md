# Installable / offline PWA

Date: 2027-01-01  
Related: [docs/srs.md](../../docs/srs.md) Task 13

## What changed

The published MyKidsSTEM site is now a Progressive Web App. After a parent opens it once over HTTPS, Chrome can install it on the tablet home screen, and the games can start again without Wi-Fi.

Home-screen, install, and browser-tab icons are resized from `app-icon.png`. Development (`dotnet run`) still loads from the network; offline caching is only in the Release publish.

## Why

The app is hosted on GitHub Pages under `/MyKidsSTEM/`. A PWA needs a manifest, 192 and 512 icons, and a service worker. The official Blazor worker checks file hashes, so the Pages workflow now rewrites `<base href>` and the worker `base` **before** `dotnet publish`. Changing `index.html` after publish would make the worker fail to install.

The published worker also caches `.woff2` fonts, which this app uses.

## Touched surface

- [BlazorUI/BlazorUI.csproj](../../BlazorUI/BlazorUI.csproj) — `ServiceWorkerAssetsManifest` and published service worker
- [BlazorUI/wwwroot/index.html](../../BlazorUI/wwwroot/index.html) — manifest, Apple icons, service worker registration
- [BlazorUI/wwwroot/manifest.webmanifest](../../BlazorUI/wwwroot/manifest.webmanifest)
- [BlazorUI/wwwroot/service-worker.js](../../BlazorUI/wwwroot/service-worker.js) — development no-op worker
- [BlazorUI/wwwroot/service-worker.published.js](../../BlazorUI/wwwroot/service-worker.published.js) — production cache-first worker
- Icons in `BlazorUI/wwwroot/`: `favicon.png`, `icon-192.png`, `icon-512.png`, `icon-512-maskable.png`
- [.github/workflows/deploy-pages.yml](../../.github/workflows/deploy-pages.yml) — base path before publish
- Docs: [docs/srs.md](../../docs/srs.md), [docs/architecture.md](../../docs/architecture.md), [README.md](../../README.md), [docs/todo.md](../../docs/todo.md)

```mermaid
flowchart TD
  parent[Parent opens HTTPS URL]
  manifest[manifest.webmanifest]
  sw[Published service worker]
  cache[offline-cache]
  home[Home screen PWA]
  parent --> manifest
  parent --> sw
  sw --> cache
  manifest --> home
  cache --> home
```

## How to verify

1. `dotnet publish BlazorUI/BlazorUI.csproj -c Release` and serve `publish/wwwroot`. Confirm `service-worker.js` is the published worker and `service-worker-assets.js` exists.
2. In the browser: Manifest loads, the service worker activates, and a reload still works with the network offline.
3. After the next Pages deploy: open `https://troelsmortensen.github.io/MyKidsSTEM/manifest.webmanifest`, then install from Chrome on the tablet.

Local Release publish was checked: the worker activated, 61 assets were cached (including `.woff2`, the manifest, and icons), home / a game / the sticker book loaded offline, and a `/MyKidsSTEM/` subpath publish registered the worker under that folder and reloaded a game address.

## Follow-ups

- Install and try offline on the real Android tablet (SRS Task 13).
- Live GitHub Pages was not checked here; that needs a deploy.
- A new published version is used after the installed app is fully closed.
