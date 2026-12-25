using System.Text.RegularExpressions;
using YTDLPGUI.Controls;
using YTDLPGUI.Utils;

namespace YTDLPGUI;

/// <summary>主程式與核心執行檔更新視窗（支援獨立勾選 UI / yt-dlp / FFmpeg / Deno，僅更新核心檔時免重啟）。</summary>
public partial class fmUpdate : Form
{
    private const string AppUpdateUrl = "https://github.com/sabpprook/YTDLPGUI/releases/latest/download/YTDLPGUI.exe";
    private const string AppUpdateSha256Url = "https://github.com/sabpprook/YTDLPGUI/releases/latest/download/YTDLPGUI.exe.sha256";

    [GeneratedRegex(@"\b[0-9a-fA-F]{64}\b")]
    private static partial Regex Sha256Regex();

    private readonly M3ToolTip _toolTip = new();
    private CancellationTokenSource? _cts;
    private bool _isUpdating;

    /// <summary>僅更新核心執行檔時設為 true，由呼叫端於關閉本視窗後立刻開啟並聚焦 fmBinary。</summary>
    public bool PendingCoreUpdate { get; private set; }

    public fmUpdate() : this(null)
    {
    }

    public fmUpdate(bool? appUpdateAvailable)
    {
        InitializeComponent();
        this.ApplyFramelessChrome(fitOnShown: true);
        this.EnableWindowDrag(headerPanel, headerGrid, iconBadge, lblTitle);

        _toolTip.SetToolTip("從 GitHub Releases 下載最新主程式，\n驗證 SHA-256 完整性後自動重啟", "更新 UI 主程式", lblUpdateApp, sw_UpdateApp);
        _toolTip.SetToolTip("更新 yt-dlp.exe（約 15 MB），\n僅更新核心檔時免重啟程式", "更新 yt-dlp", lblUpdateYtDlp, sw_UpdateYtDlp);
        _toolTip.SetToolTip("更新 ffmpeg.exe 與 ffprobe.exe（約 100 MB），\n平時無需頻繁更新", "更新 FFmpeg", lblUpdateFfmpeg, sw_UpdateFfmpeg);
        _toolTip.SetToolTip("更新 deno.exe（YouTube JS 解析執行階段）", "更新 Deno", lblUpdateDeno, sw_UpdateDeno);

        // 預設只勾選 yt-dlp；偵測到新版 UI 主程式時同步勾選
        sw_UpdateYtDlp.Checked = true;
        sw_UpdateFfmpeg.Checked = false;
        sw_UpdateDeno.Checked = false;

        if (appUpdateAvailable == true)
        {
            sw_UpdateApp.Checked = true;
            lblStatus.Text = "偵測到新版主程式，建議立即更新。";
        }
        else if (appUpdateAvailable == false)
        {
            sw_UpdateApp.Checked = false;
            lblStatus.Text = "主程式已是最新版本，可單獨更新核心檔（免重啟）。";
        }
        else
        {
            sw_UpdateApp.Checked = false;
            lblStatus.Text = "請選擇要更新的項目（僅更新核心檔免重啟程式）。";
        }
    }

    // ─── 版本雜湊比對 ────────────────────────────────────────

    /// <summary>
    /// 下載 GitHub Release 的 YTDLPGUI.exe.sha256 並與目前執行檔比對；
    /// 回傳 true 表示有新版本、false 表示已是最新、null 表示離線或無法取得遠端雜湊。
    /// </summary>
    public static async Task<bool?> CheckAppUpdateAvailableAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            string? exePath = Environment.ProcessPath;
            if (string.IsNullOrWhiteSpace(exePath) || !File.Exists(exePath))
                exePath = Path.Combine(fmBinary.BinDirectory, "YTDLPGUI.exe");
            if (!File.Exists(exePath))
                return null;

            var remoteTask = FetchRemoteSha256Async(cancellationToken);
            var localTask = Helper.ComputeFileSha256Async(exePath, cancellationToken);

            await Task.WhenAll((ReadOnlySpan<Task>)[remoteTask, localTask]).ConfigureAwait(false);

            string? remoteHash = remoteTask.Result;
            if (string.IsNullOrEmpty(remoteHash))
                return null;

