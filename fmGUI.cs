using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using YTDLPGUI.Controls;
using YTDLPGUI.Utils;

namespace YTDLPGUI;

/// <summary>主程式視窗：負責網址管理、影片／音訊下載選項、即時進度顯示與自動更新檢查。</summary>
public partial class fmGUI : Form
{
    private const long ProgressThrottleMs = 45;
    private const int ProgressIdleHideMs = 8000;

    private readonly M3ToolTip _toolTip = new();
    private readonly System.Windows.Forms.Timer _progressIdleTimer;
    private CancellationTokenSource? _downloadCts;
    private CancellationTokenSource? _updateCheckCts;
    private fmLog? _logForm;
    private LogKind _unreadLogAlert;
    private bool? _appUpdateAvailable;
    private bool _isDownloading;
    private bool _urlBoxHovered;
    private bool _updatingUrlScrollBar;
    private bool _progressIndicatorsVisible;
    private ProgressStage _currentProgressStage = ProgressStage.Download;
    private int _lastContentTabIndex;
    private int _thumbnailGeneration;
    private long _lastProgressUiTick;

    public fmGUI()
    {
        InitializeComponent();

        // 4 張狀態小卡微斜角由左到右連動波浪相位（左上 → 左下 → 右上 → 右下）
        statSize.WavePhaseOffset = 0.00f;
        statProgress.WavePhaseOffset = 0.06f;
        statSpeed.WavePhaseOffset = 0.22f;
        statEta.WavePhaseOffset = 0.28f;

        // 下載進度條與 4 張狀態小卡：待機預設隱藏，下載結束逾 8 秒無活動自動收合
        _progressIdleTimer = new System.Windows.Forms.Timer { Interval = ProgressIdleHideMs };
        _progressIdleTimer.Tick += (_, _) =>
        {
            _progressIdleTimer.Stop();
            HideProgressIndicators();
        };
        HideProgressIndicators(immediate: true);
        Icon = Properties.Resources.main;
        if (Icon is not null)
        {
            using var badgeIcon = new Icon(Icon, 96, 96);
            iconBadgePic.Image = badgeIcon.ToBitmap();
        }

        // 無框視窗樣式、按鈕與標題列拖曳
        this.ApplyFramelessChrome();
        btn_Minimize.Click += (_, _) => WindowState = FormWindowState.Minimized;
        btn_Close.Click += (_, _) => Close();
        this.EnableWindowDrag(headerPanel, headerLayout, brandRow, iconBadge, iconBadgePic, labelAppTitle);

        // 分頁切換（OPTION 改以模態視窗開啟 yt-dlp.gui.conf 設定頁）
        tabSelector.SelectedIndexChanged += (_, _) =>
        {
            int idx = tabSelector.SelectedIndex;
            if (idx == 2)
            {
                using var fm = new fmOptions();
                fm.ShowDialog(this);
                if (!IsDisposed)
                    tabSelector.SelectedIndex = _lastContentTabIndex;
                return;
            }

            _lastContentTabIndex = idx;
            panelVideoTab.Visible = idx == 0;
            panelAudioTab.Visible = idx == 1;
        };

        // 影片模式（Default / Custom）切換
        void SelectVideoMode(bool custom)
        {
            cardDefault.Selected = !custom;
            cardCustom.Selected = custom;
            panel_Codec.Enabled = custom;
        }

        cardDefault.Click += (_, _) => SelectVideoMode(false);
        cardCustom.Click += (_, _) => SelectVideoMode(true);
        SelectVideoMode(false);

        // 音訊格式與位元率／響度正規化控制項連動
        combo_ConvertCodec.SelectedIndexChanged += (_, _) => UpdateAudioControlsState();
        UpdateAudioControlsState();

        // 下載資料夾操作
        btn_OpenFolder.Click += (_, _) =>
        {
            string folder = tb_DownloadPath.Text.Trim();
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
            {
                M3MessageBox.Show(this, "下載資料夾不存在，請重新選擇下載位置。", "找不到資料夾", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Helper.OpenWithShell(folder);
            }
            catch (Exception ex)
            {
                M3MessageBox.Show(this, $"無法開啟下載資料夾：\n\n{ex.Message}", "開啟失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        btn_ChangeFolder.Click += (_, _) => BrowseDownloadFolder();

        // 點擊標題以預設瀏覽器開啟原影片網址
        label_Title.MouseClick += (_, _) =>
        {
            string? tag = label_Title.Tag?.ToString();
            if (!string.IsNullOrEmpty(tag))
                OpenUrlInBrowser(tag);
        };

        // 網址／路徑與純英數規格選項套用系統解析之等寬字型（含中文項自動退回 UI 字型）
        M3Fonts.ApplyMono(10F, FontStyle.Regular, tabSelector);
        M3Fonts.ApplyMono(9.5F, FontStyle.Regular, tb_URL, tb_DownloadPath);
        M3Fonts.EnableMonoCombo(combo_MaxRes, combo_VCodec, combo_ACodec, combo_ConvertCodec, combo_ConvertBitrate);
        ConfigureUrlInputBox();
        M3ContextMenu.AttachTo(tb_URL, BuildUrlContextMenu);

        // 僅為專業選項與需補充說明的控制項設定 M3ToolTip（同步綁定左側標籤與右側控制項）
        _toolTip.SetToolTip(btn_TopUpdate, "檢查 UI 主程式與核心執行檔更新", "檢查更新");
        _toolTip.SetToolTip(btn_Console, "檢視 yt-dlp 與 FFmpeg 即時輸出紀錄", "主控台紀錄");
        _toolTip.SetToolTip("AVC：相容性最高\nVP9：支援 4K／HDR\nAV1：體積最小，需硬體解碼", "Video 編碼", label4, combo_VCodec);
        _toolTip.SetToolTip("mp4a (AAC)：相容性最高\nopus：壓縮效率佳（多配 MKV）", "Audio 編碼", label9, combo_ACodec);
        _toolTip.SetToolTip("相容所有畫質、音訊編碼與字幕格式，\n適合完整保存原始串流", "MKV 封裝", lblUseMkv, sw_UseMkv);
        _toolTip.SetToolTip("BEST：保留原音軌不轉檔\nM4A：音質高於原檔時免重轉\nMP3／FLAC：以 FFmpeg 轉檔", "輸出格式", label10, combo_ConvertCodec);
        _toolTip.SetToolTip("M4A 高於原檔位元率時自動免重轉；\nMP3 與響度正規化依此位元率輸出", "轉檔音質", label11, combo_ConvertBitrate);
        _toolTip.SetToolTip("依影片時間軸章節切分為獨立音檔，\n並自動存於同名子資料夾", "按章節分割", lblSplitChapters, sw_SplitChapters);
        _toolTip.SetToolTip("依 EBU R128 (-14 LUFS) 平衡音量，\n勾選時一律重新編碼（BEST 停用）", "響度正規化", lblNormalizeLoudness, sw_NormalizeLoudness);

        ProcessLog.EntryAdded += OnProcessLogEntryAdded;
        ProcessLog.ActiveProcessChanged += OnProcessLogActivityChanged;
    }

    // ─── 生命週期 ────────────────────────────────────────────

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (!IsDisposed)
            Helper.EnsureWindowsLongPathsEnabled(this);
    }

    private void fmGUI_Load(object? sender, EventArgs e)
    {
        this.FitToWorkingArea(recenter: true);

        // 確認必要核心執行檔皆已到位
        if (!fmBinary.IsAllBinariesPresent())
        {
            using var fm = new fmBinary();
            if (fm.ShowDialog() != DialogResult.OK)
            {
                Close();
                return;
            }
        }

        Helper.TryDeleteFile(Path.Combine(fmBinary.BinDirectory, "YTDLPGUI.bak"));

        // 確保 yt-dlp.gui.conf 已初始化並還原下載資料夾設定
        YTDLPConfig? loadedConfig = null;
        try
        {
            loadedConfig = YTDLPConfig.EnsureAndLoad();
        }
        catch (Exception ex)
        {
            M3MessageBox.Show(
                this,
                $"無法讀取或初始化設定檔（yt-dlp.gui.conf）：\n\n{ex.Message}\n\n請確認程式所在資料夾具有讀寫權限。",
                "設定檔錯誤",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        string? downloadPath = loadedConfig?.DownloadPath;
        if (string.IsNullOrWhiteSpace(downloadPath))
            downloadPath = Path.GetDirectoryName(Environment.ProcessPath);
        tb_DownloadPath.Text = downloadPath;
        if (!string.IsNullOrEmpty(downloadPath))
            Helper.TryDeleteEmptyDirectory(Helper.GetTempDirectory(downloadPath));

        // 套用預設選項索引
        combo_MaxRes.SelectedIndex = 2;
        combo_VCodec.SelectedIndex = 0;
        combo_ACodec.SelectedIndex = 0;
        combo_ConvertCodec.SelectedIndex = 0;
        combo_ConvertBitrate.SelectedIndex = 2;
        UpdateAudioControlsState();
        UpdateUrlScrollBars();

        // 背景非同步比對遠端主程式 SHA-256
        _ = CheckForAppUpdateAsync();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_downloadCts is not null && e.CloseReason == CloseReason.UserClosing)
        {
            var confirm = M3MessageBox.Show(
                this,
                "目前正在進行下載或音訊轉檔，確定要中止作業並關閉程式嗎？",
                "確認關閉",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
            {
                e.Cancel = true;
                return;
            }
        }

        ProcessLog.EntryAdded -= OnProcessLogEntryAdded;
        ProcessLog.ActiveProcessChanged -= OnProcessLogActivityChanged;
        if (_logForm is { IsDisposed: false })
        {
            _logForm.Close();
            _logForm = null;
        }

        _progressIdleTimer.Stop();
        _progressIdleTimer.Dispose();
        _updateCheckCts?.Cancel();
        _updateCheckCts?.Dispose();
        _updateCheckCts = null;
        var badgeImg = iconBadgePic.Image;
        iconBadgePic.Image = null;
        badgeImg?.Dispose();
        _toolTip.Dispose();
        _downloadCts?.Cancel();
        YTDLP.AbortAll();
        base.OnFormClosing(e);
    }

    // ─── UI 事件處理 ─────────────────────────────────────────

    private void headerPanel_Paint(object? sender, PaintEventArgs e) =>
        M3Style.DrawBottomDivider(e.Graphics, headerPanel);

    private void btn_Console_Click(object? sender, EventArgs e)
    {
        _unreadLogAlert = LogKind.Normal;
        RefreshConsoleBadge();

        if (_logForm is { IsDisposed: false })
        {
            if (_logForm.WindowState == FormWindowState.Minimized)
                _logForm.WindowState = FormWindowState.Normal;
            _logForm.Activate();
            return;
        }

        _logForm = new fmLog();
        _logForm.FormClosed += (_, _) => _logForm = null;
        _logForm.Show(this);
    }

    private void OnProcessLogEntryAdded(LogEntry entry)
    {
        bool logVisible = _logForm is { IsDisposed: false, Visible: true };
        if (!logVisible)
        {
            if (entry.Kind == LogKind.Error)
                _unreadLogAlert = LogKind.Error;
            else if (entry.Kind == LogKind.Warning && _unreadLogAlert != LogKind.Error)
                _unreadLogAlert = LogKind.Warning;
        }

        this.RunOnUiThread(RefreshConsoleBadge);
    }

    private void OnProcessLogActivityChanged(string? _) =>
        this.RunOnUiThread(RefreshConsoleBadge);

    private void RefreshConsoleBadge()
    {
        if (IsDisposed) return;

        btn_Console.BadgeColor = _unreadLogAlert switch
        {
            LogKind.Error => M3Palette.Primary,
            LogKind.Warning => M3Palette.Amber,
            _ when !string.IsNullOrEmpty(ProcessLog.ActiveProcess) => Color.FromArgb(16, 185, 129),
            _ => Color.Empty
        };
    }

    /// <summary>強化 tb_URL 網址輸入體驗：滑鼠懸停外框、雙擊選整行、右鍵精準定位、智慧捲軸與 Ctrl+點擊開啟。</summary>
    private void ConfigureUrlInputBox()
    {
        tb_URL.HideSelection = false;

        void SetUrlHover(bool hovered)
        {
            if (_urlBoxHovered == hovered) return;
            _urlBoxHovered = hovered;
            UpdateUrlBoxVisualState();
        }

        tb_URL.MouseEnter += (_, _) => SetUrlHover(true);
        urlInputBox.MouseEnter += (_, _) => SetUrlHover(true);
        tb_URL.MouseLeave += (_, _) =>
        {
            tb_URL.Cursor = Cursors.IBeam;
            Point pt = urlInputBox.PointToClient(Cursor.Position);
            SetUrlHover(urlInputBox.ClientRectangle.Contains(pt));
        };
        urlInputBox.MouseLeave += (_, _) =>
        {
            Point pt = urlInputBox.PointToClient(Cursor.Position);
            SetUrlHover(tb_URL.Bounds.Contains(pt));
        };
        Deactivate += (_, _) => SetUrlHover(false);
        urlInputBox.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
                tb_URL.Focus();
        };

        // 智慧顯示垂直捲軸（以 Win32 ShowScrollBar 切換，避免觸發 RecreateHandle）
        tb_URL.HandleCreated += (_, _) => UpdateUrlScrollBars();
        tb_URL.TextChanged += (_, _) => UpdateUrlScrollBars();
        tb_URL.SizeChanged += (_, _) => UpdateUrlScrollBars();
        tb_URL.FontChanged += (_, _) => UpdateUrlScrollBars();

        // 右鍵點擊未反白區域時，先將游標移至點擊行以利「在瀏覽器開啟」與「提取為影片」精準命中
        tb_URL.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Right || tb_URL.TextLength == 0) return;

            int clickIdx = tb_URL.GetCharIndexFromPosition(e.Location);
            int selStart = tb_URL.SelectionStart;
            int selEnd = selStart + tb_URL.SelectionLength;
            if (tb_URL.SelectionLength == 0 || clickIdx < selStart || clickIdx > selEnd)
            {
                tb_URL.SelectionStart = clickIdx;
                tb_URL.SelectionLength = 0;
            }
        };

        // 雙擊直接選取該行完整網址（透過 BeginInvoke 避開 Win32 EDIT 預設斷詞選取覆蓋）
        tb_URL.MouseDoubleClick += (_, e) =>
        {
            if (e.Button != MouseButtons.Left || tb_URL.TextLength == 0) return;
            int clickIdx = tb_URL.GetCharIndexFromPosition(e.Location);
            tb_URL.BeginInvoke(() => SelectTrimmedLineAt(clickIdx));
        };

        // Ctrl + 左鍵點擊直接於瀏覽器開啟該行網址
        tb_URL.MouseClick += (_, e) =>
        {
            if (e.Button != MouseButtons.Left ||
                (ModifierKeys & Keys.Control) != Keys.Control ||
                tb_URL.SelectionLength > 0)
            {
                return;
            }

            int clickIdx = tb_URL.GetCharIndexFromPosition(e.Location);
            string? url = GetUrlAtCharIndex(clickIdx);
            if (url is not null)
                OpenUrlInBrowser(url);
        };

        // 按住 Ctrl 移至有效網址行上方時切換為手形游標提示可點擊開啟
        tb_URL.MouseMove += (_, e) => UpdateUrlHoverCursor(e.Location);
        tb_URL.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.ControlKey)
                UpdateUrlHoverCursor(tb_URL.PointToClient(Cursor.Position));
        };
        tb_URL.KeyUp += (_, e) =>
        {
            if (e.KeyCode == Keys.ControlKey)
                tb_URL.Cursor = Cursors.IBeam;
        };

        UpdateUrlBoxVisualState();
    }

