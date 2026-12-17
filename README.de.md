**Sprachen:** [Русский](README.md) · [English](README.en.md) · [Español](README.es.md) · [Português (BR)](README.pt-BR.md) · [Français](README.fr.md) · **Deutsch** · [Italiano](README.it.md) · [Türkçe](README.tr.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md)

# Hvosty

Ein Windows-Hintergrundprogramm, das an halbfertige Dinge erinnert: Dateien, die heruntergeladen, aber nie geöffnet wurden. Es überwacht still den Ordner „Downloads“ und zeigt einmal täglich (standardmäßig 18:00) eine Übersichtsliste. Pro Datei:

- **Öffnen** — Datei starten und aus der Liste entfernen;
- **Papierkorb** — in den Papierkorb verschieben (umkehrbar, ohne Nachfragen);
- **Morgen** — bis zur nächsten Übersicht zurückstellen;
- **Ignorieren** — diese Datei nie wieder erinnern.

Grundsatz: lieber einen echten Fall übersehen als einen falschen zeigen.
Alle Daten bleiben auf diesem Rechner (`%LOCALAPPDATA%\Hvosty`) — nichts wird übertragen.
Die Oberfläche gibt es in 10 Sprachen und richtet sich automatisch nach der Windows-Sprache.

## Wie ein Fall erkannt wird

- die Datei wurde vor mehr als 24 Stunden heruntergeladen und die Größe hat sich seitdem nicht geändert;
- nach dem Herunterladen wurde sie nie geöffnet oder geändert (NTFS LastAccess);
- kein Fall: unvollständige Downloads (`.crdownload`, `.part`, `Unconfirmed *`), leere Dateien,
  Verknüpfungen, versteckte und Systemdateien, OneDrive-Platzhalter;
- wenn das Volume die Zugriffszeiten nicht aktualisiert — das Programm rät nicht und zeigt nichts.

## Build

.NET 10 SDK erforderlich.

```
dotnet test
dotnet publish src/Hvosty/Hvosty.csproj -c Release -o publish
```

Fertige Datei: `publish/Hvosty.exe` (eine Datei, keine Installation) — oder laden Sie sie
von der [Releases-Seite](https://github.com/freet371/hvosty/releases) (v0.2.0 oder neuer).

## Start

```
Hvosty.exe                    — läuft im Hintergrund, Symbol im Tray
Hvosty.exe --review           — Übersicht sofort anzeigen
Hvosty.exe --settings <Pfad>  — andere Einstellungsdatei verwenden
```

Einstellungen: `%LOCALAPPDATA%\Hvosty\settings.json` (Übersichtszeit, Altersschwellen).
Autostart ist eine Checkbox im Menü des Tray-Symbols.
Sprache der Oberfläche: `"Language": "auto"` als Standard (folgt der Windows-Sprache);
explizit setzbar: ru, en, es, pt-BR, fr, de, it, tr, zh-CN, ja.
Die Sprache kann direkt im Menü des Tray-Symbols → **Sprache** umgeschaltet werden (sofort wirksam, ohne Neustart).

## E2E-Test in einem Testordner

```
powershell -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

Das Skript gibt den fertigen Befehl mit `--settings`, einen isolierten
Zustandsordner (`%LOCALAPPDATA%\Hvosty-test`) und die erwartete Liste aus.
