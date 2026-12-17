using System.Globalization;

namespace Hvosty;

/// <summary>
/// Локализация интерфейса: 10 популярных языков. Язык выбирается автоматически
/// по языку интерфейса Windows либо переопределяется в settings.json ("Language": "en").
/// </summary>
public static class L10n
{
    /// <summary>Текущие строки. До явного Init — английские (безопасный дефолт).</summary>
    public static Strings T { get; private set; } = Strings.En;

    public static void Init(string? overrideLanguage) => T = Resolve(overrideLanguage);

    public static Strings Resolve(string? overrideLanguage)
    {
        var requested = (overrideLanguage ?? "").Trim().ToLowerInvariant();
        if (requested is not ("" or "auto"))
        {
            if (Catalog.TryGetValue(requested, out var exact)) return exact;
            if (requested.Length > 2 && Catalog.TryGetValue(requested[..2], out var byPrefix)) return byPrefix;
        }

        var uiLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        return Catalog.TryGetValue(uiLanguage, out var detected) ? detected : Strings.En;
    }

    /// <summary>Текст-подсказка по коду, сохранённому AccessProbe в состоянии.</summary>
    public static string ProbeText(string noteCode) => noteCode switch
    {
        "enabled" => T.ProbeEnabled,
        "disabled_ntfs" => T.ProbeDisabledNtfs,
        "system_volume" => T.ProbeSystemVolume,
        "non_system_volume" => T.ProbeNonSystemVolume,
        _ => T.ProbeUnknown,
    };

    /// <summary>Нативные названия языков для меню выбора в трее.</summary>
    public static readonly (string Code, string NativeName)[] SupportedLanguages =
    {
        ("auto", "Auto"),
        ("ru", "Русский"),
        ("en", "English"),
        ("es", "Español"),
        ("pt", "Português (BR)"),
        ("fr", "Français"),
        ("de", "Deutsch"),
        ("it", "Italiano"),
        ("tr", "Türkçe"),
        ("zh", "中文 (简体)"),
        ("ja", "日本語"),
    };

    public static string NormalizeCode(string? language)
    {
        var requested = (language ?? "").Trim().ToLowerInvariant();
        if (requested is "" or "auto") return "auto";
        if (Catalog.ContainsKey(requested)) return requested;
        if (requested.Length > 2 && Catalog.ContainsKey(requested[..2])) return requested[..2];
        return "en";
    }

    public static readonly Dictionary<string, Strings> Catalog = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ru"] = Strings.Ru,
        ["en"] = Strings.En,
        ["es"] = Strings.Es,
        ["pt"] = Strings.Pt,
        ["fr"] = Strings.Fr,
        ["de"] = Strings.De,
        ["it"] = Strings.It,
        ["tr"] = Strings.Tr,
        ["zh"] = Strings.Zh,
        ["ja"] = Strings.Ja,
    };
}

/// <summary>Набор пользовательских строк одного языка.</summary>
public sealed class Strings
{
    public required string AppName { get; init; }
    public required string MenuShow { get; init; }
    public required string MenuLanguage { get; init; }
    public required string MenuLanguageAuto { get; init; }
    public required string MenuAutostart { get; init; }
    public required string MenuExit { get; init; }
    public required string TitleReview { get; init; }
    public required string TitleReviewMissed { get; init; }
    public required string StatusTails { get; init; }
    public required string StatusReady { get; init; }
    public required string StatusNoTails { get; init; }
    public required string EmptyAllDone { get; init; }
    public required string EmptyBlocked { get; init; }
    public required string BtnOpen { get; init; }
    public required string BtnTrash { get; init; }
    public required string BtnTomorrow { get; init; }
    public required string BtnNotTail { get; init; }
    public required string SubtitleFormat { get; init; }
    public required string AgeYesterday { get; init; }
    public required Func<int, string> DaysAgo { get; init; }
    public required string UnitBytes { get; init; }
    public required string UnitKB { get; init; }
    public required string UnitMB { get; init; }
    public required string UnitGB { get; init; }
    public required string BannerTemplate { get; init; }
    public required string ProbeEnabled { get; init; }
    public required string ProbeDisabledNtfs { get; init; }
    public required string ProbeSystemVolume { get; init; }
    public required string ProbeNonSystemVolume { get; init; }
    public required string ProbeUnknown { get; init; }