    private void UpdateUrlBoxVisualState()
    {
        if (IsDisposed) return;

        Color bg = _urlBoxHovered ? M3Palette.Card : M3Palette.InputBg;
        Color border = _urlBoxHovered ? M3Palette.Primary : M3Palette.Border;
        float borderW = _urlBoxHovered ? 1.5f : 1f;

        if (urlInputBox.CardBackColor != bg)
            urlInputBox.CardBackColor = bg;
        if (tb_URL.BackColor != bg)
            tb_URL.BackColor = bg;
        if (urlInputBox.BorderColor != border)
            urlInputBox.BorderColor = border;
        if (Math.Abs(urlInputBox.BorderWidth - borderW) > 0.01f)
            urlInputBox.BorderWidth = borderW;
    }

    private void UpdateUrlScrollBars()
    {
        if (_updatingUrlScrollBar || IsDisposed || !tb_URL.IsHandleCreated) return;

        _updatingUrlScrollBar = true;
        try
        {
            int lineHeight = Math.Max(1, tb_URL.Font.Height);
            int visibleLines = Math.Max(1, tb_URL.ClientSize.Height / lineHeight);
            int totalLines = tb_URL.TextLength == 0 ? 1 : tb_URL.GetLineFromCharIndex(tb_URL.TextLength) + 1;
            M3Style.SetVerticalScrollBarVisible(tb_URL.Handle, totalLines > visibleLines);
        }
        finally
        {
            _updatingUrlScrollBar = false;
        }
    }

