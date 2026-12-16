namespace Hvosty;

/// <summary>Наблюдение сканера за файлом в момент прохода.</summary>
public sealed record Observation(long Size, DateTime AccessUtc, DateTime WriteUtc);

/// <summary>Кандидат в «хвосты» — запись состояния + снимок + причина.</summary>
public sealed record TailCandidate(FileRecord Record, FileSnapshot Snapshot, string Reason);

public sealed record ScanResult(List<TailCandidate> Tails, int TotalFiles);

/// <summary>
/// Чистая логика обновления записи по наблюдению. Отделена от IO,
/// чтобы покрываться unit-тестами без файловой системы.
/// </summary>
public static class ScannerLogic
{
    public static FileRecord CreateRecord(string path, Observation observation, DateTime nowUtc)
    {
        // базовая линия = максимум из «сейчас» и штампов файла: антивирус мог коснуться
        // файла сразу после скачивания, это не должно считаться «открыли»
        return new FileRecord
        {
            Path = path,
            Size = observation.Size,
            FirstSeenUtc = nowUtc,
            BaselineAccessUtc = Max(nowUtc, observation.AccessUtc),
            BaselineWriteUtc = Max(nowUtc, observation.WriteUtc),
            SizeStableSinceUtc = nowUtc,
        };
    }

    /// <summary>Обновляет запись по свежему наблюдению; ставит WasOpened, если файл трогали.</summary>
    public static void ApplyObservation(FileRecord record, Observation observation, DateTime nowUtc, TimeSpan tolerance)
    {
        if (record.Size != observation.Size)
        {
            // файл дописывался: загрузка ещё идёт или файл изменяли
            record.Size = observation.Size;
            record.SizeStableSinceUtc = nowUtc;
            record.BaselineWriteUtc = Max(record.BaselineWriteUtc, observation.WriteUtc);
            record.BaselineAccessUtc = Max(record.BaselineAccessUtc, observation.AccessUtc);
            return;
        }

        if (observation.WriteUtc > record.BaselineWriteUtc + tolerance)
        {
            record.BaselineWriteUtc = observation.WriteUtc;
            record.BaselineAccessUtc = Max(record.BaselineAccessUtc, observation.AccessUtc);
            record.SizeStableSinceUtc = nowUtc;
            record.WasOpened = true;
            return;
        }

        if (observation.AccessUtc > record.BaselineAccessUtc + tolerance)
        {
            record.BaselineAccessUtc = observation.AccessUtc;
            record.WasOpened = true;
        }
    }

    public static DateTime Max(DateTime a, DateTime b) => a >= b ? a : b;
}

/// <summary>
/// Сканер верхнего уровня папки «Загрузок»: только метаданные,
/// содержимое файлов не читаем (быстро и не трогает пользовательские файлы).
/// </summary>
public sealed class FileScanner
{
    private readonly AppSettings _settings;
    private readonly TailStore _store;

    /// <summary>Подтверждено ли, что том «Загрузок» обновляет время доступа (AccessProbe).</summary>
    public bool AccessTrackingReliable { get; set; } = true;

    public FileScanner(AppSettings settings, TailStore store)
    {
        _settings = settings;
        _store = store;
    }

    /// <summary>Папка загрузок перечитывается при каждом проходе — её могут перенести.</summary>
    public string DownloadsPath =>
        string.IsNullOrWhiteSpace(_settings.DownloadsPathOverride)
            ? KnownPaths.GetDownloads()
            : _settings.DownloadsPathOverride;

    public ScanResult ScanAll()
    {
        var dir = DownloadsPath;
        var now = DateTime.UtcNow;
        var options = new RuleOptions(now, _settings.MinAgeHours, _settings.SizeStableHours, AccessTrackingReliable);
        var tolerance = TimeSpan.FromMinutes(_settings.AccessToleranceMinutes);

        var tails = new List<TailCandidate>();
        var total = 0;

        if (Directory.Exists(dir))
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var path in Directory.EnumerateFiles(dir))
            {
                try
                {
                    var info = new FileInfo(path);
                    if (!info.Exists) continue;

                    total++;
                    seen.Add(info.FullName);

                    var observation = new Observation(info.Length, info.LastAccessTimeUtc, info.LastWriteTimeUtc);
                    var record = Find(info.FullName);
                    if (record is null)
                    {
                        record = ScannerLogic.CreateRecord(info.FullName, observation, now);
                        _store.State.Files.Add(record);
                    }
                    else
                    {
                        ScannerLogic.ApplyObservation(record, observation, now, tolerance);
                    }

                    var attributes = info.Attributes;
                    var snapshot = new FileSnapshot(
                        info.Name,
                        info.Length,
                        attributes.HasFlag(FileAttributes.Hidden),
                        attributes.HasFlag(FileAttributes.System),
                        attributes.HasFlag(FileAttributes.ReparsePoint),
                        IsCloudPlaceholder(attributes));

                    var decision = TailRules.Evaluate(record, snapshot, options);
                    if (decision.Kind == TailDecisionKind.IsTail)
                        tails.Add(new TailCandidate(record, snapshot, decision.Reason));
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // файл занят другим процессом или недоступен — пропускаем,
                    // это не повод считать его хвостом
                }
            }

            // файлы, которых больше нет в «Загрузках» (перенесли, удалили), забываем
            _store.State.Files.RemoveAll(f => !seen.Contains(f.Path));
        }

        _store.Save();
        return new ScanResult(tails, total);
    }

    private FileRecord? Find(string fullPath) =>
        _store.State.Files.FirstOrDefault(f => string.Equals(f.Path, fullPath, StringComparison.OrdinalIgnoreCase));

    // плейсхолдеры облачных синхронизаций (OneDrive и т.п.): не трогаем и не показываем
    private static bool IsCloudPlaceholder(FileAttributes attributes)
    {
        const FileAttributes RecallOnOpen = (FileAttributes)0x40000;
        const FileAttributes RecallOnDataAccess = (FileAttributes)0x400000;
        return (attributes & (RecallOnOpen | RecallOnDataAccess | FileAttributes.Offline)) != 0;
    }
}
