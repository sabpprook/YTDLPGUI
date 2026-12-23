using System.ComponentModel;
using System.Diagnostics;
using YTDLPGUI.Controls;
using YTDLPGUI.Utils;

namespace YTDLPGUI;

/// <summary>yt-dlp 進階設定視窗：即時載入、雙向編輯並自動保存 yt-dlp.gui.conf。</summary>
public partial class fmOptions : Form
{
    private readonly System.Windows.Forms.Timer _saveDebounceTimer;
    private readonly M3ToolTip _toolTip = new();
    private readonly M3Button[] _presetButtons;
    private YTDLPConfig _config = YTDLPConfig.CreateDefault();
    private bool _isLoading;
    private bool _isClosing;
    private bool _isDirty;

    public fmOptions()
    {
        InitializeComponent();
        M3Style.EnableWindowDrag(this, headerPanel, headerGrid, iconBadge, lblTitle);
        _presetButtons = [btnTplDefault, btnTplArchive, btnTplPlaylist, btnTplAlbum, btnTplSingle];

        _saveDebounceTimer = new System.Windows.Forms.Timer { Interval = 300 };
        _saveDebounceTimer.Tick += (_, _) =>
        {
            _saveDebounceTimer.Stop();
            SaveCurrentConfig();
        };

        BindAutoSave();
        SetupTooltips();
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
        M3Style.FitToWorkingArea(this);
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        M3Style.FitToWorkingArea(this);
        Invalidate(true);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape)
            SaveAndClose();
    }

    private void fmOptions_Load(object? sender, EventArgs e)
    {
        try
        {
            _config = YTDLPConfig.EnsureAndLoad();
        }
        catch (Exception ex)
        {
            _config = YTDLPConfig.CreateDefault();
            M3MessageBox.Show(this, $"無法讀取設定檔，已載入預設設定：\n\n{ex.Message}", "設定檔讀取失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        ApplyConfigToUi(_config);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _isClosing = true;
        _saveDebounceTimer.Stop();
        if (_isDirty)
            SaveCurrentConfig();
        _saveDebounceTimer.Dispose();
        _toolTip.Dispose();
        base.OnFormClosing(e);
    }

    // ─── UI 事件處理 ─────────────────────────────────────────

    private void headerPanel_Paint(object? sender, PaintEventArgs e) =>
        M3Style.DrawBottomDivider(e.Graphics, headerPanel);

    private void btnClose_Click(object? sender, EventArgs e) => SaveAndClose();

    private void btnReset_Click(object? sender, EventArgs e)
    {
        var confirm = M3MessageBox.Show(
            this,
            "確定要將所有進階設定重設為預設值嗎？\n\n手動加入 yt-dlp.gui.conf 的自訂參數也會一併清除。",
            "確認重設",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
            return;

        _config = YTDLPConfig.CreateDefault();
        try
        {
            _config.Save();
            ApplyConfigToUi(_config);
            lblSaveStatus.ForeColor = M3Palette.TextSecondary;
            lblSaveStatus.Text = "已重設為預設值並保存";
        }
        catch (Exception ex)
        {
            lblSaveStatus.ForeColor = M3Palette.Primary;
            lblSaveStatus.Text = $"重設失敗：{ex.Message}";
            M3MessageBox.Show(this, $"無法重設並保存設定檔：\n\n{ex.Message}", "重設失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnOpenConf_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_isDirty)
                SaveCurrentConfig();
            YTDLPConfig.EnsureAndLoad();

            try
            {
                Process.Start(new ProcessStartInfo(YTDLPConfig.ConfigPath) { UseShellExecute = true });
            }
            catch (Win32Exception)
            {
                // 系統未關聯 .conf 副檔名時自動改以記事本開啟
                Process.Start("notepad.exe", $"\"{YTDLPConfig.ConfigPath}\"");
            }
        }
        catch (Exception ex)
        {
            M3MessageBox.Show(this, $"無法開啟設定檔（yt-dlp.gui.conf）：\n\n{ex.Message}", "開啟失敗", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // ─── 初始化與設定同步 ────────────────────────────────────

    private void SetupTooltips()
    {
        SetPairedToolTip(lblCookies, sw_Cookies, "需為 Netscape 格式，建議用瀏覽器插件\n（如 Get cookies.txt LOCALLY）\n匯出並放於程式目錄", "cookies.txt 格式說明");
        SetPairedToolTip(lblYtMusicHq, sw_YtMusicHq, "需搭配 cookies.txt，透過 web_music\n用戶端取得 256K 高音質音軌", "YT Music 高音質");
        SetPairedToolTip(lblFragments, combo_Fragments, "同時下載的分段數（建議 3～5）；\n設太高可能觸發網站限流", "下載併發分片數");

        _toolTip.SetToolTip(btnTplDefault, "影片標題.mp4", "一般下載");
        _toolTip.SetToolTip(btnTplArchive, "[2026-12-22] 影片標題 [頻道名稱].mp4", "頻道＋日期歸檔");
        _toolTip.SetToolTip(btnTplPlaylist, "清單名稱/01 - 影片標題.mp4", "播放清單");
        _toolTip.SetToolTip(btnTplAlbum, "演出者/專輯名稱/01 - 歌名.m4a", "音樂專輯");
        _toolTip.SetToolTip(btnTplSingle, "演出者 - 歌名.mp3", "音樂單曲");

        SetPairedToolTip(lblPlaylistItems, tb_PlaylistItems, "指定下載編號範圍（空白代表全部）\n範例：1:5 或 1:3,7,9:12", "選取範圍語法");
        SetPairedToolTip(lblLive, sw_LiveFromStart, "僅支援 YouTube，從直播開頭下載\n暫存於 .ytdlp_temp，完成後自動清理", "從頭下載直播");
        SetPairedToolTip(lblWriteSubs, sw_WriteSubs, "將字幕另存為外掛檔案；\nAUDIO 模式自動轉為 .lrc 同步歌詞", "下載字幕檔案");
        SetPairedToolTip(lblEmbedSubs, sw_EmbedSubs, "僅支援影片容器（MP4／MKV）；\nAUDIO 模式改輸出外掛 .lrc 歌詞檔", "影片內嵌字幕");
        SetPairedToolTip(lblSubFormat, combo_SubFormat, "下載字幕後轉換為指定格式\n（none 為保留原始格式）", "字幕轉換格式");
        SetPairedToolTip(lblSubLangs, tb_SubLangs, "逗號分隔語言代碼，前加 - 表示排除\n範例：en,ja,zh-Hant,-live_chat", "字幕語言代碼");
        SetPairedToolTip(lblEmbedThumbnail, sw_EmbedThumbnail, "自動轉為最高品質 JPG 後內嵌封面，\n確保各播放器相容顯示", "內嵌縮圖封面");
    }

    private void SetPairedToolTip(Control label, Control control, string caption, string title)
    {
        _toolTip.SetToolTip(label, caption, title);
        _toolTip.SetToolTip(control, caption, title);
    }

    private void BindAutoSave()
    {
        sw_Cookies.CheckedChanged += OnOptionChanged;
        sw_YtMusicHq.CheckedChanged += OnOptionChanged;
        combo_LimitRate.SelectedIndexChanged += OnOptionChanged;
        combo_Fragments.SelectedIndexChanged += OnOptionChanged;

        for (int i = 0; i < _presetButtons.Length && i < YTDLPConfig.OutputPresets.Count; i++)
        {
            int presetIndex = i;
            _presetButtons[i].Click += (_, _) => ApplyOutputPreset(presetIndex);
        }
        tb_OutputTemplate.TextChanged += OnOutputTemplateTextChanged;

        sw_PlayList.CheckedChanged += OnOptionChanged;
        tb_PlaylistItems.TextChanged += OnTextOptionChanged;
        sw_LiveFromStart.CheckedChanged += OnOptionChanged;

        sw_WriteSubs.CheckedChanged += OnOptionChanged;
        sw_EmbedSubs.CheckedChanged += OnOptionChanged;
        combo_SubFormat.SelectedIndexChanged += OnOptionChanged;
        tb_SubLangs.TextChanged += OnTextOptionChanged;

        sw_EmbedMetadata.CheckedChanged += OnOptionChanged;
        sw_EmbedThumbnail.CheckedChanged += OnOptionChanged;
        sw_WriteThumbnail.CheckedChanged += OnOptionChanged;
        sw_EmbedChapters.CheckedChanged += OnOptionChanged;
    }

    private void ApplyConfigToUi(YTDLPConfig cfg)
    {
        _isLoading = true;
        try
        {
            sw_Cookies.Checked = cfg.UseCookies;
            sw_YtMusicHq.Checked = cfg.YtMusicHighQuality;
            SelectComboValue(combo_LimitRate, cfg.LimitRate, defaultIndex: 0);
            SelectComboValue(combo_Fragments, cfg.ConcurrentFragments, defaultIndex: 1);
            tb_OutputTemplate.Text = cfg.OutputTemplate;
            SyncOutputPresetFromTemplate(cfg.OutputTemplate);

            sw_PlayList.Checked = cfg.PlayList;
            tb_PlaylistItems.Text = cfg.PlaylistItems;
            sw_LiveFromStart.Checked = cfg.LiveFromStart;

            sw_WriteSubs.Checked = cfg.WriteSubs;
            sw_EmbedSubs.Checked = cfg.EmbedSubs;
            SelectComboValue(combo_SubFormat, cfg.ConvertSubs, defaultIndex: 0);
            tb_SubLangs.Text = cfg.SubLangs;

            sw_EmbedMetadata.Checked = cfg.EmbedMetadata;
            sw_EmbedThumbnail.Checked = cfg.EmbedThumbnail;
            sw_WriteThumbnail.Checked = cfg.WriteThumbnail;
            sw_EmbedChapters.Checked = cfg.EmbedChapters;

            UpdateLinkedStates();
            _isDirty = false;
        }
        finally
        {
            _isLoading = false;
        }
    }

    private void SyncOutputPresetFromTemplate(string template)
    {
        ReadOnlySpan<char> trimmed = template.AsSpan().Trim();
        for (int i = 0; i < _presetButtons.Length && i < YTDLPConfig.OutputPresets.Count; i++)
        {
            bool active = trimmed.Equals(YTDLPConfig.OutputPresets[i].Template, StringComparison.Ordinal);
            _presetButtons[i].ButtonStyle = active ? M3ButtonStyle.Filled : M3ButtonStyle.NeutralTonal;
        }
    }

    private void ApplyOutputPreset(int presetIndex)
    {
        if (_isLoading || presetIndex < 0 || presetIndex >= YTDLPConfig.OutputPresets.Count)
            return;

        string template = YTDLPConfig.OutputPresets[presetIndex].Template;
        _isLoading = true;
        try
        {
            tb_OutputTemplate.Text = template;
            SyncOutputPresetFromTemplate(template);
        }
        finally
        {
            _isLoading = false;
        }
        _isDirty = true;
        SaveCurrentConfig();
    }

    private void OnOutputTemplateTextChanged(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        SyncOutputPresetFromTemplate(tb_OutputTemplate.Text);
        ScheduleDebouncedSave();
    }

    private void OnTextOptionChanged(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        ScheduleDebouncedSave();
    }

    private void OnOptionChanged(object? sender, EventArgs e)
    {
        if (_isLoading) return;
        _isDirty = true;
        UpdateLinkedStates();
        SaveCurrentConfig();
    }

    private void ScheduleDebouncedSave()
    {
        _isDirty = true;
        _saveDebounceTimer.Stop();
        _saveDebounceTimer.Start();
    }

    private void UpdateLinkedStates()
    {
        // cookies.txt 連動 YT Music 高音質 (web_music)
        bool cookiesEnabled = sw_Cookies.Checked;
        lblYtMusicHq.Enabled = cookiesEnabled;
        sw_YtMusicHq.Enabled = cookiesEnabled;

        // --yes-playlist 連動 --playlist-items
        bool playlistEnabled = sw_PlayList.Checked;
        lblPlaylistItems.Enabled = playlistEnabled;
        boxPlaylistItems.Enabled = playlistEnabled;
        tb_PlaylistItems.Enabled = playlistEnabled;
    }

    private void SaveCurrentConfig()
    {
        if (_isLoading) return;
        _saveDebounceTimer.Stop();

        _config.UseCookies = sw_Cookies.Checked;
        _config.YtMusicHighQuality = sw_YtMusicHq.Checked;
        _config.LimitRate = combo_LimitRate.Text;
        _config.ConcurrentFragments = combo_Fragments.Text;
        _config.OutputTemplate = string.IsNullOrWhiteSpace(tb_OutputTemplate.Text)
            ? YTDLPConfig.DefaultOutputTemplate
            : tb_OutputTemplate.Text.Trim();

        _config.PlayList = sw_PlayList.Checked;
        _config.PlaylistItems = tb_PlaylistItems.Text.Trim();
        _config.LiveFromStart = sw_LiveFromStart.Checked;

        _config.WriteSubs = sw_WriteSubs.Checked;
        _config.EmbedSubs = sw_EmbedSubs.Checked;
        _config.ConvertSubs = combo_SubFormat.Text;
        _config.SubLangs = tb_SubLangs.Text.Trim();

        _config.EmbedMetadata = sw_EmbedMetadata.Checked;
        _config.EmbedThumbnail = sw_EmbedThumbnail.Checked;
        _config.WriteThumbnail = sw_WriteThumbnail.Checked;
        _config.EmbedChapters = sw_EmbedChapters.Checked;

        try
        {
            _config.Save();
            _isDirty = false;
            if (!IsDisposed)
            {
                lblSaveStatus.ForeColor = M3Palette.TextSecondary;
                lblSaveStatus.Text = $"已自動保存 ({DateTime.Now:HH:mm:ss})";
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                lblSaveStatus.ForeColor = M3Palette.Primary;
                lblSaveStatus.Text = $"儲存失敗：{ex.Message}";
            }
        }
    }

    private void SaveAndClose()
    {
        if (_isClosing || IsDisposed) return;
        _isClosing = true;
        _saveDebounceTimer.Stop();
        if (_isDirty)
            SaveCurrentConfig();
        Close();
    }

    private static void SelectComboValue(M3ComboBox combo, string value, int defaultIndex)
    {
        for (int i = 0; i < combo.Items.Count; i++)
        {
            if (string.Equals(combo.Items[i], value, StringComparison.OrdinalIgnoreCase))
            {
                combo.SelectedIndex = i;
                return;
            }
        }
        combo.SelectedIndex = Math.Clamp(defaultIndex, 0, Math.Max(0, combo.Items.Count - 1));
    }
}