    private void UpdateUrlHoverCursor(Point clientPos)
    {
        bool showHand = (ModifierKeys & Keys.Control) == Keys.Control &&
                        tb_URL.ClientRectangle.Contains(clientPos) &&
                        GetUrlAtCharIndex(tb_URL.GetCharIndexFromPosition(clientPos)) is not null;
        Cursor desired = showHand ? Cursors.Hand : Cursors.IBeam;
        if (tb_URL.Cursor != desired)
            tb_URL.Cursor = desired;
    }

    private void SelectTrimmedLineAt(int charIndex)
    {
        if (IsDisposed || tb_URL.TextLength == 0) return;
        if (!TryGetTrimmedLineRange(charIndex, out int start, out int length))
            return;

        tb_URL.Select(start, length);
    }

    private bool TryGetTrimmedLineRange(int charIndex, out int start, out int length)
    {
        start = 0;
        length = 0;
        string text = tb_URL.Text;
        if (string.IsNullOrEmpty(text)) return false;

        int clamped = Math.Clamp(charIndex, 0, text.Length);
        int lineIdx = tb_URL.GetLineFromCharIndex(clamped);
        int lineStart = tb_URL.GetFirstCharIndexFromLine(lineIdx);
        if (lineStart < 0 || lineStart >= text.Length) return false;

        int lineEnd = lineStart;
        while (lineEnd < text.Length && text[lineEnd] is not ('\r' or '\n'))
            lineEnd++;

        while (lineStart < lineEnd && char.IsWhiteSpace(text[lineStart]))
            lineStart++;
        while (lineEnd > lineStart && char.IsWhiteSpace(text[lineEnd - 1]))
            lineEnd--;

        if (lineEnd <= lineStart) return false;

        start = lineStart;
        length = lineEnd - lineStart;
        return true;
    }

