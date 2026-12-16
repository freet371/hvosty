using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Hvosty;

/// <summary>
/// Фоновая часть приложения: иконка в трее, таймеры обзора и скана.
/// Всё живёт на UI-потоке: WinForms-таймеры тикают в нём же.
/// </summary>
public sealed class AppContext : IDisposable
{
    private readonly AppSettings _settings;
    private readonly TailStore _store;
    private readonly FileScanner _scanner;
    private readonly Scheduler _scheduler;

    private readonly NotifyIcon _tray;
    private readonly ToolStripMenuItem _autostartItem;
    private readonly Icon _trayIcon;

    private readonly System.Windows.Forms.Timer _reviewTimer = new();
    private readonly System.Windows.Forms.Timer _scanTimer = new();
    private readonly System.Windows.Forms.Timer _startupTimer = new();

    private ReviewForm? _reviewForm;
    private bool _disposed;

    public AppContext(AppSettings settings)
    {
        _settings = settings;
        _store = new TailStore(AppDirs.StateDir(settings));
        _scanner = new FileScanner(settings, _store);
        _scheduler = new Scheduler(settings.ReviewTime);

        _trayIcon = CreateTrayIcon();

        _autostartItem = new ToolStripMenuItem("Автозапуск с Windows")
        {
            CheckOnClick = true,
            Checked = SafeIsAutostartEnabled(),
        };
        _autostartItem.Click += (_, _) => SafeSetAutostart(_autostartItem.Checked);

        var showItem = new ToolStripMenuItem("Показать хвосты");
        showItem.Click += (_, _) => ShowReview(force: true);

        var exitItem = new ToolStripMenuItem("Выход");
        exitItem.Click += (_, _) => ExitApp();

        var menu = new ContextMenuStrip();
        menu.Items.Add(showItem);
        menu.Items.Add(_autostartItem);
        menu.Items.Add(exitItem);

        _tray = new NotifyIcon
        {
            Icon = _trayIcon,
            Text = "Хвосты",
            ContextMenuStrip = menu,
            Visible = false,
        };
        _tray.DoubleClick += (_, _) => ShowReview(force: true);

        _reviewTimer.Interval = (int)TimeSpan.FromSeconds(30).TotalMilliseconds;
        _reviewTimer.Tick += (_, _) => CheckScheduledReview();

        _scanTimer.Interval = Math.Max(1, _settings.ScanIntervalMinutes) * 60_000;
        _scanTimer.Tick += (_, _) => BackgroundScan();

        // одноразовый стартовый тик: даём системе «устояться» после входа в Windows
        _startupTimer.Interval = (int)TimeSpan.FromSeconds(45).TotalMilliseconds;
        _startupTimer.Tick += (_, _) =>
        {
            _startupTimer.Stop();
            CheckScheduledReview();
        };
    }

    /// <summary>Запуск фоновой работы: проверка тома, иконка, первичный скан, таймеры.</summary>
    public void Start(bool forceReview)
    {
        var probe = AccessProbe.Check(_scanner.DownloadsPath);
        _scanner.AccessTrackingReliable = probe.Reliable;
        _store.State.LastAccessProbeNote = probe.Note;

        _tray.Visible = true;

        try
        {
            _scanner.ScanAll();
        }
        catch
        {
            // сбой скана на старте не должен ронять приложение
        }

        if (forceReview)
        {
            ShowReview(force: true);
        }
        else
        {
            _startupTimer.Start();
        }

        _reviewTimer.Start();
        _scanTimer.Start();
    }

    private void CheckScheduledReview()
    {
        var now = DateTime.Now;
        if (!_scheduler.ShouldShowNow(now, _store.State.LastShownLocalDate)) return;

        _store.State.LastShownLocalDate = now.Date;
        SaveQuietly();

        var missed = now.TimeOfDay > _scheduler.ReviewTime + TimeSpan.FromMinutes(2);
        ShowReview(force: false, missed);
    }

    private void BackgroundScan()
    {
        try
        {
            _scanner.ScanAll();
        }
        catch
        {
            // фоновый скан — тихий: ошибка не должна показываться пользователю
        }
    }

