using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Security.Principal;
using Microsoft.Win32;
using YTDLPGUI.Controls;

namespace YTDLPGUI.Utils;

/// <summary>共用 HTTP 用戶端、安全刪檔與位元組大小解析／格式化輔助類別。</summary>
internal static class Helper
{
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

    /// <summary>將含單位的大小字串（如 "12.5 MiB"、"~3.2kB"）零配置解析為位元組數。</summary>
    public static long GetSize(ReadOnlySpan<char> text)
    {
        text = text.Trim();
        if (text.StartsWith('~'))
            text = text[1..].TrimStart();
        if (text.IsEmpty)
            return 0;

        int numEnd = 0;
        while (numEnd < text.Length && (char.IsAsciiDigit(text[numEnd]) || text[numEnd] == '.'))
            numEnd++;

        if (numEnd == 0 || !decimal.TryParse(text[..numEnd], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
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

        return (long)(value * multiplier);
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
