using System.Globalization;

namespace Hvosty;

/// <summary>Что пользователь решил сделать с хвостом.</summary>
public enum ReviewAction
{
    Open,
    Trash,
    Tomorrow,
    NotTail,
}

/// <summary>
/// Немодальное окно вечернего обзора: список хвостов и четыре действия по каждому.
/// Решение по файлу принимается одним кликом — подтверждений нет. Тексты — из L10n.
/// </summary>
public sealed class ReviewForm : Form
{
    private readonly Func<TailCandidate, ReviewAction, bool> _onAction;
    private readonly List<TailCandidate> _items;
    private readonly string? _warningNote;
    private readonly Label _statusLabel = new();
    private readonly FlowLayoutPanel _listPanel = new();
    private readonly ToolTip _toolTip = new();

    public ReviewForm(
        string title,
        IEnumerable<TailCandidate> tails,
        Func<TailCandidate, ReviewAction, bool> onAction,
        Icon? icon = null,
        string? warningNote = null)
    {
        _onAction = onAction;
        _items = tails.ToList();
        _warningNote = warningNote;

        Text = title;
        if (icon is not null) Icon = icon;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(680, 420);
        Size = new Size(720, 560);
        BackColor = SystemColors.Control;
        Font = new Font("Segoe UI", 9F);

        _statusLabel.AutoSize = true;
        _statusLabel.Font = new Font(Font.FontFamily, 10F, FontStyle.Bold);
        _statusLabel.Location = new Point(16, 13);
        _statusLabel.Text = _items.Count > 0 ? string.Format(L10n.T.StatusTails, _items.Count) : L10n.T.StatusNoTails;

        var header = new Panel { Dock = DockStyle.Top, Height = 44 };
        header.Controls.Add(_statusLabel);

        _listPanel.Dock = DockStyle.Fill;
        _listPanel.FlowDirection = FlowDirection.TopDown;
        _listPanel.WrapContents = false;
        _listPanel.AutoScroll = true;
        _listPanel.Padding = new Padding(12, 4, 12, 12);
        _listPanel.BackColor = SystemColors.Control;
        _listPanel.Resize += (_, _) => ResizeRows();

        // порядок добавления задаёт стыковку: Fill обрабатывается последним
        Controls.Add(_listPanel);
        if (!string.IsNullOrWhiteSpace(_warningNote))
            Controls.Add(BuildWarningBanner(_warningNote));
        Controls.Add(header);

        foreach (var item in _items)
            _listPanel.Controls.Add(BuildRow(item));

        ResizeRows();
        if (_items.Count == 0) ShowEmptyMessage();
    }

    private Control BuildWarningBanner(string note)
    {
        var label = new Label
        {
            Dock = DockStyle.Fill,
            AutoEllipsis = true,
            ForeColor = SystemColors.GrayText,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = note,
        };

        var banner = new Panel
        {
            Dock = DockStyle.Top,
            Height = 40,
            Padding = new Padding(16, 6, 16, 6),
            BackColor = SystemColors.Info,
        };
        banner.Controls.Add(label);
        return banner;
    }