    public static readonly Strings Ru = new()
    {
        AppName = "Хвосты",
        MenuShow = "Показать хвосты",
        MenuLanguage = "Язык",
        MenuLanguageAuto = "Авто (как в Windows)",
        MenuAutostart = "Автозапуск с Windows",
        MenuExit = "Выход",
        TitleReview = "Хвосты — обзор",
        TitleReviewMissed = "Хвосты — обзор (за сегодня)",
        StatusTails = "Хвостов: {0}",
        StatusReady = "Готово",
        StatusNoTails = "Хвостов нет",
        EmptyAllDone = "Все разобраны — хвостов больше нет 👌",
        EmptyBlocked = "Проверка времени доступа отключена — список скрыт.",
        BtnOpen = "Открыть",
        BtnTrash = "В корзину",
        BtnTomorrow = "Завтра",
        BtnNotTail = "Не хвост",
        SubtitleFormat = "{0} · скачан {1}",
        AgeYesterday = "вчера",
        DaysAgo = n => $"{n} {DaysWordRu(n)} назад",
        UnitBytes = "Б",
        UnitKB = "КБ",
        UnitMB = "МБ",
        UnitGB = "ГБ",
        BannerTemplate = "Windows не обновляет время доступа на этом диске ({0}) — «Хвосты» ничего не показывают, чтобы не ошибиться.",
        ProbeEnabled = "время доступа включено",
        ProbeDisabledNtfs = "время доступа отключено настройкой NTFS",
        ProbeSystemVolume = "системный том: время доступа обновляется",
        ProbeNonSystemVolume = "несистемный том: время доступа не обновляется",
        ProbeUnknown = "режим NTFS неизвестен — считаем время доступа включённым",
    };

    public static readonly Strings En = new()
    {
        AppName = "Hvosty",
        MenuShow = "Show tails",
        MenuLanguage = "Language",
        MenuLanguageAuto = "Auto (Windows default)",
        MenuAutostart = "Run at Windows startup",
        MenuExit = "Exit",
        TitleReview = "Hvosty — review",
        TitleReviewMissed = "Hvosty — review (for today)",
        StatusTails = "Tails: {0}",
        StatusReady = "Done",
        StatusNoTails = "No tails",
        EmptyAllDone = "All sorted — no tails left 👌",
        EmptyBlocked = "Access-time tracking is unavailable — the list is hidden.",
        BtnOpen = "Open",
        BtnTrash = "Recycle",
        BtnTomorrow = "Tomorrow",
        BtnNotTail = "Not a tail",
        SubtitleFormat = "{0} · downloaded {1}",
        AgeYesterday = "yesterday",
        DaysAgo = n => $"{n} days ago",
        UnitBytes = "B",
        UnitKB = "KB",
        UnitMB = "MB",
        UnitGB = "GB",
        BannerTemplate = "Windows does not update access times on this drive ({0}) — Hvosty shows nothing to avoid mistakes.",
        ProbeEnabled = "access time is enabled",
        ProbeDisabledNtfs = "access time is disabled by NTFS settings",
        ProbeSystemVolume = "system volume: access times are updated",
        ProbeNonSystemVolume = "non-system volume: access times are not updated",
        ProbeUnknown = "NTFS mode unknown — assuming access time is enabled",
    };

    public static readonly Strings Es = new()
    {
        AppName = "Hvosty",
        MenuShow = "Mostrar pendientes",
        MenuLanguage = "Idioma",
        MenuLanguageAuto = "Auto (idioma de Windows)",
        MenuAutostart = "Iniciar con Windows",
        MenuExit = "Salir",
        TitleReview = "Hvosty — revisión",
        TitleReviewMissed = "Hvosty — revisión (de hoy)",
        StatusTails = "Pendientes: {0}",
        StatusReady = "Listo",
        StatusNoTails = "Sin pendientes",
        EmptyAllDone = "Todo resuelto — no queda nada pendiente 👌",
        EmptyBlocked = "El seguimiento de la fecha de acceso no está disponible — lista oculta.",
        BtnOpen = "Abrir",
        BtnTrash = "Papelera",
        BtnTomorrow = "Mañana",
        BtnNotTail = "Ignorar",
        SubtitleFormat = "{0} · descargado {1}",
        AgeYesterday = "ayer",
        DaysAgo = n => $"hace {n} días",
        UnitBytes = "B",
        UnitKB = "KB",
        UnitMB = "MB",
        UnitGB = "GB",
        BannerTemplate = "Windows no actualiza la fecha de acceso en esta unidad ({0}) — Hvosty no muestra nada para evitar errores.",
        ProbeEnabled = "la fecha de acceso está activada",
        ProbeDisabledNtfs = "la fecha de acceso está desactivada por la configuración de NTFS",
        ProbeSystemVolume = "volumen del sistema: la fecha de acceso se actualiza",
        ProbeNonSystemVolume = "volumen no del sistema: la fecha de acceso no se actualiza",
        ProbeUnknown = "modo NTFS desconocido — se supone que la fecha de acceso está activada",
    };

