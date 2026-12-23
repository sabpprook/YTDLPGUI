using System.Security.Cryptography;
using System.Text.RegularExpressions;
using YTDLPGUI.Controls;
using YTDLPGUI.Utils;

namespace YTDLPGUI;

/// <summary>主程式與核心執行檔更新視窗（含遠端 SHA-256 比對與完整性驗證）。</summary>
public partial class fmUpdate : Form
{
    private const string AppUpdateUrl = "https://github.com/sabpprook/YTDLPGUI/releases/latest/download/YTDLPGUI.exe";
    private const string AppUpdateSha256Url = "https://github.com/sabpprook/YTDLPGUI/releases/latest/download/YTDLPGUI.exe.sha256";

    [GeneratedRegex(@"\b[0-9a-fA-F]{64}\b")]
    private static partial Regex Sha256Regex();

    private readonly M3ToolTip _toolTip = new();
    private CancellationTokenSource? _cts;
    private bool _isUpdating;

    public fmUpdate() : this(null)
    {
    }

    public fmUpdate(bool? appUpdateAvailable)
    {
        InitializeComponent();
        M3Style.EnableWindowDrag(this, headerPanel, headerGrid, iconBadge, lblTitle);

        const string updateAppTip = "從 GitHub Releases 下載最新主程式，\n驗證 SHA-256 完整性後自動重啟";
        _toolTip.SetToolTip(lblUpdateApp, updateAppTip, "更新主程式");
        _toolTip.SetToolTip(sw_UpdateApp, updateAppTip, "更新主程式");

        const string updateCoreTip = "移除舊版 yt-dlp、FFmpeg、Deno，\n重啟後自動下載最新版本";
        _toolTip.SetToolTip(lblUpdateCore, updateCoreTip, "更新核心執行檔");
        _toolTip.SetToolTip(sw_UpdateCore, updateCoreTip, "更新核心執行檔");

        if (appUpdateAvailable == true)
        {
            sw_UpdateApp.Checked = true;
            lblStatus.Text = "偵測到新版主程式，建議立即更新。";
        }
        else if (appUpdateAvailable == false)
        {
            sw_UpdateApp.Checked = false;
            lblStatus.Text = "主程式已是最新版本，可選擇僅更新核心執行檔。";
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
            var localTask = ComputeFileSha256Async(exePath, cancellationToken);

            await Task.WhenAll((Task)remoteTask, localTask).ConfigureAwait(false);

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

    private static async Task<string> ComputeFileSha256Async(string filePath, CancellationToken cancellationToken)
    {
        await using var fs = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite | FileShare.Delete,
            bufferSize: 81920,
            useAsync: true);
        byte[] hash = await SHA256.HashDataAsync(fs, cancellationToken).ConfigureAwait(false);
        return Convert.ToHexString(hash);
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

        if (!sw_UpdateApp.Checked && !sw_UpdateCore.Checked)
        {
            SetStatus("請至少選擇一個更新項目。", isError: true);
            return;
        }

        _isUpdating = true;
        btnStart.Enabled = false;
        sw_UpdateApp.Enabled = false;
        sw_UpdateCore.Enabled = false;
        progressBar.Value = 0;

        _cts?.Dispose();
        _cts = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var ct = _cts.Token;

        string tmpPath = Path.Combine(fmBinary.BinDirectory, "YTDLPGUI.tmp");
        string exePath = Path.Combine(fmBinary.BinDirectory, "YTDLPGUI.exe");
        string bakPath = Path.Combine(fmBinary.BinDirectory, "YTDLPGUI.bak");

        try
        {
            if (sw_UpdateApp.Checked)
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
                    string actualHash = await ComputeFileSha256Async(tmpPath, ct);
                    if (!string.Equals(expectedHash, actualHash, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("主程式 SHA-256 驗證失敗，已取消替換。");
                }

                // Windows 允許更名執行中的 EXE，替換後重啟並於下次啟動刪除 .bak
                if (File.Exists(exePath))
                    File.Move(exePath, bakPath, overwrite: true);
                File.Move(tmpPath, exePath, overwrite: true);
            }

            if (sw_UpdateCore.Checked)
            {
                SetStatus("正在清除舊版核心檔案...", isError: false);
                foreach (string file in fmBinary.RequiredFiles)
                    Helper.TryDeleteFile(Path.Combine(fmBinary.BinDirectory, file));
            }

            progressBar.Value = 100;
            SetStatus("更新完成，正在重新啟動...", isError: false);
            await Task.Delay(300, ct);

            DialogResult = DialogResult.OK;
            Application.Restart();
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

    private void ResetControls()
    {
        _isUpdating = false;
        if (IsDisposed) return;
        btnStart.Enabled = true;
        sw_UpdateApp.Enabled = true;
        sw_UpdateCore.Enabled = true;
    }
}