    private Control BuildRow(TailCandidate item)
    {
        var row = new Panel
        {
            Height = 62,
            Width = RowWidth(),
            Margin = new Padding(0, 0, 0, 4),
            BackColor = SystemColors.Window,
        };

        var name = new Label
        {
            AutoSize = false,
            AutoEllipsis = true,
            Dock = DockStyle.Top,
            Height = 20,
            Font = new Font(Font, FontStyle.Bold),
            Text = item.Snapshot.Name,
        };

        var subtitle = new Label
        {
            AutoSize = false,
            AutoEllipsis = true,
            Dock = DockStyle.Top,
            Height = 18,
            ForeColor = SystemColors.GrayText,
            Text = string.Format(L10n.T.SubtitleFormat, FormatSize(item.Snapshot.Size), FormatAge(item.Record.FirstSeenUtc)),
        };

        var textPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 9, 8, 0) };
        textPanel.Controls.Add(subtitle);
        textPanel.Controls.Add(name);

        var open = MakeButton(L10n.T.BtnOpen, 88);
        var trash = MakeButton(L10n.T.BtnTrash, 100);
        var tomorrow = MakeButton(L10n.T.BtnTomorrow, 82);
        var notTail = MakeButton(L10n.T.BtnNotTail, 92);

        var buttons = new Control[] { open, trash, tomorrow, notTail };
        open.Click += (_, _) => ActionChosen(row, item, ReviewAction.Open);
        trash.Click += (_, _) => ActionChosen(row, item, ReviewAction.Trash);
        tomorrow.Click += (_, _) => ActionChosen(row, item, ReviewAction.Tomorrow);
        notTail.Click += (_, _) => ActionChosen(row, item, ReviewAction.NotTail);

        var buttonBar = new Panel { Dock = DockStyle.Right, Width = 390 };
        buttonBar.Controls.AddRange(buttons);
        buttonBar.Resize += (_, _) => LayoutButtons(buttonBar, buttons);
        LayoutButtons(buttonBar, buttons);

        row.Controls.Add(textPanel);
        row.Controls.Add(buttonBar);

        row.Paint += (_, e) =>
        {
            // тонкий разделитель под строкой
            using var pen = new Pen(SystemColors.ControlLight);
            e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1);
        };

        _toolTip.SetToolTip(name, item.Record.Path);
        _toolTip.SetToolTip(subtitle, item.Record.Path);

        return row;
    }

    private static Button MakeButton(string text, int width) => new()
    {
        Text = text,
        Width = width,
        Height = 28,
        FlatStyle = FlatStyle.System,
        TextAlign = ContentAlignment.MiddleCenter,
    };

    private static void LayoutButtons(Panel bar, Control[] buttons)
    {
        var x = bar.ClientSize.Width - 4;
        for (var i = buttons.Length - 1; i >= 0; i--)
        {
            var button = buttons[i];
            x -= button.Width;
            button.Location = new Point(x, (bar.ClientSize.Height - button.Height) / 2);
            x -= 6;
        }
    }

    private void ActionChosen(Control row, TailCandidate item, ReviewAction action)
    {
        var removeRow = _onAction(item, action);
        if (!removeRow) return;

        _listPanel.Controls.Remove(row);
        row.Dispose();
        _items.RemoveAll(i => ReferenceEquals(i, item));

        if (_items.Count == 0) ShowEmptyMessage();
        else _statusLabel.Text = string.Format(L10n.T.StatusTails, _items.Count);
    }

    private void ShowEmptyMessage()
    {
        foreach (var control in _listPanel.Controls.Cast<Control>().ToArray())
        {
            _listPanel.Controls.Remove(control);
            control.Dispose();
        }

        var emptyText = string.IsNullOrWhiteSpace(_warningNote)
            ? L10n.T.EmptyAllDone
            : L10n.T.EmptyBlocked;

        _listPanel.Controls.Add(new Label
        {
            Text = emptyText,
            AutoSize = false,
            Height = 60,
            Width = RowWidth(),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = SystemColors.GrayText,
            Font = new Font(Font.FontFamily, 11F),
        });

        _statusLabel.Text = string.IsNullOrWhiteSpace(_warningNote) ? L10n.T.StatusReady : L10n.T.StatusNoTails;
    }

    private void ResizeRows()
    {
        var width = RowWidth();
        foreach (var control in _listPanel.Controls.Cast<Control>())
            control.Width = width;
    }

    private int RowWidth()
    {
        var width = _listPanel.ClientSize.Width - _listPanel.Padding.Horizontal - 4;
        return Math.Max(320, width);
    }

    private static string FormatSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} {L10n.T.UnitBytes}";

        var value = bytes / 1024d;
        var unit = L10n.T.UnitKB;
        if (value >= 1024)
        {
            value /= 1024d;
            unit = L10n.T.UnitMB;
        }

        if (value >= 1024)
        {
            value /= 1024d;
            unit = L10n.T.UnitGB;
        }

        return $"{value.ToString("0.#", CultureInfo.InvariantCulture)} {unit}";
    }

    private static string FormatAge(DateTime firstSeenUtc)
    {
        var age = DateTime.UtcNow - firstSeenUtc;
        if (age < TimeSpan.FromHours(48)) return L10n.T.AgeYesterday;

        return L10n.T.DaysAgo((int)age.TotalDays);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _toolTip.Dispose();
        base.Dispose(disposing);
    }
}