    public static readonly Strings Pt = new()
    {
        AppName = "Hvosty",
        MenuShow = "Mostrar pendentes",
        MenuLanguage = "Idioma",
        MenuLanguageAuto = "Auto (idioma do Windows)",
        MenuAutostart = "Iniciar com o Windows",
        MenuExit = "Sair",
        TitleReview = "Hvosty — revisão",
        TitleReviewMissed = "Hvosty — revisão (de hoje)",
        StatusTails = "Pendentes: {0}",
        StatusReady = "Pronto",
        StatusNoTails = "Sem pendentes",
        EmptyAllDone = "Tudo resolvido — não há mais pendentes 👌",
        EmptyBlocked = "O rastreamento da data de acesso está indisponível — lista oculta.",
        BtnOpen = "Abrir",
        BtnTrash = "Lixeira",
        BtnTomorrow = "Amanhã",
        BtnNotTail = "Ignorar",
        SubtitleFormat = "{0} · baixado {1}",
        AgeYesterday = "ontem",
        DaysAgo = n => $"há {n} dias",
        UnitBytes = "B",
        UnitKB = "KB",
        UnitMB = "MB",
        UnitGB = "GB",
        BannerTemplate = "O Windows não atualiza a data de acesso nesta unidade ({0}) — o Hvosty não mostra nada para evitar erros.",
        ProbeEnabled = "a data de acesso está ativada",
        ProbeDisabledNtfs = "a data de acesso está desativada pela configuração do NTFS",
        ProbeSystemVolume = "volume do sistema: a data de acesso é atualizada",
        ProbeNonSystemVolume = "volume fora do sistema: a data de acesso não é atualizada",
        ProbeUnknown = "modo NTFS desconhecido — assume-se que a data de acesso está ativada",
    };

    public static readonly Strings Fr = new()
    {
        AppName = "Hvosty",
        MenuShow = "Afficher les en attente",
        MenuLanguage = "Langue",
        MenuLanguageAuto = "Auto (langue de Windows)",
        MenuAutostart = "Lancer au démarrage de Windows",
        MenuExit = "Quitter",
        TitleReview = "Hvosty — révision",
        TitleReviewMissed = "Hvosty — révision (du jour)",
        StatusTails = "En attente : {0}",
        StatusReady = "Terminé",
        StatusNoTails = "Rien en attente",
        EmptyAllDone = "Tout traité — plus rien en attente 👌",
        EmptyBlocked = "Le suivi des dates d'accès est indisponible — liste masquée.",
        BtnOpen = "Ouvrir",
        BtnTrash = "Corbeille",
        BtnTomorrow = "Demain",
        BtnNotTail = "Ignorer",
        SubtitleFormat = "{0} · téléchargé {1}",
        AgeYesterday = "hier",
        DaysAgo = n => $"il y a {n} jours",
        UnitBytes = "o",
        UnitKB = "Ko",
        UnitMB = "Mo",
        UnitGB = "Go",
        BannerTemplate = "Windows ne met pas à jour les dates d'accès sur ce disque ({0}) — Hvosty n'affiche rien pour éviter les erreurs.",
        ProbeEnabled = "les dates d'accès sont activées",
        ProbeDisabledNtfs = "les dates d'accès sont désactivées par les paramètres NTFS",
        ProbeSystemVolume = "volume système : les dates d'accès sont mises à jour",
        ProbeNonSystemVolume = "volume non système : les dates d'accès ne sont pas mises à jour",
        ProbeUnknown = "mode NTFS inconnu — dates d'accès supposées activées",
    };

