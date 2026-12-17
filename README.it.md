**Lingue:** [Русский](README.md) · [English](README.en.md) · [Español](README.es.md) · [Português (BR)](README.pt-BR.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · **Italiano** · [Türkçe](README.tr.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md)

# Hvosty

Applicazione in background per Windows che ricorda le cose lasciate a metà: i file scaricati e mai aperti. Osserva in silenzio la cartella Download e una volta al giorno (18:00 per impostazione predefinita) mostra un elenco da sistemare. Per ogni file:

- **Apri** — avvia il file e toglilo dall'elenco;
- **Cestino** — invialo al cestino (reversibile, senza conferme);
- **Domani** — rimanda alla prossima revisione;
- **Ignora** — non ricordare più questo file.

Principio: meglio perdere un vero dimenticato che mostrarne uno falso.
Tutti i dati restano su questo computer (`%LOCALAPPDATA%\Hvosty`), nulla viene inviato fuori.
L'interfaccia è disponibile in 10 lingue e segue automaticamente la lingua di Windows.

## Come si riconosce un dimenticato

- il file è stato scaricato più di 24 ore fa e la dimensione non è cambiata da allora;
- dopo lo scaricamento non è mai stato aperto né modificato (NTFS LastAccess);
- non è un dimenticato: download incompleti (`.crdownload`, `.part`, `Unconfirmed *`),
  file vuoti, collegamenti, file nascosti e di sistema, segnaposto OneDrive;
- se il volume non aggiorna la data di accesso — l'app non indovina e non mostra nulla.

## Compilazione

Serve l'SDK di .NET 10.

```
dotnet test
dotnet publish src/Hvosty/Hvosty.csproj -c Release -o publish
```

File pronto: `publish/Hvosty.exe` (file unico, senza installazione) — oppure scaricalo
dalla [pagina delle release](https://github.com/freet371/hvosty/releases) (v0.2.0 o successiva).

## Avvio

```
Hvosty.exe                    — gira in background, icona nell'area di notifica
Hvosty.exe --review           — mostra subito la revisione
Hvosty.exe --settings <percorso> — usa un altro file di impostazioni
```

Impostazioni: `%LOCALAPPDATA%\Hvosty\settings.json` (orario della revisione, soglie di età).
L'avvio automatico si attiva dalla casella nel menu dell'icona.
Lingua dell'interfaccia: `"Language": "auto"` per impostazione predefinita (segue la lingua di Windows);
impostabile su: ru, en, es, pt-BR, fr, de, it, tr, zh-CN, ja.
La lingua può essere cambiata direttamente nel menu dell'icona → **Lingua** (cambio immediato, senza riavvio).

## Test E2E su una cartella di prova

```
powershell -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

Lo script stampa il comando pronto con `--settings`, una cartella di stato isolata
(`%LOCALAPPDATA%\Hvosty-test`) e l'elenco atteso.
