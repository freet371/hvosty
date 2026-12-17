**语言：** [Русский](README.md) · [English](README.en.md) · [Español](README.es.md) · [Português (BR)](README.pt-BR.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Türkçe](README.tr.md) · **简体中文** · [日本語](README.ja.md)

# Hvosty（尾巴）

一款 Windows 后台程序，提醒那些做到一半被放下的事：下载了却从未打开过的文件。它安静地监视“下载”文件夹，每天一次（默认 18:00）弹出待处理清单。对每个文件可以：

- **打开** — 启动文件并从清单中移除；
- **回收站** — 移入回收站（可恢复，无需确认）；
- **明天** — 推迟到下一次回顾；
- **忽略** — 以后再也不提醒这个文件。

原则：宁可漏掉一个真正的尾巴，也不显示多余的内容。
所有数据只保存在这台电脑上（`%LOCALAPPDATA%\Hvosty`），不会发送到任何地方。
界面支持 10 种语言，并自动跟随 Windows 显示语言。

## 如何判定“尾巴”

- 文件下载已超过 24 小时，且此后大小未变；
- 下载之后从未打开或修改过（NTFS LastAccess）；
- 不算尾巴：未完成的下载（`.crdownload`、`.part`、`Unconfirmed *`）、空文件、
  快捷方式、隐藏和系统文件、OneDrive 云占位文件；
- 如果磁盘卷不更新访问时间——程序不会猜测，什么也不显示。

## 构建

需要 .NET 10 SDK。

```
dotnet test
dotnet publish src/Hvosty/Hvosty.csproj -c Release -o publish
```

成品：`publish/Hvosty.exe`（单文件，无需安装）——也可从
[发布页](https://github.com/freet371/hvosty/releases) 下载（v0.2.0 及更新）。

## 运行

```
Hvosty.exe                    — 后台运行，托盘图标
Hvosty.exe --review           — 立即显示回顾
Hvosty.exe --settings <路径>  — 使用其他设置文件
```

设置：`%LOCALAPPDATA%\Hvosty\settings.json`（回顾时间、年龄阈值）。
自动启动可在托盘图标菜单中勾选。
界面语言：默认 `"Language": "auto"`（跟随 Windows 显示语言）；
可显式指定：ru、en、es、pt-BR、fr、de、it、tr、zh-CN、ja。
语言可直接在托盘图标菜单 → **语言** 中切换（即时生效，无需重启）。

## 在测试文件夹进行 E2E 检查

```
powershell -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

脚本会输出带 `--settings` 的现成命令、隔离的状态目录
（`%LOCALAPPDATA%\Hvosty-test`）以及预期清单。