    private string? GetUrlAtCharIndex(int charIndex)
    {
        if (!TryGetTrimmedLineRange(charIndex, out int start, out int length))
            return null;

        ReadOnlySpan<char> slice = tb_URL.Text.AsSpan(start, length);
        return slice.IsHttpUrl() ? slice.ToString() : null;
    }

    private void ReplaceLineWithText(int charIndex, string replacement)
    {
        if (!TryGetTrimmedLineRange(charIndex, out int start, out int length))
            return;

        tb_URL.Select(start, length);
        tb_URL.SelectedText = replacement;
        tb_URL.Select(start, replacement.Length);
    }

    /// <summary>動態組裝網址輸入框的 M3 Expressive 右鍵選單（依剪貼簿與游標狀態顯示智慧貼上與開啟項目）。</summary>
    private IReadOnlyList<M3ContextMenuItem> BuildUrlContextMenu()
    {
        bool hasSelection = tb_URL.SelectionLength > 0;
        bool hasText = !string.IsNullOrWhiteSpace(tb_URL.Text);
        string? clipboardText = TryGetClipboardText();
        bool hasClipboardText = !string.IsNullOrEmpty(clipboardText);
        YouTubeUrlSet ytClipboard = hasClipboardText ? clipboardText!.ExtractYouTubeUrls() : YouTubeUrlSet.Empty;

        int activeCharIndex = tb_URL.SelectionStart;
        string? activeUrl = GetActiveUrlFromInput();
        string? extractableVideoUrl = null;
        if (TryGetTrimmedLineRange(activeCharIndex, out int lineStart, out int lineLen))
        {
            ReadOnlySpan<char> lineSpan = tb_URL.Text.AsSpan(lineStart, lineLen);
            if (lineSpan.TryParseYouTubeUrl(out string? vidUrl, out string? listUrl) &&
                vidUrl is not null && listUrl is not null)
            {
                extractableVideoUrl = vidUrl;
            }
        }

        List<M3ContextMenuItem> items =
        [
            new("剪下", () => tb_URL.Cut(), "Ctrl+X", Enabled: hasSelection),
            new("複製", () => tb_URL.Copy(), "Ctrl+C", Enabled: hasSelection),
            new("貼上", () => tb_URL.Paste(), "Ctrl+V", Enabled: hasClipboardText),
        ];

        if (ytClipboard.HasVideos || ytClipboard.HasPlaylists)
        {
            items.Add(M3ContextMenuItem.Separator);
            if (ytClipboard.HasVideos)
            {
                string label = ytClipboard.Videos.Count > 1
                    ? $"貼上影片 ({ytClipboard.Videos.Count})"
                    : "貼上影片";
                items.Add(new(label, () => InsertOrAppendUrls(ytClipboard.Videos)));
            }
            if (ytClipboard.HasPlaylists)
            {
                string label = ytClipboard.Playlists.Count > 1
                    ? $"貼上播放清單 ({ytClipboard.Playlists.Count})"
                    : "貼上播放清單";
                items.Add(new(label, () => InsertOrAppendUrls(ytClipboard.Playlists)));
            }
        }

        items.Add(M3ContextMenuItem.Separator);
        if (extractableVideoUrl is not null)
        {
            string targetVideoUrl = extractableVideoUrl;
            items.Add(new("提取為影片", () => ReplaceLineWithText(activeCharIndex, targetVideoUrl)));
        }
        items.Add(new("在瀏覽器開啟", () => OpenUrlInBrowser(activeUrl!), "Ctrl+Click", Enabled: activeUrl is not null));
        items.Add(new("清空全部", () => tb_URL.Clear(), Enabled: hasText, IsDanger: true));

        return items;
    }