    public static readonly Strings De = new()
    {
        AppName = "Hvosty",
        MenuShow = "Offene anzeigen",
        MenuLanguage = "Sprache",
        MenuLanguageAuto = "Auto (Windows-Sprache)",
        MenuAutostart = "Mit Windows starten",
        MenuExit = "Beenden",
        TitleReview = "Hvosty — Übersicht",
        TitleReviewMissed = "Hvosty — Übersicht (für heute)",
        StatusTails = "Offene: {0}",
        StatusReady = "Fertig",
        StatusNoTails = "Nichts offen",
        EmptyAllDone = "Alles erledigt — nichts mehr offen 👌",
        EmptyBlocked = "Die Verfolgung der Zugriffszeiten ist nicht verfügbar — Liste ausgeblendet.",
        BtnOpen = "Öffnen",
        BtnTrash = "Papierkorb",
        BtnTomorrow = "Morgen",
        BtnNotTail = "Ignorieren",
        SubtitleFormat = "{0} · {1} heruntergeladen",
        AgeYesterday = "gestern",
        DaysAgo = n => $"vor {n} Tagen",
        UnitBytes = "B",
        UnitKB = "KB",
        UnitMB = "MB",
        UnitGB = "GB",
        BannerTemplate = "Windows aktualisiert die Zugriffszeiten auf diesem Laufwerk nicht ({0}) — Hvosty zeigt nichts an, um Fehler zu vermeiden.",
        ProbeEnabled = "Zugriffszeit ist aktiviert",
        ProbeDisabledNtfs = "Zugriffszeit ist in den NTFS-Einstellungen deaktiviert",
        ProbeSystemVolume = "Systemvolume: Zugriffszeiten werden aktualisiert",
        ProbeNonSystemVolume = "kein Systemvolume: Zugriffszeiten werden nicht aktualisiert",
        ProbeUnknown = "NTFS-Modus unbekannt — Zugriffszeit als aktiviert angenommen",
    };

    public static readonly Strings It = new()
    {
        AppName = "Hvosty",
        MenuShow = "Mostra i dimenticati",
        MenuLanguage = "Lingua",
        MenuLanguageAuto = "Auto (lingua di Windows)",
        MenuAutostart = "Avvia all'avvio di Windows",
        MenuExit = "Esci",
        TitleReview = "Hvosty — revisione",
        TitleReviewMissed = "Hvosty — revisione (di oggi)",
        StatusTails = "Dimenticati: {0}",
        StatusReady = "Fatto",
        StatusNoTails = "Niente da sistemare",
        EmptyAllDone = "Tutto sistemato — niente più dimenticati 👌",
        EmptyBlocked = "Il tracciamento della data di accesso non è disponibile — elenco nascosto.",
        BtnOpen = "Apri",
        BtnTrash = "Cestino",
        BtnTomorrow = "Domani",
        BtnNotTail = "Ignora",
        SubtitleFormat = "{0} · scaricato {1}",
        AgeYesterday = "ieri",
        DaysAgo = n => $"{n} giorni fa",
        UnitBytes = "B",
        UnitKB = "KB",
        UnitMB = "MB",
        UnitGB = "GB",
        BannerTemplate = "Windows non aggiorna la data di accesso su questa unità ({0}) — Hvosty non mostra nulla per evitare errori.",
        ProbeEnabled = "la data di accesso è attivata",
        ProbeDisabledNtfs = "la data di accesso è disattivata dalle impostazioni NTFS",
        ProbeSystemVolume = "volume di sistema: la data di accesso viene aggiornata",
        ProbeNonSystemVolume = "volume non di sistema: la data di accesso non viene aggiornata",
        ProbeUnknown = "modalità NTFS sconosciuta — si presume che la data di accesso sia attivata",
    };

    public static readonly Strings Tr = new()
    {
        AppName = "Hvosty",
        MenuShow = "Bekleyenleri göster",
        MenuLanguage = "Dil",
        MenuLanguageAuto = "Otomatik (Windows dili)",
        MenuAutostart = "Windows ile başlat",
        MenuExit = "Çıkış",
        TitleReview = "Hvosty — gözden geçirme",
        TitleReviewMissed = "Hvosty — gözden geçirme (bugün için)",
        StatusTails = "Bekleyen: {0}",
        StatusReady = "Tamam",
        StatusNoTails = "Bekleyen yok",
        EmptyAllDone = "Hepsi halledildi — bekleyen kalmadı 👌",
        EmptyBlocked = "Erişim zamanı takibi kullanılamıyor — liste gizli.",
        BtnOpen = "Aç",
        BtnTrash = "Çöpe",
        BtnTomorrow = "Yarın",
        BtnNotTail = "Yok say",
        SubtitleFormat = "{0} · {1} indirildi",
        AgeYesterday = "dün",
        DaysAgo = n => $"{n} gün önce",
        UnitBytes = "B",
        UnitKB = "KB",
        UnitMB = "MB",
        UnitGB = "GB",
        BannerTemplate = "Windows bu diskte erişim zamanlarını güncellemiyor ({0}) — Hvosty, hata yapmamak için hiçbir şey göstermiyor.",
        ProbeEnabled = "erişim zamanı etkin",
        ProbeDisabledNtfs = "erişim zamanı NTFS ayarıyla devre dışı",
        ProbeSystemVolume = "sistem birimi: erişim zamanları güncellenir",
        ProbeNonSystemVolume = "sistem dışı birim: erişim zamanları güncellenmez",
        ProbeUnknown = "NTFS modu bilinmiyor — erişim zamanı etkin varsayılıyor",
    };

