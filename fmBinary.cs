using System.IO.Compression;
using YTDLPGUI.Controls;
using YTDLPGUI.Utils;

namespace YTDLPGUI;

/// <summary>核心執行檔初始化視窗：並行下載並原子性解壓縮 yt-dlp、FFmpeg 與 Deno。</summary>
public partial class fmBinary : Form
{
    private sealed record BinaryItem(string Name, string Url, string[] TargetFiles, bool IsZip, M3LinearProgressBar ProgressBar, Label PercentLabel);

    private const string YTDLP_URL = "https://github.com/yt-dlp/yt-dlp-master-builds/releases/latest/download/yt-dlp.exe";
    private const string FFMPEG_URL = "https://github.com/sabpprook/FFmpeg-Builds/releases/download/latest/ffmpeg-n9.1-latest-win64-nonfree-9.1.zip";
    private const string DENO_URL = "https://github.com/denoland/deno/releases/latest/download/deno-x86_64-pc-windows-msvc.zip";

    internal static readonly string[] RequiredFiles = ["yt-dlp.exe", "ffmpeg.exe", "ffprobe.exe", "deno.exe"];

    public static string BinDirectory => AppContext.BaseDirectory;

    private CancellationTokenSource? _cts;

    public fmBinary()
    {
        InitializeComponent();
        this.ApplyFramelessChrome();
        this.EnableWindowDrag(pnlHeader, tlpHeader, lbTitle);
        M3Fonts.ApplyMono(9.5F, FontStyle.Regular, lbYtDlpPct, lbFFmpegPct, lbDenoPct);
    }

    /// <summary>檢查所有必要核心執行檔是否皆已存在於程式目錄。</summary>
    public static bool IsAllBinariesPresent() =>
        RequiredFiles.All(file => File.Exists(Path.Combine(BinDirectory, file)));

    // ─── 生命週期與事件 ──────────────────────────────────────

    private void pnlHeader_Paint(object? sender, PaintEventArgs e) =>
        M3Style.DrawBottomDivider(e.Graphics, pnlHeader);

    private void btnClose_Click(object? sender, EventArgs e) => _cts?.Cancel();

    private void fmBinary_FormClosing(object sender, FormClosingEventArgs e)
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    private async void fmBinary_Load(object sender, EventArgs e)
    {
        if (Owner is { IsDisposed: false })
        {
            Location = new Point(
                Owner.Left + (Owner.Width - Width) / 2,
                Owner.Top + (Owner.Height - Height) / 2);
            this.FitToWorkingArea();
        }
        else
        {
            this.FitToWorkingArea(recenter: true);
        }
        Activate();

        if (IsAllBinariesPresent())
        {
            DialogResult = DialogResult.OK;
            return;
        }

        BinaryItem[] items =
        [
            new("yt-dlp", YTDLP_URL, ["yt-dlp.exe"], IsZip: false, progYtDlp, lbYtDlpPct),
            new("FFmpeg", FFMPEG_URL, ["ffmpeg.exe", "ffprobe.exe"], IsZip: true, progFFmpeg, lbFFmpegPct),
            new("Deno", DENO_URL, ["deno.exe"], IsZip: true, progDeno, lbDenoPct),
        ];

        while (!IsDisposed)
        {
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            var ct = _cts.Token;

            try
            {
                await Task.WhenAll(items.Select(item => EnsureBinaryAsync(item, ct)));

                if (IsAllBinariesPresent())
                {
                    DialogResult = DialogResult.OK;
                    return;
                }

                throw new FileNotFoundException("部分必要執行檔未成功安裝。");
            }
            catch (OperationCanceledException)
            {
                DialogResult = DialogResult.Cancel;
                return;
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;

                var result = M3MessageBox.Show(
                    this,
                    $"下載必要執行檔時發生錯誤：\n\n{ex.Message}\n\n是否重試？",
                    "下載失敗",
                    MessageBoxButtons.RetryCancel,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Retry)
                {
                    DialogResult = DialogResult.Abort;
                    return;
                }
            }
        }
    }

    // ─── 下載與原子性安裝 ────────────────────────────────────

    private async Task EnsureBinaryAsync(BinaryItem item, CancellationToken cancellationToken)
    {
        if (item.TargetFiles.All(file => File.Exists(Path.Combine(BinDirectory, file))))
        {
            SetProgress(item.ProgressBar, item.PercentLabel, 100);
            return;
        }

        SetProgress(item.ProgressBar, item.PercentLabel, 0);

        string tempDownloadPath = Path.Combine(BinDirectory, $"{item.Name}_{Helper.ShortId()}.tmp");
        List<string> tempExtractedPaths = [];

        try
        {
            var progress = new Progress<int>(value => SetProgress(item.ProgressBar, item.PercentLabel, value));
            await new FastDL(item.Url).DownloadFileAsync(tempDownloadPath, cancellationToken, progress);

            if (!item.IsZip)
            {
                File.Move(tempDownloadPath, Path.Combine(BinDirectory, item.TargetFiles[0]), overwrite: true);
            }
            else
            {
                // 先解壓至暫存檔並確認所有目標皆齊全，再一次搬移至定位避免留下半套壞檔
                await Task.Run(() =>
                {
                    using var archive = ZipFile.OpenRead(tempDownloadPath);
                    var extractedMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                    foreach (var entry in archive.Entries)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        string entryFileName = Path.GetFileName(entry.FullName);
                        if (string.IsNullOrEmpty(entryFileName)) continue;

                        string? matchedTarget = item.TargetFiles.FirstOrDefault(
                            t => string.Equals(t, entryFileName, StringComparison.OrdinalIgnoreCase));

                        if (matchedTarget is not null && !extractedMap.ContainsKey(matchedTarget))
                        {
                            string tempExtractPath = Path.Combine(BinDirectory, $"{matchedTarget}.{Helper.ShortId()}.tmp");
                            tempExtractedPaths.Add(tempExtractPath);
                            entry.ExtractToFile(tempExtractPath, overwrite: true);
                            extractedMap[matchedTarget] = tempExtractPath;
                        }
                    }

                    string[] missing = [.. item.TargetFiles.Where(t => !extractedMap.ContainsKey(t))];
                    if (missing.Length > 0)
                        throw new FileNotFoundException($"在 {item.Name} 壓縮檔中找不到：{string.Join(", ", missing)}");

                    foreach (var (targetFile, tempExtractPath) in extractedMap)
                        File.Move(tempExtractPath, Path.Combine(BinDirectory, targetFile), overwrite: true);
                }, cancellationToken);
            }

            SetProgress(item.ProgressBar, item.PercentLabel, 100);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new InvalidOperationException($"{item.Name} 下載或解壓縮失敗：{ex.Message}", ex);
        }
        finally
        {
            Helper.TryDeleteFile(tempDownloadPath);
            foreach (string path in tempExtractedPaths)
                Helper.TryDeleteFile(path);
        }
    }

    private void SetProgress(M3LinearProgressBar bar, Label pctLabel, int value)
    {
        int clamped = Math.Clamp(value, 0, 100);
        bar.RunOnUiThread(() =>
        {
            bar.Value = clamped;
            pctLabel.Text = $"{clamped}%";
        });
    }
}
