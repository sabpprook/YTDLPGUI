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
        _config = YTDLPConfig.EnsureAndLoad();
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
        _config = YTDLPConfig.CreateDefault();
        _config.Save();
        ApplyConfigToUi(_config);
        lblSaveStatus.ForeColor = M3Palette.TextSecondary;
        lblSaveStatus.Text = "已重設為預設值並保存";
    }

    private void btnOpenConf_Click(object? sender, EventArgs e)
    {
        if (_isDirty)
            SaveCurrentConfig();
        YTDLPConfig.EnsureAndLoad();
        Process.Start(new ProcessStartInfo(YTDLPConfig.ConfigPath) { UseShellExecute = true });
    }

    // ─── 初始化與設定同步 ────────────────────────────────────

    private void SetupTooltips()
    {
        const string cookiesTip = "需為 Netscape 格式，建議用瀏覽器插件（如 Get cookies.txt LOCALLY）匯出並放於程式目錄";
        _toolTip.SetToolTip(lblCookies, cookiesTip, "cookies.txt 格式說明");
        _toolTip.SetToolTip(sw_Cookies, cookiesTip, "cookies.txt 格式說明");
        _toolTip.SetToolTip(btnTplDefault, "影片標題.mp4", "一般下載");
        _toolTip.SetToolTip(btnTplArchive, "[2026-12-22] 影片標題 [頻道名稱].mp4", "頻道＋日期歸檔");
        _toolTip.SetToolTip(btnTplPlaylist, "清單名稱/01 - 影片標題.mp4", "播放清單");
        _toolTip.SetToolTip(btnTplAlbum, "演出者/專輯名稱/01 - 歌名.m4a", "音樂專輯");
        _toolTip.SetToolTip(btnTplSingle, "演出者 - 歌名.mp3", "音樂單曲");
        _toolTip.SetToolTip(sw_YtMusicHq, "搭配 cookies.txt 可下載 256K 高音質音樂", "YT Music 高音質");
        _toolTip.SetToolTip(sw_LiveFromStart, "從直播開頭下載，完成後自動清理暫存檔", "從頭下載直播");
        const string convertSubsTip = "下載字幕後轉換為指定格式（none 為不轉換）";
        _toolTip.SetToolTip(lblSubFormat, convertSubsTip, "字幕轉換格式");
        _toolTip.SetToolTip(combo_SubFormat, convertSubsTip, "字幕轉換格式");
        _toolTip.SetToolTip(btnOpenConf, "開啟設定檔 (yt-dlp.gui.conf)");
        _toolTip.SetToolTip(btnClose, "儲存並關閉");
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
