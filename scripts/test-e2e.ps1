# Готовит окружение для E2E-проверки «Хвостов»: тестовую папку, настройки
# и предзаполненное состояние (чтобы старым файлам не ждать 24 часа наблюдения).
param(
    [string]$ExePath = (Join-Path $PSScriptRoot "..\publish\Hvosty.exe")
)

$ErrorActionPreference = "Stop"

$testDir = Join-Path $env:TEMP ("hvosty-e2e-" + (Get-Date -Format "yyyyMMddHHmmss"))
New-Item -ItemType Directory -Path $testDir | Out-Null

function New-TestFile {
    param([string]$Name, [int]$Bytes, [datetime]$TimeUtc)
    $path = Join-Path $testDir $Name
    [IO.File]::WriteAllBytes($path, (New-Object byte[] $Bytes))
    $item = Get-Item $path
    $item.CreationTimeUtc   = $TimeUtc
    $item.LastWriteTimeUtc  = $TimeUtc
    $item.LastAccessTimeUtc = $TimeUtc
}

function Iso { param([datetime]$Utc) $Utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'") }

$old    = (Get-Date).ToUniversalTime().AddHours(-48)
$fresh  = (Get-Date).ToUniversalTime()
$opened = (Get-Date).ToUniversalTime().AddMinutes(-30)

#                             имя                              размер  время
New-TestFile "old-real.pdf"                        1024      $old    # настоящий хвост — ДОЛЖЕН показаться
New-TestFile "archive.part1.rar"                   4096      $old    # многотомный архив — тоже хвост
New-TestFile "fresh.pdf"                            512      $fresh  # скачан только что — не показываем
New-TestFile "incomplete.zip.crdownload"           2048      $old    # незавершённая загрузка
New-TestFile "Unconfirmed 123456.crdownload"       2048      $old    # временный файл Chrome
New-TestFile "empty.txt"                              0      $old    # пустой файл
New-TestFile "shortcut.lnk"                          256      $old    # ярлык
New-TestFile "opened.zip"                           1024      $opened # открывали полчаса назад
New-TestFile "snoozed.txt"                            64      $old    # отложен на завтра (в состоянии)
New-TestFile "ignored.txt"                            64      $old    # «не хвост» (в состоянии)

# настройки для тестового запуска: указываем на тестовую папку
$settingsPath = Join-Path $testDir "hvosty-settings.json"
@{ DownloadsPathOverride = $testDir } | ConvertTo-Json | Set-Content $settingsPath -Encoding UTF8

# предзаполняем состояние в отдельном каталоге (Hvosty-test), боевые данные не трогаем
$stateDir = Join-Path $env:LOCALAPPDATA "Hvosty-test"
New-Item -ItemType Directory -Force -Path $stateDir | Out-Null

function SeedRecord {
    param([string]$Name, [long]$Size, [datetime]$TimeUtc)
    @{
        Path              = (Join-Path $testDir $Name)
        Size              = $Size
        FirstSeenUtc      = Iso $TimeUtc.AddHours(-4)
        BaselineAccessUtc = Iso $TimeUtc
        BaselineWriteUtc  = Iso $TimeUtc
        SizeStableSinceUtc = Iso $TimeUtc
        WasOpened         = $false
    }
}

$state = [ordered]@{
    Files = @(
        (SeedRecord "old-real.pdf"      1024 $old),
        (SeedRecord "archive.part1.rar" 4096 $old),
        (SeedRecord "opened.zip"        1024 $old),
        (SeedRecord "snoozed.txt"         64 $old),
        (SeedRecord "ignored.txt"         64 $old)
    )
}
$state.Files[3].SnoozeUntilUtc = Iso ((Get-Date).ToUniversalTime().AddHours(20))
$state.Files[4].Ignored = $true
$state | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $stateDir "state.json") -Encoding UTF8

Write-Host ""
Write-Host "E2E-окружение готово:"
Write-Host "  тестовая папка:     $testDir"
Write-Host "  настройки:          $settingsPath"
Write-Host "  ожидается в списке: old-real.pdf, archive.part1.rar"
Write-Host ""
Write-Host "Запуск проверки:"
Write-Host "  & `"$ExePath`" --review --settings `"$settingsPath`""
