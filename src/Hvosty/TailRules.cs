namespace Hvosty;

/// <summary>Итог оценки одного файла правилами «хвост или нет».</summary>
public enum TailDecisionKind
{
    /// <summary>Показывать в вечернем списке.</summary>
    IsTail,

    /// <summary>Пропустить — кандидата показывать не нужно.</summary>
    Skip,
}

public sealed record TailDecision(TailDecisionKind Kind, string Reason);

/// <summary>Чистые (без IO) метаданные файла, снимаемые сканером.</summary>
public sealed record FileSnapshot(
    string Name,
    long Size,
    bool Hidden,
    bool System,
    bool ReparsePoint,
    bool CloudPlaceholder);

/// <summary>Настройки правил; один экземпляр на проход сканера.</summary>
public sealed record RuleOptions(
    DateTime NowUtc,
    double MinAgeHours,
    double SizeStableHours,
    bool AccessTrackingReliable);

/// <summary>
/// Правила «это хвост?». Приоритет пользователя — не показывать лишнее:
/// любое сомнение трактуется в пользу пропуска.
/// </summary>
public static class TailRules
{
    // незавершённые загрузки браузеров и менеджеров закачек
    private static readonly HashSet<string> PartialExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".crdownload", ".part", ".partial", ".download", ".opdownload",
        ".aria2", ".tmp", ".temp", ".!qb", ".bc!", ".xltd",
    };

    // ярлыки и интернет-ссылки — не то, что «скачали и забыли открыть»
    private static readonly HashSet<string> ShortcutExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".lnk", ".url", ".website",
    };

    private static readonly HashSet<string> JunkNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "desktop.ini", "thumbs.db",
    };

    public static TailDecision Evaluate(FileRecord record, FileSnapshot snapshot, RuleOptions options)
    {
        if (snapshot.Hidden || snapshot.System || snapshot.ReparsePoint || snapshot.CloudPlaceholder)
            return Skip("служебный атрибут файла");

        if (snapshot.Size <= 0)
            return Skip("пустой файл");

        var name = snapshot.Name;
        if (JunkNames.Contains(name))
            return Skip("служебный файл");

        // расширение проверяем только финальное: archive.part1.rar не мусор
        var extension = Path.GetExtension(name);
        if (PartialExtensions.Contains(extension))
            return Skip("незавершённая загрузка");

        if (ShortcutExtensions.Contains(extension))
            return Skip("ярлык или ссылка");

        if (name.StartsWith("Unconfirmed ", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith("~$", StringComparison.Ordinal) ||
            name.Contains(".~lock", StringComparison.Ordinal))
            return Skip("временный файл");

        if (record.Ignored)
            return Skip("помечен «не хвост»");

        if (record.SnoozeUntilUtc is { } snoozeUntil && snoozeUntil > options.NowUtc)
            return Skip("отложен на завтра");

        // осторожный режим: том не обновляет время доступа, «открывали» неразличимо — не гадаем
        if (!options.AccessTrackingReliable)
            return Skip("время доступа не отслеживается системой");

        if (record.WasOpened)
            return Skip("файл открывали или изменяли");

        if (options.NowUtc - record.FirstSeenUtc < TimeSpan.FromHours(options.MinAgeHours))
            return Skip("скачан недавно");

        if (options.NowUtc - record.SizeStableSinceUtc < TimeSpan.FromHours(options.SizeStableHours))
            return Skip("размер менялся недавно");

        return new TailDecision(TailDecisionKind.IsTail, "не открывали после скачивания");
    }

    private static TailDecision Skip(string reason) => new(TailDecisionKind.Skip, reason);
}
