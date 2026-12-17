using System.Text.Json;

namespace Hvosty;

/// <summary>Состояние одного файла из «Загрузок», известного программе.</summary>
public sealed class FileRecord
{
    public string Path { get; set; } = "";

    public long Size { get; set; }

    /// <summary>Когда файл впервые замечен сканером (UTC).</summary>
    public DateTime FirstSeenUtc { get; set; }

    /// <summary>Базовая линия времени доступа: всё новее её (с допуском) — значит, файл открывали.</summary>
    public DateTime BaselineAccessUtc { get; set; }

    /// <summary>Базовая линия времени изменения.</summary>
    public DateTime BaselineWriteUtc { get; set; }

    /// <summary>С какого момента размер файла не менялся (UTC).</summary>
    public DateTime SizeStableSinceUtc { get; set; }

    /// <summary>«Отложить на завтра»: до какого момента не показывать.</summary>
    public DateTime? SnoozeUntilUtc { get; set; }

    /// <summary>Пользователь сказал «это не хвост» — больше не напоминать.</summary>
    public bool Ignored { get; set; }

    /// <summary>Файл открывали или изменяли после того, как мы начали за ним следить.</summary>
    public bool WasOpened { get; set; }

    public DateTime? LastShownUtc { get; set; }
}

public sealed class StoreState
{
    public List<FileRecord> Files { get; set; } = new();

    /// <summary>Дата последнего показа обзора (локальная), чтобы не показывать дважды за день.</summary>
    public DateTime? LastShownLocalDate { get; set; }

    public string? LastAccessProbeNote { get; set; }
}

/// <summary>Настройки приложения (settings.json).</summary>
public sealed class AppSettings
{
    /// <summary>Путь к settings.json, из которого загружены настройки (нужен для Save).</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string SettingsPath { get; internal set; } = AppDirs.DefaultSettingsPath;

    /// <summary>Время вечернего обзора, «ЧЧ:мм».</summary>
    public string ReviewTime { get; set; } = "18:00";

    /// <summary>Язык интерфейса: "auto" (по языку Windows) или код из L10n.Catalog ("ru", "en", ...).</summary>
    public string Language { get; set; } = "auto";

    /// <summary>Файл моложе этого возраста (часов) хвостом не считается.</summary>
    public double MinAgeHours { get; set; } = 24;

    /// <summary>Сколько часов размер должен оставаться неизменным, чтобы считать загрузку завершённой.</summary>
    public double SizeStableHours { get; set; } = 1;

    /// <summary>Допуск при сравнении времени доступа/изменения с базовой линией, минут.</summary>
    public double AccessToleranceMinutes { get; set; } = 2;

    /// <summary>Период фонового скана «Загрузок», минут.</summary>
    public int ScanIntervalMinutes { get; set; } = 10;

    /// <summary>Переопределение папки загрузок — для тестов. Состояние при этом хранится отдельно.</summary>
    public string? DownloadsPathOverride { get; set; }

    public static AppSettings Load(string? settingsPath)
    {
        settingsPath ??= AppDirs.DefaultSettingsPath;
        try
        {
            if (File.Exists(settingsPath))
            {
                var loaded = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(settingsPath));
                if (loaded is not null)
                {
                    loaded.SettingsPath = settingsPath;
                    return loaded;
                }
            }
        }
        catch
        {
            // повреждённые настройки — работаем с умолчаниями
        }

        var defaults = new AppSettings { SettingsPath = settingsPath };
        try
        {
            defaults.Save();
        }
        catch
        {
            // нет прав на запись настроек — не критично
        }

        return defaults;
    }

    public void Save()
    {
        var dir = Path.GetDirectoryName(SettingsPath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this, s_jsonOptions));
    }

    private static readonly JsonSerializerOptions s_jsonOptions = new() { WriteIndented = true };
}

/// <summary>Хранилище состояния: %LOCALAPPDATA%\Hvosty\state.json.</summary>
public sealed class TailStore
{
    private readonly string _statePath;
    private static readonly JsonSerializerOptions s_jsonOptions = new() { WriteIndented = true };

    public TailStore(string stateDir)
    {
        Directory.CreateDirectory(stateDir);
        _statePath = Path.Combine(stateDir, "state.json");
        State = Load();
    }

    public StoreState State { get; private set; }

    private StoreState Load()
    {
        try
        {
            if (File.Exists(_statePath))
            {
                var loaded = JsonSerializer.Deserialize<StoreState>(File.ReadAllText(_statePath));
                if (loaded is not null) return loaded;
            }
        }
        catch
        {
            // повреждённое состояние — начинаем с чистого
        }

        return new StoreState();
    }

    public void Save()
    {
        File.WriteAllText(_statePath, JsonSerializer.Serialize(State, s_jsonOptions));
    }
}

public static class AppDirs
{
    private static string LocalAppData => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    public static string RootDir { get; } = Path.Combine(LocalAppData, "Hvosty");

    public static string DefaultSettingsPath => Path.Combine(RootDir, "settings.json");

    /// <summary>Каталог состояния. С переопределённой папкой загрузок — отдельный, чтобы не мешать боевым данным.</summary>
    public static string StateDir(AppSettings settings) =>
        string.IsNullOrWhiteSpace(settings.DownloadsPathOverride)
            ? RootDir
            : Path.Combine(LocalAppData, "Hvosty-test");
}
