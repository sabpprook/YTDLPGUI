using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using Microsoft.Win32;
using YTDLPGUI.Controls;

namespace YTDLPGUI.Utils;

/// <summary>共用 HTTP 用戶端、受控子行程執行器、暫存目錄與安全刪檔、位元組大小解析／格式化輔助類別。</summary>
internal static class Helper
{
    public const string TempDirName = ".ytdlp_tmp";

    private static readonly ConcurrentDictionary<int, Process> ActiveProcesses = new();

    /// <summary>產生 7 碼短隨機識別碼（供暫存檔命名避免碰撞）。</summary>
    public static string ShortId() => Guid.NewGuid().ToString("N")[..7];

    /// <summary>取得指定下載資料夾底下的統一暫存目錄路徑（.ytdlp_tmp）。</summary>
    public static string GetTempDirectory(string downloadPath) => Path.Combine(downloadPath, TempDirName);

    /// <summary>強制中止所有執行中的受控子行程樹（yt-dlp、ffprobe、ffmpeg）。</summary>
    public static void AbortAllProcesses()
    {
        foreach (var (_, process) in ActiveProcesses)
            TryKillProcess(process);
    }

    /// <summary>執行受控外部子行程，支援即時串流讀取 stdout/stderr、保留最新錯誤訊息與取消時整棵行程樹中止。</summary>
    public static async Task<(int ExitCode, string Stderr)> RunManagedProcessAsync(
        string fileName,
        IReadOnlyList<string> arguments,
        bool redirectStdout,
        bool redirectStderr,
        Action<string>? onStdoutLine,
        Action<string>? onStderrLine,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            WorkingDirectory = fmBinary.BinDirectory,
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = redirectStdout,
            RedirectStandardError = redirectStderr,
        };

        if (redirectStdout)
            startInfo.StandardOutputEncoding = Encoding.UTF8;
        if (redirectStderr)
            startInfo.StandardErrorEncoding = Encoding.UTF8;

        foreach (string arg in arguments)
            startInfo.ArgumentList.Add(arg);

        var errorLines = new ConcurrentQueue<string>();
        using var process = new Process { StartInfo = startInfo };

        if (redirectStdout)
        {
            process.OutputDataReceived += (_, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    onStdoutLine?.Invoke(e.Data);
            };
        }

        if (redirectStderr)
        {
            process.ErrorDataReceived += (_, e) =>
            {
                if (string.IsNullOrEmpty(e.Data)) return;
                onStderrLine?.Invoke(e.Data);
                errorLines.Enqueue(e.Data);
                while (errorLines.Count > 20)
                    errorLines.TryDequeue(out string? _);
            };
        }

        process.Start();
        int pid = process.Id;
        ActiveProcesses[pid] = process;
        using var reg = cancellationToken.Register(() => TryKillProcess(process));

