**言語：** [Русский](README.md) · [English](README.en.md) · [Español](README.es.md) · [Português (BR)](README.pt-BR.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Türkçe](README.tr.md) · [简体中文](README.zh-CN.md) · **日本語**

# Hvosty

中途半端に放置されたことを思い出させる Windows 常駐アプリ：ダウンロードしたのに一度も開いていないファイル。ダウンロードフォルダを静かに監視し、1 日 1 回（既定は 18:00）レビュー用リストを表示します。ファイルごとに次の操作ができます。

- **開く** — ファイルを起動しリストから外す；
- **ごみ箱** — ごみ箱へ送る（元に戻せる、確認なし）；
- **明日** — 次のレビューまで延期；
- **無視** — このファイルは今後一切通知しない。

方針：本当の未処理を見逃しても、誤ったものは表示しない。
すべてのデータはこの PC の中だけ（`%LOCALAPPDATA%\Hvosty`）で、外部には送信されません。
UI は 10 言語に対応し、Windows の表示言語に自動的に従います。

## 未処理の判定方法

- ファイルのダウンロードから 24 時間以上経過し、その後サイズが変わっていない；
- ダウンロード後に一度も開かれておらず変更もされていない（NTFS LastAccess）；
- 未処理に含めないもの：未完了のダウンロード（`.crdownload`、`.part`、`Unconfirmed *`）、
  空のファイル、ショートカット、隠しファイルとシステムファイル、OneDrive のプレースホルダー；
- ボリュームがアクセス時刻を更新しない場合 — アプリは推測せず、何も表示しません。

## ビルド

.NET 10 SDK が必要です。

```
dotnet test
dotnet publish src/Hvosty/Hvosty.csproj -c Release -o publish
```

完成品：`publish/Hvosty.exe`（単一ファイル、インストール不要）— または
[リリースページ](https://github.com/freet371/hvosty/releases) からダウンロード（v0.2.0 以降）。

## 実行

```
Hvosty.exe                    — バックグラウンドで動作、トレイにアイコン
Hvosty.exe --review           — レビューをすぐ表示
Hvosty.exe --settings <パス>  — 別の設定ファイルを使用
```

設定：`%LOCALAPPDATA%\Hvosty\settings.json`（レビュー時刻、年齢のしきい値）。
自動起動はトレイアイコンのメニューからチェックで有効化します。
UI 言語：既定は `"Language": "auto"`（Windows の表示言語に従う）；
明示的に指定可能：ru、en、es、pt-BR、fr、de、it、tr、zh-CN、ja。
言語はトレイアイコンのメニュー → **言語** から直接切り替え可能（即時反映、再起動不要）。

## テストフォルダでの E2E 確認

```
powershell -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

スクリプトは `--settings` 付きの実行コマンド、隔離された状態フォルダ
（`%LOCALAPPDATA%\Hvosty-test`）、期待されるリストを出力します。
