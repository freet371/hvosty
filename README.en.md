**Languages:** [Русский](README.md) · **English** · [Español](README.es.md) · [Português (BR)](README.pt-BR.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Türkçe](README.tr.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md)

# Hvosty

A background Windows app that reminds you about things left half-done: files you downloaded and never opened. It quietly watches your Downloads folder and once a day (18:00 by default) shows a review list. For each file:

- **Open** — launch the file and drop it from the list;
- **Recycle** — send it to the Recycle Bin (reversible, no confirmations);
- **Tomorrow** — postpone until the next review;
- **Not a tail** — never remind about this file again.

Principle: better to miss a real tail than to show a false one.
All data stays on this computer (`%LOCALAPPDATA%\Hvosty`) — nothing is sent anywhere.
The UI is available in 10 languages and follows the Windows display language automatically.

## How a tail is detected

- the file was downloaded more than 24 hours ago and its size has not changed since;
- after downloading it was never opened or modified (NTFS LastAccess);
- not a tail: partial downloads (`.crdownload`, `.part`, `Unconfirmed *`), empty files,
  shortcuts, hidden and system files, OneDrive cloud placeholders;
- if the volume does not update access times — the app does not guess and shows nothing.

## Build

.NET 10 SDK required.

```
dotnet test
dotnet publish src/Hvosty/Hvosty.csproj -c Release -o publish
```

Ready-made binary: `publish/Hvosty.exe` (single-file, no install) — or download it
from the [releases page](https://github.com/freet371/hvosty/releases) (v0.2.0 and newer).

## Run

```
Hvosty.exe                    — runs in the background, tray icon
Hvosty.exe --review           — show the review right away
Hvosty.exe --settings <path>  — use a different settings file
```

Settings: `%LOCALAPPDATA%\Hvosty\settings.json` (review time, age thresholds).
Autostart is a checkbox in the tray icon menu.
UI language: `"Language": "auto"` by default (follows the Windows display language);
can be set explicitly: ru, en, es, pt-BR, fr, de, it, tr, zh-CN, ja.
Language can be switched directly in the tray icon menu → **Language** (changes immediately, no restart needed).

## E2E check on a test folder

```
powershell -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

The script prints a ready-to-run command with `--settings`, an isolated state
directory (`%LOCALAPPDATA%\Hvosty-test`) and the expected tail list.