        try
        {
            if (redirectStdout)
                process.BeginOutputReadLine();
            if (redirectStderr)
                process.BeginErrorReadLine();

            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            // 確保所有非同步 OutputDataReceived / ErrorDataReceived 事件皆已沖刷完畢
            process.WaitForExit();

            return (process.ExitCode, string.Join(Environment.NewLine, errorLines));
        }
        catch (OperationCanceledException)
        {
            TryKillProcess(process);
            throw;
        }
        finally
        {
            ActiveProcesses.TryRemove(pid, out _);
        }
    }

    private static void TryKillProcess(Process process)
    {
        try
        {
            if (!process.HasExited)
                process.Kill(entireProcessTree: true);
        }
        catch
        {
            // 行程可能已自然結束或已釋放
        }
    }
    /// <summary>共用 HttpClient（具 DNS 輪替與連線池管理），供縮圖載入與版本檢查使用。</summary>
    public static HttpClient SharedHttpClient { get; } = CreateSharedHttpClient();

    private static HttpClient CreateSharedHttpClient()
    {
        var handler = new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(2),
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        };
        var client = new HttpClient(handler, disposeHandler: true)
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) YTDLPGUI/1.0");
        return client;
    }

    /// <summary>
    /// 檢查 Windows 10 (1607+) / 11 是否已開啟長路徑支援（LongPathsEnabled = 1）；
    /// 若尚未開啟，先以 M3MessageBox 詢問使用者同意，再寫入登錄檔或觸發 UAC 提權開啟。
    /// </summary>
    public static void EnsureWindowsLongPathsEnabled(IWin32Window? owner = null)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 14393))
            return;

        const string subKeyPath = @"SYSTEM\CurrentControlSet\Control\FileSystem";
        const string valueName = "LongPathsEnabled";

        try
        {
            using var readKey = Registry.LocalMachine.OpenSubKey(subKeyPath, writable: false);
            if (readKey?.GetValue(valueName) is int current && current == 1)
                return;

            var answer = M3MessageBox.Show(
                owner,
                "偵測到系統尚未開啟 Windows 長路徑支援（LongPathsEnabled）。\n\n開啟後可避免深層資料夾或長標題影片在下載與儲存時失敗。\n是否立即以系統管理員權限開啟此功能？",
                "開啟長路徑支援",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            using var identity = WindowsIdentity.GetCurrent();
            bool isAdmin = new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
            if (isAdmin)
            {
                using var writeKey = Registry.LocalMachine.OpenSubKey(subKeyPath, writable: true);
                writeKey?.SetValue(valueName, 1, RegistryValueKind.DWord);
                return;
            }

            using var proc = Process.Start(new ProcessStartInfo
            {
                FileName = "reg.exe",
                Arguments = $@"add ""HKLM\{subKeyPath}"" /v {valueName} /t REG_DWORD /d 1 /f",
                Verb = "runas",
                UseShellExecute = true,
                WindowStyle = ProcessWindowStyle.Hidden
            });
            proc?.WaitForExit(5000);
        }
        catch (Win32Exception)
        {
            // 使用者取消 UAC 授權時安靜略過，不影響程式啟動
        }
        catch
        {
            // 權限或原則限制導致無法寫入登錄檔時安靜略過
        }
    }

    /// <summary>安全刪除指定檔案，若檔案不存在或被鎖定則略過例外。</summary>
    public static void TryDeleteFile(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
            // 清理暫存檔失敗時不中斷主流程
        }
    }

    /// <summary>安全遞迴刪除指定目錄，若目錄不存在或被佔用則略過例外。</summary>
    public static void TryDeleteDirectory(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        try
        {
            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);
        }
        catch
        {
            // 清理暫存目錄失敗時不中斷主流程
        }
    }

    /// <summary>僅當指定目錄存在且完全為空時安全刪除（避免誤刪直播續傳分片）。</summary>
    public static void TryDeleteEmptyDirectory(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        try
        {
            if (Directory.Exists(path) && !Directory.EnumerateFileSystemEntries(path).Any())
                Directory.Delete(path, recursive: false);
        }
        catch
        {
            // 清理空暫存目錄失敗時不中斷主流程
        }
    }

    /// <summary>非同步計算指定檔案的 SHA-256 十六進位雜湊字串。</summary>
    public static async Task<string> ComputeFileSha256Async(string filePath, CancellationToken cancellationToken = default)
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

    /// <summary>透過系統預設程式開啟網址、資料夾或檔案；必要時於無關聯應用程式時改以記事本開啟。</summary>
    public static void OpenWithShell(string target, bool fallbackToNotepad = false)
    {
        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        }
        catch (Win32Exception) when (fallbackToNotepad)
        {
            Process.Start("notepad.exe", $"\"{target}\"");
        }
    }

    extension(ReadOnlySpan<char> value)
    {
        /// <summary>清理外部工具輸出的無效欄位佔位字串（NA / N/A / None / Unknown...）。</summary>
        public ReadOnlySpan<char> CleanField()
        {
            ReadOnlySpan<char> trimmed = value.Trim();
            if (trimmed.IsEmpty ||
                trimmed is "NA" or "N/A" or "None" or "-" or "---" ||
                trimmed.StartsWith("Unknown", StringComparison.OrdinalIgnoreCase))
            {
                return default;
            }
            return trimmed;
        }

        /// <summary>將含單位的大小字串（如 "12.5 MiB"、"~3.2kB"）零配置解析為位元組數。</summary>
        public long ParseByteSize()
        {
            ReadOnlySpan<char> text = value.Trim();
            if (text.StartsWith('~'))
                text = text[1..].TrimStart();
            if (text.IsEmpty)
                return 0;

            int numEnd = 0;
            while (numEnd < text.Length && (char.IsAsciiDigit(text[numEnd]) || text[numEnd] == '.'))
                numEnd++;

            if (numEnd == 0 || !decimal.TryParse(text[..numEnd], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal number))
                return 0;

            ReadOnlySpan<char> unit = text[numEnd..].Trim();
            int unitEnd = 0;
            while (unitEnd < unit.Length && char.IsAsciiLetter(unit[unitEnd]))
                unitEnd++;
            unit = unit[..unitEnd];

            decimal multiplier;
            if (unit.Equals("KiB", StringComparison.OrdinalIgnoreCase) || unit.Equals("KB", StringComparison.OrdinalIgnoreCase))
                multiplier = 1024m;
            else if (unit.Equals("MiB", StringComparison.OrdinalIgnoreCase) || unit.Equals("MB", StringComparison.OrdinalIgnoreCase))
                multiplier = 1024m * 1024m;
            else if (unit.Equals("GiB", StringComparison.OrdinalIgnoreCase) || unit.Equals("GB", StringComparison.OrdinalIgnoreCase))
                multiplier = 1024m * 1024m * 1024m;
            else if (unit.Equals("B", StringComparison.OrdinalIgnoreCase))
                multiplier = 1m;
            else
                return 0;

            return (long)(number * multiplier);
        }
    }

    /// <summary>讀取已落盤檔案的實際磁碟大小並回報至進度顯示。</summary>
    public static void ReportFinalFileSize(
        string filePath,
        string? speed,
        IProgress<DownloadProgress>? progress,
        ProgressStage stage = ProgressStage.Download)
    {
        if (progress is null) return;
        try
        {
            var info = new FileInfo(filePath);
            if (info.Exists)
            {
                progress.Report(new DownloadProgress(
                    Progress: string.Empty,
                    Size: FormatSize(info.Length),
                    Speed: speed ?? string.Empty,
                    Eta: "00:00",
                    Stage: stage));
            }
        }
        catch
        {
            // 讀取最終檔案大小失敗不中斷主流程
        }
    }

    /// <summary>將位元組數格式化為 IEC 單位字串（B / KiB / MiB / GiB）。</summary>
    public static string FormatSize(long size)
    {
        const decimal KiB = 1024m;
        const decimal MiB = KiB * 1024m;
        const decimal GiB = MiB * 1024m;

        if (size >= GiB)
            return string.Format(CultureInfo.InvariantCulture, "{0:0.00} GiB", size / GiB);
        if (size >= MiB)
            return string.Format(CultureInfo.InvariantCulture, "{0:0.00} MiB", size / MiB);
        if (size >= KiB)
            return string.Format(CultureInfo.InvariantCulture, "{0:0.00} KiB", size / KiB);

        return $"{size} B";
    }
}