    private static string? TryGetClipboardText()
    {
        try
        {
            return Clipboard.ContainsText() ? Clipboard.GetText() : null;
        }
        catch
        {
            return null;
        }
    }

    private void InsertOrAppendUrls(IReadOnlyList<string> urls)
    {
        string joined = string.Join(Environment.NewLine, urls);
        if (tb_URL.SelectionLength > 0)
            tb_URL.SelectedText = joined;
        else
            AppendUrlText(joined);
    }

    private void AppendUrlText(string text)
    {
        if (string.IsNullOrWhiteSpace(tb_URL.Text))
        {
            tb_URL.Text = text;
            tb_URL.SelectionStart = tb_URL.TextLength;
        }
        else
        {
            string prefix = tb_URL.Text.EndsWith('\n') ? string.Empty : Environment.NewLine;
            tb_URL.AppendText(prefix + text);
        }
    }

    private string? GetActiveUrlFromInput()
    {
        if (tb_URL.SelectionLength > 0)
        {
            ReadOnlySpan<char> sel = tb_URL.SelectedText.AsSpan().Trim();
            if (sel.IsHttpUrl())
                return sel.ToString();
        }

        return GetUrlAtCharIndex(tb_URL.SelectionStart);
    }

    private void OpenUrlInBrowser(string url)
    {
        try
        {
            Helper.OpenWithShell(url);
        }
        catch (Exception ex)
        {
            M3MessageBox.Show(this, $"無法開啟影片網址：\n\n{ex.Message}", "開啟失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void tb_DownloadPath_MouseClick(object? sender, MouseEventArgs e) =>
        BrowseDownloadFolder();

    private void btn_Abort_Click(object? sender, EventArgs e)
    {
        _downloadCts?.Cancel();
        YTDLP.AbortAll();
    }

    private void btn_Update_Click(object? sender, EventArgs e)
    {
        if (_downloadCts is not null)
        {
            M3MessageBox.Show(
                this,
                "目前正在進行下載或轉檔作業，請先等待完成或按 ABORT 中止後再執行更新。",
                "下載進行中",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        using var fm = new fmUpdate(_appUpdateAvailable);
        fm.ShowDialog(this);
        if (fm.PendingCoreUpdate)
        {
            using var binForm = new fmBinary { StartPosition = FormStartPosition.CenterParent };
            if (binForm.ShowDialog(this) == DialogResult.OK)
                ProcessLog.AppendSystem("核心執行檔已就地更新完成（免重啟）。", LogKind.Success);
        }
    }

    private async void btn_Download_Click(object? sender, EventArgs e)
    {
        string[] urls = [.. tb_URL.Lines.Select(l => l.Trim()).Where(l => !string.IsNullOrEmpty(l))];
        if (urls.Length == 0)
        {
            M3MessageBox.Show(this, "請先輸入至少一個影片網址。", "尚未輸入網址", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var options = GetOptions();
        if (string.IsNullOrWhiteSpace(options.DownloadPath))
        {
            M3MessageBox.Show(this, "請先選擇有效的下載資料夾。", "下載路徑無效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Directory.CreateDirectory(options.DownloadPath);
        }
        catch (Exception ex)
        {
            M3MessageBox.Show(this, $"無法建立或存取下載資料夾：\n{options.DownloadPath}\n\n{ex.Message}", "下載路徑無效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var currentConfig = YTDLPConfig.EnsureAndLoad();
            if (currentConfig.UseCookies && !File.Exists(YTDLPConfig.CookiesPath))
            {
                M3MessageBox.Show(
                    this,
                    $"已於進階設定啟用 cookies.txt，但在程式目錄找不到檔案：\n{YTDLPConfig.CookiesPath}\n\n請先匯出 cookies.txt 放置於程式目錄，或至 OPTION 關閉此選項。",
                    "找不到 cookies.txt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
        }
        catch (Exception ex)
        {
            M3MessageBox.Show(this, $"無法讀取設定檔（yt-dlp.gui.conf）：\n\n{ex.Message}", "設定檔錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Interlocked.Increment(ref _thumbnailGeneration);
        SetThumbnailImage(null);
        _lastProgressUiTick = 0;
        _isDownloading = true;
        _progressIdleTimer.Stop();
        progressBarDownload.Value = 0;
        ApplyProgressUi("0%", "0.0 MiB", "0.0 MiB/s", "00:00", reveal: true, stage: ProgressStage.Download);
        SetCardsWaveActive(true);

        // Progress<T> 已自動封送至 UI 執行緒，搭配 45ms 節流避免高頻進度造成介面重繪負擔
        var progress = new Progress<DownloadProgress>(p =>
        {
            if (IsDisposed) return;
            long now = Environment.TickCount64;
            bool isPriority =
                p.Stage != _currentProgressStage ||
                p.Progress is "0%" or "0.0%" or "100%" or "100.0%" ||
                p.Progress.EndsWith(" 0.0%", StringComparison.Ordinal) ||
                p.Progress.EndsWith(" 100%", StringComparison.Ordinal) ||
                (string.IsNullOrEmpty(p.Progress) && !string.IsNullOrEmpty(p.Size));
            if (!isPriority && now - _lastProgressUiTick < ProgressThrottleMs)
                return;

            _lastProgressUiTick = now;
            ApplyProgressUi(p.Progress, p.Size, p.Speed, p.Eta, preserveMissing: true, reveal: true, stage: p.Stage);
        });

        btn_Download.Enabled = false;

        _downloadCts?.Dispose();
        _downloadCts = new CancellationTokenSource();
        var ct = _downloadCts.Token;

        try
        {
            foreach (string line in urls)
            {
                ct.ThrowIfCancellationRequested();

                label_Title.Text = "正在解析影片資訊...";
                label_Title.Tag = null;
                _toolTip.RemoveToolTip(label_Title);
                progressBarDownload.Value = 0;

                await YTDLP.DownloadAsync(
                    line,
                    options,
                    progress,
                    onItemStarted: info =>
                    {
                        if (IsDisposed || ct.IsCancellationRequested) return;
                        int gen = Interlocked.Increment(ref _thumbnailGeneration);
                        Size previewSize = pictureBox1.ClientSize;
                        _ = LoadThumbnailAsync(info, previewSize, gen, ct);

                        this.RunOnUiThread(() =>
                        {
                            _lastProgressUiTick = 0;
                            label_Title.Text = info.DisplayTitle;
                            label_Title.Tag = info.EffectiveUrl;
                            if (!string.IsNullOrWhiteSpace(info.EffectiveUrl))
                                _toolTip.SetToolTip(label_Title, info.EffectiveUrl, "點擊以瀏覽器開啟原始網址");
                            else
                                _toolTip.RemoveToolTip(label_Title);
                            progressBarDownload.Value = 0;
                            ApplyProgressUi("0%", "0.0 MiB", "0.0 MiB/s", "00:00", reveal: true, stage: ProgressStage.Download);
                        });
                    },
                    ct);

                progressBarDownload.Value = 100;
                statProgress.ValueText = "完成";
                NotifyProgressActivity();
            }
        }
        catch (OperationCanceledException)
        {
            ApplyProgressUi("已中止", string.Empty, "0.0 MiB/s", "00:00", preserveMissing: true, reveal: true, stage: _currentProgressStage);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                M3MessageBox.Show(this, $"下載過程發生錯誤：\n\n{ex.Message}", "下載錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _isDownloading = false;
            SetCardsWaveActive(false);
            _downloadCts?.Dispose();
            _downloadCts = null;
            if (!IsDisposed)
            {
                btn_Download.Enabled = true;
                if (_progressIndicatorsVisible)
                {
                    _progressIdleTimer.Stop();
                    _progressIdleTimer.Start();
                }
            }
        }
    }

    // ─── 核心邏輯與輔助方法 ──────────────────────────────────

    /// <summary>同步音訊頁各控制項啟用狀態（BEST 停用響度正規化與位元率；FLAC 無損停用位元率）。</summary>
    private void UpdateAudioControlsState()
    {
        // 0: BEST, 1: M4A, 2: MP3, 3: FLAC
        int codecIdx = combo_ConvertCodec.SelectedIndex;
        bool isBest = codecIdx == 0;

        if (isBest && sw_NormalizeLoudness.Checked)
            sw_NormalizeLoudness.Checked = false;
        lblNormalizeLoudness.Enabled = !isBest;
        sw_NormalizeLoudness.Enabled = !isBest;

        bool enableBitrate = codecIdx is 1 or 2;
        label11.Enabled = enableBitrate;
        combo_ConvertBitrate.Enabled = enableBitrate;
    }

    private DownloadOptions GetOptions() => new(
        DownloadPath: tb_DownloadPath.Text.Trim(),
        TabIndex: _lastContentTabIndex,
        VideoCustom: cardCustom.Selected,
        VideoMaxRes: combo_MaxRes.Text.TrimEnd('P'),
        VideoCodec: combo_VCodec.Text.ToLowerInvariant(),
        AudioCodec: combo_ACodec.Text.ToLowerInvariant(),
        UseMkv: sw_UseMkv.Checked,
        ConvertFormat: combo_ConvertCodec.Text.ToLowerInvariant(),
        ConvertBitrate: combo_ConvertBitrate.Text,
        SplitChapters: sw_SplitChapters.Checked,
        NormalizeLoudness: sw_NormalizeLoudness.Checked);

    private void BrowseDownloadFolder()
    {
        using var fbd = new FolderBrowserDialog();
        if (Directory.Exists(tb_DownloadPath.Text))
            fbd.InitialDirectory = tb_DownloadPath.Text;

        if (fbd.ShowDialog() == DialogResult.OK)
        {
            tb_DownloadPath.Text = fbd.SelectedPath;
            try
            {
                var cfg = YTDLPConfig.EnsureAndLoad();
                cfg.DownloadPath = fbd.SelectedPath;
                cfg.Save();
            }
            catch (Exception ex)
            {
                M3MessageBox.Show(this, $"已切換下載資料夾，但無法儲存設定：\n\n{ex.Message}", "儲存設定失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private async Task CheckForAppUpdateAsync()
    {
#if DEBUG
        if (Debugger.IsAttached)
            return;
#endif
        _updateCheckCts?.Cancel();
        _updateCheckCts?.Dispose();
        _updateCheckCts = new CancellationTokenSource();
        var ct = _updateCheckCts.Token;

        bool? hasUpdate = await fmUpdate.CheckAppUpdateAvailableAsync(ct);
        if (IsDisposed || ct.IsCancellationRequested)
            return;

        _appUpdateAvailable = hasUpdate;
        if (hasUpdate != true)
            return;

        await InvokeAsync(() =>
        {
            if (IsDisposed) return;
            btn_TopUpdate.Size = new Size(this.ScalePx(108), this.ScalePx(36));
            btn_TopUpdate.Text = "有新版本";
            btn_TopUpdate.HighlightPulse = true;
            _toolTip.SetToolTip(
                btn_TopUpdate,
                "點擊下載並更新到最新版本",
                "有新版本可用",
                btn_TopUpdate.PulseDotColor);
        }, ct);
    }

    /// <summary>非同步串流下載縮圖並於背景直接縮放至預覽框實際像素尺寸，降低常駐 GDI+ 記憶體並防止舊縮圖覆蓋新縮圖。</summary>
    private async Task LoadThumbnailAsync(YTDLP.Info info, Size targetSize, int generation, CancellationToken ct)
    {
        List<string> candidates = [];
        if (!string.IsNullOrWhiteSpace(info.Id))
        {
            candidates.Add($"https://i.ytimg.com/vi/{info.Id}/maxresdefault.jpg");
            candidates.Add($"https://i.ytimg.com/vi/{info.Id}/hqdefault.jpg");
        }
        if (!string.IsNullOrWhiteSpace(info.Thumbnail) && !info.Thumbnail.Contains(".webp", StringComparison.OrdinalIgnoreCase))
            candidates.Add(info.Thumbnail);
        if (!string.IsNullOrWhiteSpace(info.Thumbnail) && !candidates.Contains(info.Thumbnail))
            candidates.Add(info.Thumbnail);

        int maxW = targetSize.Width > 0 ? targetSize.Width : 480;
        int maxH = targetSize.Height > 0 ? targetSize.Height : 270;

        foreach (string url in candidates)
        {
            if (ct.IsCancellationRequested || generation != Volatile.Read(ref _thumbnailGeneration))
                return;

            try
            {
                await using Stream netStream = await Helper.SharedHttpClient.GetStreamAsync(url, ct).ConfigureAwait(false);
                using var ms = new MemoryStream();
                await netStream.CopyToAsync(ms, ct).ConfigureAwait(false);
                if (ct.IsCancellationRequested || generation != Volatile.Read(ref _thumbnailGeneration))
                    return;

                ms.Position = 0;
                using var srcImg = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: false);

                // 依預覽框實際像素大小等比縮放（保留 Center-Crop 所需最小覆蓋尺寸），避免常駐數 MB 原始大圖
                float scale = Math.Min(1f, Math.Max((float)maxW / srcImg.Width, (float)maxH / srcImg.Height));
                int outW = Math.Max(1, (int)MathF.Round(srcImg.Width * scale));
                int outH = Math.Max(1, (int)MathF.Round(srcImg.Height * scale));

                bool transferred = false;
                var bmp = new Bitmap(outW, outH, PixelFormat.Format32bppPArgb);
                try
                {
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(srcImg, 0, 0, outW, outH);
                    }

                    if (ct.IsCancellationRequested || IsDisposed || generation != Volatile.Read(ref _thumbnailGeneration))
                        return;

                    await InvokeAsync(() =>
                    {
                        if (IsDisposed || generation != Volatile.Read(ref _thumbnailGeneration))
                            return;
                        SetThumbnailImage(bmp);
                        transferred = true;
                    }, ct).ConfigureAwait(false);
                    return;
                }
                finally
                {
                    if (!transferred)
                        bmp.Dispose();
                }
            }
            catch
            {
                // 失敗時自動嘗試下一組備援縮圖網址
            }
        }
    }

    private void SetThumbnailImage(Image? newImage)
    {
        if (IsDisposed)
        {
            newImage?.Dispose();
            return;
        }

        var old = pictureBox1.Image;
        pictureBox1.Image = newImage;
        pictureBox1.Invalidate();
        old?.Dispose();
    }

    /// <summary>同步啟停 4 張狀態小卡的從左到右連續波浪動畫。</summary>
    private void SetCardsWaveActive(bool active)
    {
        if (active)
            M3StatCard.ResetWaveClock();

        foreach (M3StatCard card in (ReadOnlySpan<M3StatCard>)[statSize, statSpeed, statProgress, statEta])
            card.IsWaveActive = active;
    }

    /// <summary>有下載狀態更新時喚醒進度條與 4 張小卡（依序錯開進場）；非下載期間才啟動 8 秒閒置自動收合。</summary>
    private void NotifyProgressActivity()
    {
        if (IsDisposed) return;

        _progressIdleTimer.Stop();
        if (!_isDownloading)
            _progressIdleTimer.Start();

        if (_progressIndicatorsVisible)
            return;

        _progressIndicatorsVisible = true;
        progressBarDownload.SetRevealed(true, delayMs: 0);
        ReadOnlySpan<M3StatCard> cards = [statSize, statSpeed, statProgress, statEta];
        for (int i = 0; i < cards.Length; i++)
            cards[i].SetRevealed(true, delayMs: 160 + i * 130);
    }

    /// <summary>隱藏進度條與 4 張小卡（退場時小卡先淡出下沉，160ms 後進度條收合）。</summary>
    private void HideProgressIndicators(bool immediate = false)
    {
        if (IsDisposed) return;

        _progressIdleTimer.Stop();
        if (!immediate && !_progressIndicatorsVisible)
            return;

        _progressIndicatorsVisible = false;
        foreach (M3StatCard card in (ReadOnlySpan<M3StatCard>)[statSize, statSpeed, statProgress, statEta])
            card.SetRevealed(false, delayMs: 0, immediate: immediate);
        progressBarDownload.SetRevealed(false, delayMs: immediate ? 0 : 160, immediate: immediate);
    }

    /// <summary>依目前階段（yt-dlp 下載 vs. FFmpeg 轉檔／正規化）切換進度條與 4 張小卡的配色與說明文字。</summary>
    private void ApplyProgressStageTheme(ProgressStage stage)
    {
        if (stage == _currentProgressStage)
            return;

        _currentProgressStage = stage;
        bool isFfmpeg = stage is ProgressStage.Transcode or ProgressStage.Normalize;

        Color accent = isFfmpeg ? M3Palette.Amber : M3Palette.Primary;
        Color surface = isFfmpeg ? M3Palette.AmberTonal : M3Palette.PrimaryTonal;
        Color pulse = isFfmpeg ? M3Palette.AmberTonalPulse : M3Palette.PrimaryTonalPulse;
        Color border = isFfmpeg ? M3Palette.AmberBorder : M3Palette.PrimaryBorder;

        progressBarDownload.TrackColor = surface;
        progressBarDownload.FillColor = accent;

        statSize.Caption = isFfmpeg ? "輸出大小" : "檔案大小";
        statSpeed.Caption = isFfmpeg ? "轉檔速度" : "下載速度";
        statProgress.Caption = stage switch
        {
            ProgressStage.Normalize => "正規化進度",
            ProgressStage.Transcode => "轉檔進度",
            _ => "下載進度"
        };
        statEta.Caption = "剩餘時間";

        foreach (M3StatCard card in (ReadOnlySpan<M3StatCard>)[statSize, statSpeed, statProgress, statEta])
        {
            card.SurfaceColor = surface;
            card.PulseColor = pulse;
            card.BorderColor = border;
            card.AccentColor = accent;
        }
    }

    private void ApplyProgressUi(
        string progress,
        string size,
        string speed,
        string eta,
        bool preserveMissing = false,
        bool reveal = true,
        ProgressStage stage = ProgressStage.Download)
    {
        ApplyProgressStageTheme(stage);

        void ApplyCard(M3StatCard card, string value)
        {
            if (!string.IsNullOrEmpty(value))
                card.ValueText = value;
            else if (!preserveMissing)
                card.ValueText = "-";
        }

        // yt-dlp 切換串流或分片間隙可能短暫回報空值，preserveMissing 為 true 時保留上一筆有效值避免閃爍成 "-"
        ApplyCard(statProgress, progress);
        ApplyCard(statSize, size);
        ApplyCard(statSpeed, speed);
        ApplyCard(statEta, eta);

        if (progress.EndsWith('%'))
        {
            int sep = progress.LastIndexOf(' ');
            ReadOnlySpan<char> pctNum = sep >= 0
                ? progress.AsSpan(sep + 1, progress.Length - sep - 2)
                : progress.AsSpan(0, progress.Length - 1);

            if (double.TryParse(pctNum, NumberStyles.Float, CultureInfo.InvariantCulture, out double pct))
            {
                int rounded = Math.Clamp((int)Math.Round(pct), 0, 100);
                progressBarDownload.Value = rounded;
                if (rounded >= 100 && string.IsNullOrEmpty(eta))
                    statEta.ValueText = "00:00";
            }
        }

        if (reveal && (!string.IsNullOrEmpty(progress) || !string.IsNullOrEmpty(size) || !string.IsNullOrEmpty(speed) || !string.IsNullOrEmpty(eta)))
            NotifyProgressActivity();
    }
}