    private void ShowReview(bool force, bool missed = false)
    {
        List<TailCandidate> tails;
        try
        {
            tails = _scanner.ScanAll().Tails;
        }
        catch
        {
            tails = new List<TailCandidate>();
        }

        if (!force && tails.Count == 0) return;

        if (_reviewForm is { IsDisposed: false } existing)
        {
            if (existing.WindowState == FormWindowState.Minimized)
                existing.WindowState = FormWindowState.Normal;
            existing.Activate();
            return;
        }

        var title = missed ? "Хвосты — обзор (за сегодня)" : "Хвосты — обзор";
        string? warningNote = null;
        if (!_scanner.AccessTrackingReliable)
        {
            var note = string.IsNullOrWhiteSpace(_store.State.LastAccessProbeNote)
                ? string.Empty
                : $" ({_store.State.LastAccessProbeNote})";
            warningNote = $"Windows не обновляет время доступа на этом диске{note} — «Хвосты» ничего не показывают, чтобы не ошибиться.";
        }

        var form = new ReviewForm(title, tails, OnReviewAction, _trayIcon, warningNote);
        form.FormClosed += (_, _) =>
        {
            if (ReferenceEquals(_reviewForm, form)) _reviewForm = null;
        };
        _reviewForm = form;
        form.Show();
    }

    private bool OnReviewAction(TailCandidate item, ReviewAction action)
    {
        var record = item.Record;
        var removeRow = true;

        try
        {
            switch (action)
            {
                case ReviewAction.Open:
                    Process.Start(new ProcessStartInfo(record.Path) { UseShellExecute = true });
                    _store.State.Files.Remove(record);
                    break;

                case ReviewAction.Trash:
                    if (File.Exists(record.Path) && RecycleBin.Send(record.Path))
                    {
                        _store.State.Files.Remove(record);
                    }
                    else
                    {
                        // файл занят или не удалось отправить в корзину — оставляем строку в списке
                        removeRow = false;
                    }
                    break;

                case ReviewAction.Tomorrow:
                    record.SnoozeUntilUtc = _scheduler.NextReviewUtc(DateTime.Now);
                    break;

                case ReviewAction.NotTail:
                    record.Ignored = true;
                    break;
            }
        }
        catch
        {
            // при Open файл мог исчезнуть — убираем строку; при Trash оставляем
            if (action == ReviewAction.Trash) removeRow = false;
        }

        SaveQuietly();
        return removeRow;
    }

    private void ExitApp()
    {
        _tray.Visible = false;
        Application.Exit();
    }

    private void SaveQuietly()
    {
        try
        {
            _store.Save();
        }
        catch
        {
            // нет прав на запись состояния — не критично
        }
    }

    private static bool SafeIsAutostartEnabled()
    {
        try
        {
            return Autostart.IsEnabled();
        }
        catch
        {
            return false;
        }
    }

    private static void SafeSetAutostart(bool enabled)
    {
        try
        {
            Autostart.SetEnabled(enabled);
        }
        catch
        {
            // реестр недоступен — оставляем как есть
        }
    }

    /// <summary>Иконка трея рисуется программно: синяя дуга-«хвостик», без файлов ресурсов.</summary>
    private static Icon CreateTrayIcon()
    {
        using var bitmap = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            var blue = Color.FromArgb(0x2F, 0x6F, 0xED);

            using var pen = new Pen(blue, 5f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
            };
            g.DrawArc(pen, 7, 7, 18, 18, 200, 280);

            using var brush = new SolidBrush(blue);
            g.FillEllipse(brush, 20, 19, 7, 7);
        }

        var handle = bitmap.GetHicon();
        try
        {
            // клонируем, чтобы иконка не зависела от временного HICON
            using var temp = Icon.FromHandle(handle);
            return (Icon)temp.Clone();
        }
        finally
        {
            DestroyIcon(handle);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _startupTimer.Stop();
        _startupTimer.Dispose();
        _reviewTimer.Stop();
        _reviewTimer.Dispose();
        _scanTimer.Stop();
        _scanTimer.Dispose();

        var form = _reviewForm;
        _reviewForm = null;
        if (form is not null)
        {
            if (!form.IsDisposed) form.Close();
            form.Dispose();
        }

        _tray.Visible = false;
        _tray.ContextMenuStrip?.Dispose();
        _tray.Dispose();
        _trayIcon.Dispose();
    }

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr handle);
}
