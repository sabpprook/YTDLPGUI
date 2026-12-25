using System.Collections.Concurrent;
using System.ComponentModel;
using System.Text;
using YTDLPGUI.Controls;
using YTDLPGUI.Utils;

namespace YTDLPGUI;

/// <summary>非模態極客主控台視窗：即時呈現過濾後的 yt-dlp / FFmpeg stdout &amp; stderr 輸出並支援多套模板配色切換。</summary>
public partial class fmLog : Form
{
    private enum LogFilter
    {
        All,
        Stdout,
        Stderr
    }

    private readonly ConcurrentQueue<LogEntry> _pendingEntries = new();
    private readonly List<LogEntry> _visibleSnapshot = [];
    private readonly M3ToolTip _toolTip = new();
    private System.Windows.Forms.Timer? _flushTimer;

    private ConsoleTheme _theme = ConsoleThemes.All[0];
    private LogFilter _filter = LogFilter.All;
    private int _totalCount;
    private int _stdoutCount;
    private int _stderrCount;
    private int _warnCount;
    private int _errCount;

    public fmLog()
    {
        InitializeComponent();

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return;

        ApplyRuntimeFonts();
        rtbLog.EnableDarkScrollBar();
        rtbLog.ClientSizeChanged += (_, _) =>
        {
            if (swAutoScroll.Checked)
                ScrollLogToBottom();
        };
        swAutoScroll.CheckedChanged += (_, _) =>
        {
            if (swAutoScroll.Checked)
                ScrollLogToBottom();
        };

        this.ApplyFramelessChrome(fitOnShown: true);
        this.EnableDarkMode();
        this.EnableWindowDrag(headerPanel, headerGrid, lblTitle, lblProcBadge);

        _toolTip.SetToolTip("點擊切換下一個主控台配色模板（自動記憶偏好）", "切換主題", btnTheme);

        _flushTimer = new System.Windows.Forms.Timer { Interval = 50 };
        _flushTimer.Tick += (_, _) => FlushPendingEntries();

        ApplyTheme(LoadSavedTheme());
        ReloadFromStore();
        UpdateProcessBadge(ProcessLog.ActiveProcess);

        ProcessLog.EntryAdded += OnLogEntryAdded;
        ProcessLog.Cleared += OnLogCleared;
        ProcessLog.ActiveProcessChanged += OnActiveProcessChanged;
    }

