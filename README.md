# Reaction Bench

![Reaction Bench](images/banner.png)

A virtual chemistry lab for the qualitative tests of carbohydrates and proteins. Made by Abdelrhman Walid Ali.

Version 2.3.2. Runs offline in its own app window (Microsoft Edge, or Chrome as fallback). No data is collected.

## Screenshots

![The lab bench](images/bench.png)

![The menu](images/menu.png)

App icon:

<img src="images/icon.png" width="96" alt="Reaction Bench icon">

Installer artwork (welcome banner and header image used by the setup wizard):

![Installer artwork](images/installer-artwork.png)

## Install (Windows 10/11)
1. Run `ReactionBench-Setup.exe` (from the Releases page or built as below).
2. Accept the terms, pick a folder, click Install.
3. Open "Reaction Bench" from the desktop or Start menu.

The exe is unsigned, so Windows may show "Unknown publisher" once. Choose More info, then Run anyway.

## Repository layout
- `src/index.html` - the whole app in one page (three.js is embedded, so it works offline).
- `installer/launch.nsi` - small launcher that opens index.html in an Edge/Chrome app window.
- `installer/setup.nsi` - the setup wizard (welcome, terms, folder, install, finish).
- `installer/license.txt` - terms and conditions.
- `installer/icon.ico`, `welcome.bmp`, `header.bmp` - icon and wizard images.

## Build the installer
You need NSIS 3.x (https://nsis.sourceforge.io). Copy `src/index.html` next to the files in `installer/`, then:

    makensis launch.nsi
    makensis setup.nsi

This creates `Reaction Bench.exe` (the launcher) and `ReactionBench-Setup.exe`.

## Use it without installing
Open `src/index.html?app=1` in Edge or Chrome.

## Security (2.3.2)
- Strict Content-Security-Policy in the page (no network, no external scripts, no frames, no forms); the page has no text inputs and only accepts the exact launch query.
- "Reaction Bench.exe" is signed (self-signed certificate, see security/). At start and every 3 seconds it checks its own signature, the pinned certificate and the SHA-256 of index.html, and closes the app if anything changed.
- Limits: self-signed, so Windows still shows "Unknown publisher". A person with admin rights can replace the launcher itself; the self-check cannot protect against that. Not tested on a real Windows PC during the build.
- Source for the launcher and the public certificate are in security/. The private key is not included.