    public static readonly Strings Zh = new()
    {
        AppName = "Hvosty",
        MenuShow = "显示待处理文件",
        MenuLanguage = "语言",
        MenuLanguageAuto = "自动（跟随 Windows）",
        MenuAutostart = "随 Windows 启动",
        MenuExit = "退出",
        TitleReview = "Hvosty — 清理回顾",
        TitleReviewMissed = "Hvosty — 清理回顾（今日补看）",
        StatusTails = "待处理：{0}",
        StatusReady = "完成",
        StatusNoTails = "没有待处理",
        EmptyAllDone = "全部处理完毕——没有待处理的文件了 👌",
        EmptyBlocked = "无法跟踪访问时间——列表已隐藏。",
        BtnOpen = "打开",
        BtnTrash = "回收站",
        BtnTomorrow = "明天",
        BtnNotTail = "忽略",
        SubtitleFormat = "{0} · {1}下载",
        AgeYesterday = "昨天",
        DaysAgo = n => $"{n} 天前",
        UnitBytes = "B",
        UnitKB = "KB",
        UnitMB = "MB",
        UnitGB = "GB",
        BannerTemplate = "Windows 在此磁盘上不更新访问时间（{0}）——为避免误判，Hvosty 不显示任何内容。",
        ProbeEnabled = "访问时间已启用",
        ProbeDisabledNtfs = "访问时间已被 NTFS 设置禁用",
        ProbeSystemVolume = "系统卷：访问时间会更新",
        ProbeNonSystemVolume = "非系统卷：访问时间不会更新",
        ProbeUnknown = "NTFS 模式未知——假定访问时间已启用",
    };

    public static readonly Strings Ja = new()
    {
        AppName = "Hvosty",
        MenuShow = "未処理を表示",
        MenuLanguage = "言語",
        MenuLanguageAuto = "自動（Windows の言語）",
        MenuAutostart = "Windows 起動時に実行",
        MenuExit = "終了",
        TitleReview = "Hvosty — レビュー",
        TitleReviewMissed = "Hvosty — レビュー（今日分）",
        StatusTails = "未処理：{0}",
        StatusReady = "完了",
        StatusNoTails = "未処理なし",
        EmptyAllDone = "すべて処理済み — 未処理はありません 👌",
        EmptyBlocked = "アクセス時刻の追跡が利用できません — リストは非表示です。",
        BtnOpen = "開く",
        BtnTrash = "ごみ箱",
        BtnTomorrow = "明日",
        BtnNotTail = "無視",
        SubtitleFormat = "{0} · {1}にダウンロード",
        AgeYesterday = "昨日",
        DaysAgo = n => $"{n}日前",
        UnitBytes = "B",
        UnitKB = "KB",
        UnitMB = "MB",
        UnitGB = "GB",
        BannerTemplate = "このドライブでは Windows がアクセス時刻を更新しません（{0}）— 誤りを避けるため、Hvosty は何も表示しません。",
        ProbeEnabled = "アクセス時刻は有効",
        ProbeDisabledNtfs = "NTFS の設定でアクセス時刻が無効",
        ProbeSystemVolume = "システムボリューム：アクセス時刻は更新されます",
        ProbeNonSystemVolume = "システム外のボリューム：アクセス時刻は更新されません",
        ProbeUnknown = "NTFS モード不明 — アクセス時刻は有効とみなします",
    };

    private static string DaysWordRu(int days)
    {
        var tail = days % 100;
        if (tail is >= 11 and <= 14) return "дней";

        return (days % 10) switch
        {
            2 or 3 or 4 => "дня",
            _ => "дней",
        };
    }
}