    private void ApplyRuntimeFonts()
    {
        Font = M3Fonts.GetUi(10F);
        lblTitle.Font = M3Fonts.GetMono(12F, FontStyle.Bold);
        lblProcBadge.Font = M3Fonts.GetMono(9F);
        btnTheme.Font = M3Fonts.GetUi(9.5F, FontStyle.Bold);
        btnFilterAll.Font = M3Fonts.GetMono(9F);
        btnFilterStdout.Font = M3Fonts.GetMono(9F);
        btnFilterStderr.Font = M3Fonts.GetMono(9F);
        lblCounts.Font = M3Fonts.GetMono(9F);
        rtbLog.Font = M3Fonts.GetMono(10.5F);
        lblLineStats.Font = M3Fonts.GetMono(9F);
        lblAutoScroll.Font = M3Fonts.GetUi(9.5F);
        btnCopy.Font = M3Fonts.GetUi(9.5F, FontStyle.Bold);
        btnClear.Font = M3Fonts.GetUi(9.5F, FontStyle.Bold);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (swAutoScroll.Checked)
            ScrollLogToBottom();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape)
            Close();
    }

    private void fmLog_FormClosing(object? sender, FormClosingEventArgs e)
    {
        ProcessLog.EntryAdded -= OnLogEntryAdded;
        ProcessLog.Cleared -= OnLogCleared;
        ProcessLog.ActiveProcessChanged -= OnActiveProcessChanged;
        _toolTip.Dispose();
        _flushTimer?.Stop();
        _flushTimer?.Dispose();
        _flushTimer = null;
    }

    // ─── Designer 事件處理 ───────────────────────────────────

    private void headerPanel_Paint(object? sender, PaintEventArgs e) => DrawDivider(e.Graphics, headerPanel);
    private void filterPanel_Paint(object? sender, PaintEventArgs e) => DrawDivider(e.Graphics, filterPanel);
    private void footerPanel_Paint(object? sender, PaintEventArgs e) => DrawTopDivider(e.Graphics, footerPanel);

    private void btnTheme_Click(object? sender, EventArgs e) => CycleTheme();
    private void btnMin_Click(object? sender, EventArgs e) => WindowState = FormWindowState.Minimized;
    private void btnClose_Click(object? sender, EventArgs e) => Close();
    private void btnCopy_Click(object? sender, EventArgs e) => CopyVisibleLogs();
    private void btnClear_Click(object? sender, EventArgs e) => ProcessLog.Clear();

    private void btnFilterAll_Click(object? sender, EventArgs e) => SetFilter(LogFilter.All);
    private void btnFilterStdout_Click(object? sender, EventArgs e) => SetFilter(LogFilter.Stdout);
    private void btnFilterStderr_Click(object? sender, EventArgs e) => SetFilter(LogFilter.Stderr);

    private void SetFilter(LogFilter filter)
    {
        if (_filter == filter) return;
        _filter = filter;
        UpdateFilterStyles();
        RebuildRichText();
    }

    // ─── 主題切換 ────────────────────────────────────────────

    private static ConsoleTheme LoadSavedTheme()
    {
        try
        {
            return ConsoleThemes.FindOrDefault(YTDLPConfig.EnsureAndLoad().LogTheme);
        }
        catch
        {
            return ConsoleThemes.All[0];
        }
    }

    private void CycleTheme()
    {
        int currentIdx = 0;
        for (int i = 0; i < ConsoleThemes.All.Count; i++)
        {
            if (string.Equals(ConsoleThemes.All[i].Id, _theme.Id, StringComparison.OrdinalIgnoreCase))
            {
                currentIdx = i;
                break;
            }
        }
        SelectTheme(ConsoleThemes.All[(currentIdx + 1) % ConsoleThemes.All.Count]);
    }

    private void SelectTheme(ConsoleTheme theme)
    {
        if (ReferenceEquals(_theme, theme))
            return;

        ApplyTheme(theme);
        RebuildRichText();

        try
        {
            var cfg = YTDLPConfig.EnsureAndLoad();
            cfg.LogTheme = theme.Id;
            cfg.Save();
        }
        catch
        {
            // 主題偏好寫入失敗不中斷檢視
        }
    }

    private void ApplyTheme(ConsoleTheme t)
    {
        _theme = t;

        BackColor = t.Border;
        shellLayout.BackColor = t.ShellBg;
        headerPanel.BackColor = t.HeaderBg;
        filterPanel.BackColor = t.ShellBg;
        bodyHost.BackColor = t.BodyBg;
        rtbLog.BackColor = t.BodyBg;
        rtbLog.ForeColor = t.Text;
        footerPanel.BackColor = t.HeaderBg;

        lblTitle.ForeColor = t.Text;
        lblCounts.ForeColor = t.Muted;
        lblLineStats.ForeColor = t.Muted;
        lblAutoScroll.ForeColor = t.Muted;
        swAutoScroll.OnColor = t.Accent;
        swAutoScroll.OffColor = t.Border;

        btnMin.NormalBackColor = t.BtnBg;
        btnMin.HoverBackColor = t.BtnHover;
        btnMin.IconColor = t.BtnText;
        btnMin.HoverIconColor = t.BtnText;

        btnClose.NormalBackColor = t.BtnBg;
        btnClose.HoverBackColor = t.Err;
        btnClose.IconColor = t.BtnText;
        btnClose.HoverIconColor = Color.White;

        foreach (M3Button actionBtn in (ReadOnlySpan<M3Button>)[btnCopy, btnClear])
        {
            actionBtn.CustomFillColor = t.BtnBg;
            actionBtn.HoverFillColor = t.BtnHover;
            actionBtn.PressedFillColor = t.Border;
            actionBtn.CustomTextColor = t.BtnText;
        }

        btnTheme.Text = $"主題：{t.DisplayName}";
        btnTheme.CustomFillColor = t.BtnBg;
        btnTheme.HoverFillColor = t.BtnHover;
        btnTheme.PressedFillColor = t.Border;
        btnTheme.CustomTextColor = t.Accent;

        UpdateFilterStyles();
        UpdateProcessBadge(ProcessLog.ActiveProcess);
        Invalidate(true);
    }

    private void UpdateFilterStyles()
    {
        ConsoleTheme t = _theme;
        ApplyFilterStyle(btnFilterAll, _filter == LogFilter.All, t);
        ApplyFilterStyle(btnFilterStdout, _filter == LogFilter.Stdout, t);
        ApplyFilterStyle(btnFilterStderr, _filter == LogFilter.Stderr, t);
    }

    private static void ApplyFilterStyle(M3Button btn, bool active, ConsoleTheme t)
    {
        btn.CustomFillColor = active ? t.Accent : t.BtnBg;
        btn.HoverFillColor = active ? t.Accent : t.BtnHover;
        btn.PressedFillColor = active ? t.Accent : t.Border;
        btn.CustomTextColor = active ? t.AccentText : t.Muted;
    }

    private void UpdateProcessBadge(string? activeProcess)
    {
        if (IsDisposed) return;

        if (string.IsNullOrEmpty(activeProcess))
        {
            lblProcBadge.Text = "IDLE";
            lblProcBadge.BackColor = _theme.BtnBg;
            lblProcBadge.ForeColor = _theme.Muted;
        }
        else
        {
            lblProcBadge.Text = $"RUNNING · {activeProcess}";
            lblProcBadge.BackColor = _theme.ShellBg.Blend(_theme.Ok, 0.22f);
            lblProcBadge.ForeColor = _theme.Ok;
        }
    }

    // ─── 即時紀錄同步與語法著色 ──────────────────────────────

    private void OnLogEntryAdded(LogEntry entry)
    {
        if (IsDisposed) return;
        _pendingEntries.Enqueue(entry);
        this.RunOnUiThread(() =>
        {
            if (_flushTimer is { Enabled: false })
                _flushTimer.Start();
        });
    }

    private void OnLogCleared()
    {
        if (IsDisposed) return;
        while (_pendingEntries.TryDequeue(out _)) { }
        this.RunOnUiThread(() =>
        {
            _visibleSnapshot.Clear();
            _totalCount = _stdoutCount = _stderrCount = _warnCount = _errCount = 0;
            rtbLog.Clear();
            UpdateCountersUi();
        });
    }

    private void OnActiveProcessChanged(string? processName) =>
        this.RunOnUiThread(() => UpdateProcessBadge(processName));

    private void ReloadFromStore()
    {
        _visibleSnapshot.Clear();
        _totalCount = _stdoutCount = _stderrCount = _warnCount = _errCount = 0;

        foreach (LogEntry entry in ProcessLog.GetSnapshot())
            TrackEntry(entry);

        RebuildRichText();
    }

    private void FlushPendingEntries()
    {
        _flushTimer?.Stop();
        if (IsDisposed || _pendingEntries.IsEmpty)
            return;

        bool appendedAny = false;
        while (_pendingEntries.TryDequeue(out LogEntry entry))
        {
            TrackEntry(entry);
            if (MatchesFilter(entry))
            {
                AppendEntryToRichText(entry);
                appendedAny = true;
            }
        }

        if (_visibleSnapshot.Count > ProcessLog.MaxEntries)
        {
            RebuildRichText();
            return;
        }

        UpdateCountersUi();
        if (appendedAny && swAutoScroll.Checked)
            ScrollLogToBottom();
    }

    private void TrackEntry(LogEntry entry)
    {
        _visibleSnapshot.Add(entry);
        if (_visibleSnapshot.Count > ProcessLog.MaxEntries)
            _visibleSnapshot.RemoveAt(0);

        _totalCount = _visibleSnapshot.Count;
        if (entry.Stream == LogStream.Stderr) _stderrCount++;
        else _stdoutCount++;

        if (entry.Kind == LogKind.Warning) _warnCount++;
        else if (entry.Kind == LogKind.Error) _errCount++;
    }

    private bool MatchesFilter(LogEntry entry) => _filter switch
    {
        LogFilter.Stdout => entry.Stream is LogStream.Stdout or LogStream.System,
        LogFilter.Stderr => entry.Stream == LogStream.Stderr,
        _ => true
    };

    private void RebuildRichText()
    {
        rtbLog.SuspendLayout();
        try
        {
            rtbLog.Clear();
            _stdoutCount = 0;
            _stderrCount = 0;
            _warnCount = 0;
            _errCount = 0;

            foreach (LogEntry entry in _visibleSnapshot)
            {
                if (entry.Stream == LogStream.Stderr) _stderrCount++;
                else _stdoutCount++;
                if (entry.Kind == LogKind.Warning) _warnCount++;
                else if (entry.Kind == LogKind.Error) _errCount++;

                if (MatchesFilter(entry))
                    AppendEntryToRichText(entry);
            }

            _totalCount = _visibleSnapshot.Count;
            UpdateCountersUi();
        }
        finally
        {
            rtbLog.ResumeLayout();
        }

        if (swAutoScroll.Checked && rtbLog.TextLength > 0)
            ScrollLogToBottom();
    }

    private void ScrollLogToBottom()
    {
        if (IsDisposed || !rtbLog.IsHandleCreated) return;
        rtbLog.SelectionStart = rtbLog.TextLength;
        rtbLog.SelectionLength = 0;
        M3Style.ScrollToBottom(rtbLog.Handle);
    }

    private void AppendEntryToRichText(LogEntry entry)
    {
        if (rtbLog.TextLength > 0)
            AppendColored(Environment.NewLine, _theme.Text);

        AppendColored($"{entry.Time:HH:mm:ss}  ", _theme.Muted);

        Color msgColor = entry.Kind switch
        {
            LogKind.Error => _theme.Err,
            LogKind.Warning => _theme.Warn,
            LogKind.Ffmpeg => _theme.Ffmpeg,
            LogKind.Success => _theme.Ok,
            LogKind.Tag => _theme.Text,
            _ => _theme.Text
        };

        if (entry.Stream == LogStream.System)
        {
            AppendColored("[YTDLPGUI] ", entry.Kind == LogKind.Success ? _theme.Ok : _theme.Tag);
            AppendColored(entry.Message, msgColor);
            return;
        }

        // 著色行首標籤（例如 [youtube]、[Merger]、WARNING:、ERROR:）
        string msg = entry.Message;
        int splitIdx = FindPrefixEnd(msg);
        if (splitIdx > 0)
        {
            Color prefixColor = entry.Kind switch
            {
                LogKind.Error => _theme.Err,
                LogKind.Warning => _theme.Warn,
                LogKind.Ffmpeg => _theme.Ffmpeg,
                LogKind.Success => _theme.Ok,
                _ => _theme.Tag
            };
            AppendColored(msg[..splitIdx], prefixColor);
            AppendColored(msg[splitIdx..], msgColor);
        }
        else
        {
            AppendColored(msg, msgColor);
        }
    }

    private void AppendColored(string text, Color color)
    {
        rtbLog.SelectionStart = rtbLog.TextLength;
        rtbLog.SelectionLength = 0;
        rtbLog.SelectionColor = color;
        rtbLog.AppendText(text);
    }

    private static int FindPrefixEnd(string line)
    {
        if (line.StartsWith('['))
        {
            int close = line.IndexOf(']');
            if (close > 1 && close < 32)
                return close + 1;
        }
        else if (line.StartsWith("WARNING:", StringComparison.OrdinalIgnoreCase))
        {
            return 8;
        }
        else if (line.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
        {
            return 6;
        }
        return -1;
    }

    private void UpdateCountersUi()
    {
        btnFilterAll.Text = $"ALL ({_totalCount})";
        btnFilterStdout.Text = $"OUT ({_stdoutCount})";
        btnFilterStderr.Text = $"ERR ({_stderrCount})";
        lblCounts.Text = $"WARN {_warnCount} · ERR {_errCount}";
        lblLineStats.Text = $"{_totalCount} / {ProcessLog.MaxEntries} lines";
    }

    private void CopyVisibleLogs()
    {
        if (_visibleSnapshot.Count == 0) return;

        var sb = new StringBuilder(_visibleSnapshot.Count * 64);
        foreach (LogEntry entry in _visibleSnapshot)
        {
            if (!MatchesFilter(entry)) continue;
            sb.Append(entry.Time.ToString("HH:mm:ss"));
            sb.Append("  ");
            if (entry.Stream == LogStream.System)
                sb.Append("[YTDLPGUI] ");
            sb.AppendLine(entry.Message);
        }

        if (sb.Length == 0) return;
        try
        {
            Clipboard.SetText(sb.ToString());
        }
        catch
        {
            // 剪貼簿被佔用時略過
        }
    }

    private void DrawDivider(Graphics g, Control ctrl)
    {
        float thickness = Math.Max(1f, MathF.Round(ctrl.DpiScale));
        using var pen = new Pen(_theme.Border, thickness);
        float y = ctrl.Height - thickness / 2f;
        g.DrawLine(pen, 0, y, ctrl.Width, y);
    }

    private void DrawTopDivider(Graphics g, Control ctrl)
    {
        float thickness = Math.Max(1f, MathF.Round(ctrl.DpiScale));
        using var pen = new Pen(_theme.Border, thickness);
        float y = thickness / 2f;
        g.DrawLine(pen, 0, y, ctrl.Width, y);
    }
}

