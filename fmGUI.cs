using System.Diagnostics;
using System.Globalization;
using YTDLPGUI.Controls;
using YTDLPGUI.Utils;

namespace YTDLPGUI;

/// <summary>主程式視窗：負責網址管理、影片／音訊下載選項、即時進度顯示與自動更新檢查。</summary>
public partial class fmGUI : Form
{
    private const long ProgressThrottleMs = 45;

    private readonly M3ToolTip _toolTip = new();
    private CancellationTokenSource? _downloadCts;
    private CancellationTokenSource? _updateCheckCts;
    private bool? _appUpdateAvailable;
    private int _lastContentTabIndex;
    private int _thumbnailGeneration;
    private long _lastProgressUiTick;

    public fmGUI()
    {
        InitializeComponent();
        Icon = Properties.Resources.main;
        if (Icon is not null)
        {
            using var badgeIcon = new Icon(Icon, 96, 96);
            iconBadgePic.Image = badgeIcon.ToBitmap();
        }

        // 無框視窗按鈕與標題列拖曳
        btn_Minimize.Click += (_, _) => WindowState = FormWindowState.Minimized;
        btn_Close.Click += (_, _) => Close();
        M3Style.EnableWindowDrag(this, headerPanel, headerLayout, brandRow, iconBadge, iconBadgePic, labelAppTitle);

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

        // 音訊格式、位元率與響度正規化連動
        combo_ConvertCodec.SelectedIndexChanged += (_, _) => UpdateAudioControlsState();
        sw_NormalizeLoudness.CheckedChanged += (_, _) => UpdateAudioControlsState();
        UpdateAudioControlsState();

        // 下載資料夾操作
        btn_OpenFolder.Click += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(tb_DownloadPath.Text) && Directory.Exists(tb_DownloadPath.Text))
                Process.Start("explorer.exe", tb_DownloadPath.Text);
        };
        btn_ChangeFolder.Click += (_, _) => BrowseDownloadFolder();

        // 點擊標題以預設瀏覽器開啟原影片網址
        label_Title.MouseClick += (_, _) =>
        {
            string? tag = label_Title.Tag?.ToString();
            if (!string.IsNullOrEmpty(tag))
                Process.Start(new ProcessStartInfo(tag) { UseShellExecute = true });
        };

        // M3 Expressive 提示文字
        _toolTip.SetToolTip(btn_TopUpdate, "檢查主程式與核心工具更新");
        _toolTip.SetToolTip(btn_Minimize, "縮小視窗");
        _toolTip.SetToolTip(btn_Close, "關閉程式");
        _toolTip.SetToolTip(btn_Paste, "貼上剪貼簿的網址");
        _toolTip.SetToolTip(btn_OpenFolder, "開啟下載資料夾");
        _toolTip.SetToolTip(btn_ChangeFolder, "選擇下載位置");
        _toolTip.SetToolTip(sw_UseMkv, "相容所有畫質與字幕，適合保存原始格式", "MKV 封裝");
        _toolTip.SetToolTip(combo_ConvertCodec, "BEST／M4A／OPUS 會優先保留原音質不重新轉檔", "輸出格式");
        _toolTip.SetToolTip(sw_SplitChapters, "依影片章節自動切成多首獨立音檔", "按章節分割");
        _toolTip.SetToolTip(sw_NormalizeLoudness, "自動平衡音量大小，避免忽大忽小（BEST 時停用）", "響度正規化");
    }

    // ─── 生命週期 ────────────────────────────────────────────

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        M3Style.ApplyRoundedWindow(this);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (!IsDisposed)
            Helper.EnsureWindowsLongPathsEnabled(this);
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        M3Style.FitToWorkingArea(this);
        Invalidate(true);
    }

    private void fmGUI_Load(object? sender, EventArgs e)
    {
        M3Style.FitToWorkingArea(this, recenter: true);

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

        // 確保 yt-dlp.gui.conf 已初始化
        YTDLPConfig.EnsureAndLoad();

        // 還原下載資料夾設定
        string? downloadPath = Properties.Settings.Default.DownloadPath;
        if (string.IsNullOrEmpty(downloadPath))
            downloadPath = Path.GetDirectoryName(Environment.ProcessPath);
        tb_DownloadPath.Text = downloadPath;

        // 套用預設選項索引
        combo_MaxRes.SelectedIndex = 2;
        combo_VCodec.SelectedIndex = 0;
        combo_ACodec.SelectedIndex = 0;
        combo_ConvertCodec.SelectedIndex = 0;
        combo_ConvertBitrate.SelectedIndex = 2;
        UpdateAudioControlsState();

        // 背景非同步比對遠端主程式 SHA-256
        _ = CheckForAppUpdateAsync();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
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

    private void btn_Paste_Click(object? sender, EventArgs e)
    {
        if (!Clipboard.ContainsText()) return;
        string text = Clipboard.GetText().Trim();
        if (string.IsNullOrEmpty(text)) return;

        if (string.IsNullOrWhiteSpace(tb_URL.Text))
            tb_URL.Text = text;
        else
            tb_URL.AppendText(Environment.NewLine + text);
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
        using var fm = new fmUpdate(_appUpdateAvailable);
        fm.ShowDialog(this);
    }

    private async void btn_Download_Click(object? sender, EventArgs e)
    {
        Interlocked.Increment(ref _thumbnailGeneration);
        SetThumbnailImage(null);
        _lastProgressUiTick = 0;
        ApplyProgressUi("0%", "0.0 MiB", "0.0 MiB/s", "00:00");
        progressBarDownload.Value = 0;

        var options = GetOptions();

        // Progress<T> 已自動封送至 UI 執行緒，搭配 45ms 節流避免高頻進度造成介面重繪負擔
        var progress = new Progress<DownloadProgress>(p =>
        {
            if (IsDisposed) return;
            long now = Environment.TickCount64;
            bool isFinal = p.Progress is "100%" or "100.0%";
            if (!isFinal && now - _lastProgressUiTick < ProgressThrottleMs)
                return;

            _lastProgressUiTick = now;
            ApplyProgressUi(p.Progress, p.Size, p.Speed, p.Eta, preserveMissing: true);
        });

        btn_Download.Enabled = false;

        _downloadCts?.Dispose();
        _downloadCts = new CancellationTokenSource();
        var ct = _downloadCts.Token;

        try
        {
            foreach (string rawLine in tb_URL.Lines)
            {
                ct.ThrowIfCancellationRequested();

                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;

                label_Title.Text = "正在解析影片資訊...";
                label_Title.Tag = null;
                progressBarDownload.Value = 0;

                await YTDLP.DownloadAsync(
                    line,
                    options,
                    progress,
                    onItemStarted: info =>
                    {
                        if (IsDisposed || ct.IsCancellationRequested) return;
                        int gen = Interlocked.Increment(ref _thumbnailGeneration);
                        _ = LoadThumbnailAsync(info, gen, ct);

                        this.RunOnUiThread(() =>
                        {
                            _lastProgressUiTick = 0;
                            label_Title.Text = info.DisplayTitle;
                            label_Title.Tag = info.EffectiveUrl;
                            progressBarDownload.Value = 0;
                            ApplyProgressUi("0%", "0.0 MiB", "0.0 MiB/s", "00:00");
                        });
                    },
                    ct);

                progressBarDownload.Value = 100;
                statProgress.ValueText = "完成";
            }
        }
        catch (OperationCanceledException)
        {
            UpdateProgress("已中止", speed: "0.0 MiB/s", eta: "00:00", preserveMissing: true);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                M3MessageBox.Show(this, $"下載過程發生錯誤：\n\n{ex.Message}", "下載錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            _downloadCts?.Dispose();
            _downloadCts = null;
            if (!IsDisposed)
                btn_Download.Enabled = true;
        }
    }

    // ─── 核心邏輯與輔助方法 ──────────────────────────────────

    /// <summary>同步音訊頁各控制項啟用狀態（BEST 停用響度正規化與位元率；OPUS 僅響度正規化時啟用位元率）。</summary>
    private void UpdateAudioControlsState()
    {
        // 0: BEST, 1: M4A, 2: OPUS, 3: MP3, 4: FLAC
        int codecIdx = combo_ConvertCodec.SelectedIndex;
        bool isBest = codecIdx == 0;

        if (isBest && sw_NormalizeLoudness.Checked)
            sw_NormalizeLoudness.Checked = false;
        lblNormalizeLoudness.Enabled = !isBest;
        sw_NormalizeLoudness.Enabled = !isBest;

        bool enableBitrate = codecIdx is 1 or 3 || (codecIdx == 2 && sw_NormalizeLoudness.Checked);
        label11.Enabled = enableBitrate;
        combo_ConvertBitrate.Enabled = enableBitrate;
    }

    private DownloadOptions GetOptions() => new(
        DownloadPath: tb_DownloadPath.Text.Trim(),
        TabIndex: _lastContentTabIndex,
        VideoDefault: cardDefault.Selected,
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
            Properties.Settings.Default.DownloadPath = fbd.SelectedPath;
            Properties.Settings.Default.Save();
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

        this.RunOnUiThread(() =>
        {
            btn_TopUpdate.Text = "有新版本";
            btn_TopUpdate.HighlightPulse = true;
            _toolTip.SetToolTip(
                btn_TopUpdate,
                "點擊下載並更新到最新版本",
                "有新版本可用",
                btn_TopUpdate.PulseDotColor);
        });
    }

    /// <summary>非同步下載並顯示預覽縮圖，透過版本號防止播放清單快速換曲時舊縮圖覆蓋新縮圖。</summary>
    private async Task LoadThumbnailAsync(YTDLP.Info info, int generation, CancellationToken ct)
    {
        List<string> candidates = [];
        if (!string.IsNullOrWhiteSpace(info.Thumbnail) && !info.Thumbnail.Contains(".webp", StringComparison.OrdinalIgnoreCase))
            candidates.Add(info.Thumbnail);
        if (!string.IsNullOrWhiteSpace(info.Id))
        {
            candidates.Add($"https://i.ytimg.com/vi/{info.Id}/maxresdefault.jpg");
            candidates.Add($"https://i.ytimg.com/vi/{info.Id}/hqdefault.jpg");
        }
        if (!string.IsNullOrWhiteSpace(info.Thumbnail) && !candidates.Contains(info.Thumbnail))
            candidates.Add(info.Thumbnail);

        foreach (string url in candidates)
        {
            if (ct.IsCancellationRequested || generation != Volatile.Read(ref _thumbnailGeneration))
                return;

            try
            {
                byte[] bytes = await Helper.SharedHttpClient.GetByteArrayAsync(url, ct).ConfigureAwait(false);
                if (ct.IsCancellationRequested || generation != Volatile.Read(ref _thumbnailGeneration))
                    return;

                using var ms = new MemoryStream(bytes);
                using var tempImg = Image.FromStream(ms);
                var bmp = new Bitmap(tempImg);

                if (ct.IsCancellationRequested || IsDisposed || generation != Volatile.Read(ref _thumbnailGeneration))
                {
                    bmp.Dispose();
                    return;
                }

                this.RunOnUiThread(() =>
                {
                    if (generation != Volatile.Read(ref _thumbnailGeneration))
                    {
                        bmp.Dispose();
                        return;
                    }
                    SetThumbnailImage(bmp);
                });
                return;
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

    /// <summary>從任意執行緒更新下載狀態小卡與進度條。</summary>
    public void UpdateProgress(string progress = "", string size = "", string speed = "", string eta = "", bool preserveMissing = false) =>
        this.RunOnUiThread(() => ApplyProgressUi(progress, size, speed, eta, preserveMissing));

    private void ApplyProgressUi(string progress, string size, string speed, string eta, bool preserveMissing = false)
    {
        if (!string.IsNullOrEmpty(progress))
            statProgress.ValueText = progress;
        else if (!preserveMissing)
            statProgress.ValueText = "-";

        if (!string.IsNullOrEmpty(size))
            statSize.ValueText = size;
        else if (!preserveMissing)
            statSize.ValueText = "-";

        // yt-dlp 切換串流或分片間隙可能短暫回報 Unknown B/s / NA，此時保留上一筆有效速度避免閃爍成 "-"
        if (!string.IsNullOrEmpty(speed))
            statSpeed.ValueText = speed;
        else if (!preserveMissing)
            statSpeed.ValueText = "-";

        if (!string.IsNullOrEmpty(eta))
            statEta.ValueText = eta;
        else if (!preserveMissing)
            statEta.ValueText = "-";

        if (progress.EndsWith('%') &&
            double.TryParse(progress.AsSpan()[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out double pct))
        {
            int rounded = (int)Math.Round(pct);
            progressBarDownload.Value = rounded;
            if (rounded >= 100 && string.IsNullOrEmpty(eta))
                statEta.ValueText = "00:00";
        }
    }
}
