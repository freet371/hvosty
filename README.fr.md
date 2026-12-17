**Langues :** [Русский](README.md) · [English](README.en.md) · [Español](README.es.md) · [Português (BR)](README.pt-BR.md) · **Français** · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Türkçe](README.tr.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md)

# Hvosty

Application Windows en arrière-plan qui rappelle les choses laissées à moitié faites : les fichiers téléchargés mais jamais ouverts. Elle surveille discrètement le dossier Téléchargements et affiche une fois par jour (18:00 par défaut) une liste à traiter. Pour chaque fichier :

- **Ouvrir** — lancer le fichier et le retirer de la liste ;
- **Corbeille** — l'envoyer à la corbeille (réversible, sans confirmation) ;
- **Demain** — reporter à la prochaine revue ;
- **Pas un retard** — ne plus jamais rappeler ce fichier.

Principe : mieux vaut manquer un vrai retard que montrer un faux.
Toutes les données restent sur cet ordinateur (`%LOCALAPPDATA%\Hvosty`) — rien n'est envoyé ailleurs.
L'interface est disponible en 10 langues et suit automatiquement la langue de Windows.

## Comment un retard est détecté

- le fichier a été téléchargé il y a plus de 24 heures et sa taille n'a pas changé depuis ;
- il n'a jamais été ouvert ni modifié après le téléchargement (NTFS LastAccess) ;
- n'est pas un retard : téléchargements incomplets (`.crdownload`, `.part`, `Unconfirmed *`),
  fichiers vides, raccourcis, fichiers cachés et système, espaces réservés OneDrive ;
- si le volume ne met pas à jour les dates d'accès — l'application ne devine pas et n'affiche rien.

## Compilation

Le SDK .NET 10 est requis.

```
dotnet test
dotnet publish src/Hvosty/Hvosty.csproj -c Release -o publish
```

Binaire prêt : `publish/Hvosty.exe` (fichier unique, sans installation) — ou téléchargez-le
depuis la [page des releases](https://github.com/freet371/hvosty/releases) (v0.2.0 et plus récent).

## Lancement

```
Hvosty.exe                    — fonctionne en arrière-plan, icône dans la zone de notification
Hvosty.exe --review           — afficher la revue immédiatement
Hvosty.exe --settings <chemin> — utiliser un autre fichier de paramètres
```

Paramètres : `%LOCALAPPDATA%\Hvosty\settings.json` (heure de la revue, seuils d'ancienneté).
Le démarrage automatique s'active par une case dans le menu de l'icône.
Langue de l'interface : `"Language": "auto"` par défaut (suit la langue de Windows) ;
peut être fixée : ru, en, es, pt-BR, fr, de, it, tr, zh-CN, ja.
La langue peut être changée directement dans le menu de l'icône → **Langue** (changement immédiat, sans redémarrage).

## Test E2E sur un dossier d'essai

```
powershell -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

Le script affiche la commande prête avec `--settings`, un dossier d'état isolé
(`%LOCALAPPDATA%\Hvosty-test`) et la liste attendue des retards.