/// <summary>極客主控台配色模板定義（套用至 fmLog 整體外殼、終端區與語意語法高亮）。</summary>
internal sealed record ConsoleTheme(
    string Id,
    string DisplayName,
    Color ShellBg,
    Color HeaderBg,
    Color BodyBg,
    Color Border,
    Color Text,
    Color Muted,
    Color Accent,
    Color AccentText,
    Color Tag,
    Color Ffmpeg,
    Color Warn,
    Color Err,
    Color Ok,
    Color BtnBg,
    Color BtnHover,
    Color BtnText);

internal static class ConsoleThemes
{
    public static readonly IReadOnlyList<ConsoleTheme> All =
    [
        new(
            Id: "crimson",
            DisplayName: "黑曜緋紅",
            ShellBg: Color.FromArgb(17, 14, 16),
            HeaderBg: Color.FromArgb(26, 21, 24),
            BodyBg: Color.FromArgb(12, 10, 11),
            Border: Color.FromArgb(46, 37, 42),
            Text: Color.FromArgb(223, 215, 219),
            Muted: Color.FromArgb(125, 111, 119),
            Accent: Color.FromArgb(255, 0, 51),
            AccentText: Color.White,
            Tag: Color.FromArgb(103, 232, 249),
            Ffmpeg: Color.FromArgb(251, 146, 60),
            Warn: Color.FromArgb(251, 191, 36),
            Err: Color.FromArgb(255, 77, 109),
            Ok: Color.FromArgb(52, 211, 153),
            BtnBg: Color.FromArgb(38, 31, 35),
            BtnHover: Color.FromArgb(53, 43, 49),
            BtnText: Color.FromArgb(236, 229, 232)),

        new(
            Id: "tokyo",
            DisplayName: "夜色藍紫",
            ShellBg: Color.FromArgb(19, 23, 34),
            HeaderBg: Color.FromArgb(26, 31, 46),
            BodyBg: Color.FromArgb(15, 19, 28),
            Border: Color.FromArgb(42, 49, 71),
            Text: Color.FromArgb(200, 211, 245),
            Muted: Color.FromArgb(99, 109, 166),
            Accent: Color.FromArgb(122, 162, 247),
            AccentText: Color.FromArgb(15, 19, 28),
            Tag: Color.FromArgb(125, 207, 255),
            Ffmpeg: Color.FromArgb(255, 158, 100),
            Warn: Color.FromArgb(224, 175, 104),
            Err: Color.FromArgb(247, 118, 142),
            Ok: Color.FromArgb(158, 206, 106),
            BtnBg: Color.FromArgb(36, 43, 64),
            BtnHover: Color.FromArgb(49, 59, 87),
            BtnText: Color.FromArgb(220, 227, 250)),

        new(
            Id: "phosphor",
            DisplayName: "螢光矩陣",
            ShellBg: Color.FromArgb(10, 17, 14),
            HeaderBg: Color.FromArgb(15, 24, 20),
            BodyBg: Color.FromArgb(5, 9, 7),
            Border: Color.FromArgb(29, 59, 44),
            Text: Color.FromArgb(216, 251, 232),
            Muted: Color.FromArgb(95, 143, 119),
            Accent: Color.FromArgb(0, 230, 118),
            AccentText: Color.FromArgb(4, 20, 12),
            Tag: Color.FromArgb(56, 242, 255),
            Ffmpeg: Color.FromArgb(255, 145, 77),
            Warn: Color.FromArgb(253, 224, 71),
            Err: Color.FromArgb(255, 71, 105),
            Ok: Color.FromArgb(0, 255, 136),
            BtnBg: Color.FromArgb(20, 36, 28),
            BtnHover: Color.FromArgb(30, 56, 43),
            BtnText: Color.FromArgb(199, 249, 223))
    ];

    public static ConsoleTheme FindOrDefault(string? id)
    {
        if (!string.IsNullOrWhiteSpace(id))
        {
            foreach (var theme in All)
            {
                if (string.Equals(theme.Id, id.Trim(), StringComparison.OrdinalIgnoreCase))
                    return theme;
            }
        }
        return All[0];
    }
}