            return !string.Equals(remoteHash, localTask.Result, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return null;
        }
    }

    private static async Task<string?> FetchRemoteSha256Async(CancellationToken cancellationToken)
    {
        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(10));
            string content = await Helper.SharedHttpClient.GetStringAsync(AppUpdateSha256Url, timeoutCts.Token).ConfigureAwait(false);
            var match = Sha256Regex().Match(content);
            return match.Success ? match.Value : null;
        }
        catch
        {
            return null;
        }
    }

    // ─── 生命週期 ────────────────────────────────────────────

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape)
            CancelOrClose();
    }

    private void fmUpdate_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _toolTip.Dispose();
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    // ─── UI 事件處理 ─────────────────────────────────────────

    private void headerPanel_Paint(object? sender, PaintEventArgs e) =>
        M3Style.DrawBottomDivider(e.Graphics, headerPanel);

    private void btnCancel_Click(object? sender, EventArgs e) => CancelOrClose();

    private async void btnStart_Click(object? sender, EventArgs e)
    {
        if (_isUpdating) return;

        bool updateApp = sw_UpdateApp.Checked;
        bool updateYtDlp = sw_UpdateYtDlp.Checked;
        bool updateFfmpeg = sw_UpdateFfmpeg.Checked;
        bool updateDeno = sw_UpdateDeno.Checked;
        bool updateAnyCore = updateYtDlp || updateFfmpeg || updateDeno;

        if (!updateApp && !updateAnyCore)
        {
            SetStatus("請至少選擇一個更新項目。", isError: true);
            return;
        }

        _isUpdating = true;
        SetControlsEnabled(false);
        progressBar.Value = 0;

        _cts?.Dispose();
        _cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var ct = _cts.Token;

        string tmpPath = Path.Combine(fmBinary.BinDirectory, "YTDLPGUI.tmp");
        string exePath = Path.Combine(fmBinary.BinDirectory, "YTDLPGUI.exe");
        string bakPath = Path.Combine(fmBinary.BinDirectory, "YTDLPGUI.bak");

        try
        {
            if (updateApp)
            {
                SetStatus("正在下載新版主程式...", isError: false);
                var progress = new Progress<int>(pct =>
                {
                    if (IsDisposed) return;
                    progressBar.Value = pct;
                    lblStatus.Text = $"正在下載新版主程式... {pct}%";
                });

                await new FastDL(AppUpdateUrl).DownloadFileAsync(tmpPath, ct, progress);

                SetStatus("正在驗證主程式完整性 (SHA-256)...", isError: false);
                string? expectedHash = await FetchRemoteSha256Async(ct);
                if (!string.IsNullOrEmpty(expectedHash))
                {
                    string actualHash = await Helper.ComputeFileSha256Async(tmpPath, ct);
                    if (!string.Equals(expectedHash, actualHash, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("主程式 SHA-256 驗證失敗，已取消替換。");
                }

                // Windows 允許更名執行中的 EXE，替換後重啟並於下次啟動刪除 .bak
                if (File.Exists(exePath))
                    File.Move(exePath, bakPath, overwrite: true);
                File.Move(tmpPath, exePath, overwrite: true);
            }

            if (updateAnyCore)
            {
                SetStatus("正在清除所選舊版核心檔案...", isError: false);
                if (updateYtDlp)
                    Helper.TryDeleteFile(Path.Combine(fmBinary.BinDirectory, "yt-dlp.exe"));
                if (updateFfmpeg)
                {
                    Helper.TryDeleteFile(Path.Combine(fmBinary.BinDirectory, "ffmpeg.exe"));
                    Helper.TryDeleteFile(Path.Combine(fmBinary.BinDirectory, "ffprobe.exe"));
                }
                if (updateDeno)
                    Helper.TryDeleteFile(Path.Combine(fmBinary.BinDirectory, "deno.exe"));
            }

            if (updateApp)
            {
                progressBar.Value = 100;
                SetStatus("更新完成，正在重新啟動...", isError: false);
                await Task.Delay(300, ct);

                DialogResult = DialogResult.OK;
                Application.Restart();
                return;
            }

            // 僅更新核心檔時免重啟主程式：立即關閉本視窗，由主視窗開啟並聚焦 fmBinary
            PendingCoreUpdate = true;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (OperationCanceledException)
        {
            Helper.TryDeleteFile(tmpPath);
            SetStatus("已取消更新。", isError: false);
            ResetControls();
        }
        catch (Exception ex)
        {
            Helper.TryDeleteFile(tmpPath);
            SetStatus($"更新失敗：{ex.Message}", isError: true);
            ResetControls();
            if (!IsDisposed)
            {
                M3MessageBox.Show(
                    this,
                    $"更新過程發生錯誤：\n\n{ex.Message}",
                    "更新失敗",
                    MessageBoxButtons.OK,
                    ex is InvalidDataException ? MessageBoxIcon.Error : MessageBoxIcon.Warning);
            }
        }
    }

    // ─── 輔助方法 ────────────────────────────────────────────

    private void CancelOrClose()
    {
        if (_isUpdating)
        {
            _cts?.Cancel();
            return;
        }

        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void SetStatus(string text, bool isError)
    {
        if (IsDisposed) return;
        lblStatus.ForeColor = isError ? M3Palette.Primary : M3Palette.TextSecondary;
        lblStatus.Text = text;
    }

    private void SetControlsEnabled(bool enabled)
    {
        if (IsDisposed) return;
        btnStart.Enabled = enabled;
        sw_UpdateApp.Enabled = enabled;
        sw_UpdateYtDlp.Enabled = enabled;
        sw_UpdateFfmpeg.Enabled = enabled;
        sw_UpdateDeno.Enabled = enabled;
    }

    private void ResetControls()
    {
        _isUpdating = false;
        SetControlsEnabled(true);
    }
}
