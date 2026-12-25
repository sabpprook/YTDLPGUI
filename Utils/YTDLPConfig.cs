using System.Text;

namespace YTDLPGUI.Utils;

/// <summary>輸出檔名模版快速預設項。</summary>
internal sealed record OutputTemplatePreset(string Name, string Template);

/// <summary>
/// 管理應用程式目錄下的 yt-dlp.gui.conf 設定檔讀寫，以及下載共用基礎參數建置。
/// 檔名刻意區隔於 yt-dlp.conf，避免 CLI 直接執行 yt-dlp 時誤載入 GUI 設定；
/// 設定檔內亦會寫入 --ignore-config，避免 GUI 下載時受外部全域或 CLI 的 yt-dlp.conf 干擾。
/// </summary>
internal sealed class YTDLPConfig
{
    public const string ProgressPrefix = "PROG|";
    public const string ItemPrefix = "ITEM|";
    public const string FilePrefix = "FILE|";
    public const string DefaultOutputTemplate = "%(title)s.%(ext)s";
    private const string DownloadPathCommentPrefix = "# ytdlpgui.download_path=";
    private const string LogThemeCommentPrefix = "# ytdlpgui.log_theme=";

    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    private static readonly string[] ManagedDefaultLines =
    [
        "--ignore-config",
        "--encoding \"UTF-8\"",
        "--retries 10",
        "--fragment-retries 10",
        "--retry-sleep 5",
        "--retry-sleep fragment:10",
        "--windows-filenames",
        "--parse-metadata \":(?P<meta_synopsis>)\"",
        "--parse-metadata \":(?P<meta_purl>)\""
    ];

    private static readonly string[] ManagedDefaultPrefixes =
    [
        "--convert-thumbnails ",
        "--ppa \"ThumbnailsConvertor:",
        "--parse-metadata \":(?P<meta_",
        "--encoding ",
        "--retries ",
        "--fragment-retries ",
        "--retry-sleep "
    ];

    public static readonly IReadOnlyList<OutputTemplatePreset> OutputPresets =
    [
        new("一般下載", DefaultOutputTemplate),
        new("頻道＋日期歸檔", "[%(upload_date>%Y-%m-%d)s] %(title)s [%(channel,uploader)s].%(ext)s"),
        new("播放清單（資料夾＋編號）", "%(playlist_title,playlist|.)s/%(playlist_index&{:02d} - |)s%(title)s.%(ext)s"),
        new("音樂專輯（演出者／專輯）", "%(album_artist,artist,uploader|Unknown Artist)s/%(album,playlist_title|Singles)s/%(track_number,playlist_index&{:02d} - |)s%(track,title)s.%(ext)s"),
        new("音樂單曲（演出者 - 歌名）", "%(artist,uploader&{} - |)s%(track,title)s.%(ext)s"),
    ];

    public static string ConfigPath => Path.Combine(fmBinary.BinDirectory, "yt-dlp.gui.conf");
    public static string CookiesPath => Path.Combine(fmBinary.BinDirectory, "cookies.txt");

    // GUI 下載資料夾與主控台配色主題（以註解形式保存於 yt-dlp.gui.conf，免載入 System.Configuration / XML 子系統）
    public string DownloadPath { get; set; } = string.Empty;
    public string LogTheme { get; set; } = "crimson";

    // 輸出檔名模版
    public string OutputTemplate { get; set; } = DefaultOutputTemplate;

    // 下載與效能設定
    public bool UseCookies { get; set; }
    public bool YtMusicHighQuality { get; set; }
    public string LimitRate { get; set; } = "無限制";
    public string ConcurrentFragments { get; set; } = "3";

    // 播放清單與直播
    public bool PlayList { get; set; }
    public string PlaylistItems { get; set; } = string.Empty;
    public bool LiveFromStart { get; set; }

    // 字幕設定（轉換格式與語言獨立設定）
    public bool WriteSubs { get; set; }
    public bool EmbedSubs { get; set; }
    public string ConvertSubs { get; set; } = "none";
    public string SubLangs { get; set; } = "en,ja,zh-Hant,-live_chat";

    // 中繼資料與縮圖後處理
    public bool WriteThumbnail { get; set; }
    public bool EmbedMetadata { get; set; } = true;
    public bool EmbedThumbnail { get; set; } = true;
    public bool EmbedChapters { get; set; } = true;

    /// <summary>保留使用者手動加入 yt-dlp.gui.conf 的其他自訂參數行，儲存時原樣寫回。</summary>
    public List<string> ExtraLines { get; } = [];

    /// <summary>建立預設設定（若程式目錄已有 cookies.txt 會自動啟用）。</summary>
    public static YTDLPConfig CreateDefault() => new()
    {
        OutputTemplate = DefaultOutputTemplate,
        UseCookies = File.Exists(CookiesPath),
        YtMusicHighQuality = false,
        LimitRate = "無限制",
        ConcurrentFragments = "3",
        PlayList = false,
        PlaylistItems = string.Empty,
        LiveFromStart = false,
        WriteSubs = false,
        EmbedSubs = false,
        ConvertSubs = "none",
        SubLangs = "en,ja,zh-Hant,-live_chat",
        WriteThumbnail = false,
        EmbedMetadata = true,
        EmbedThumbnail = true,
        EmbedChapters = true
    };

    /// <summary>確保 yt-dlp.gui.conf 存在並讀取目前設定。</summary>
    public static YTDLPConfig EnsureAndLoad()
    {
        if (!File.Exists(ConfigPath))
        {
            var def = CreateDefault();
            def.Save();
            return def;
        }

        return Load();
    }

    /// <summary>
    /// 組裝下載共用基礎參數：引用 yt-dlp.gui.conf、單次執行即時輸出影片中繼資料（ITEM|）與結構化進度（PROG|）。
    /// 若啟用 --live-from-start，額外指定 .ytdlp_tmp 集中暫存大量分片（下載成功後由 YTDLP 自動清理）。
    /// </summary>
    public static List<string> BuildBaseDownloadArguments(
        string url,
        string downloadPath,
        out string? tempDirectory,
        out YTDLPConfig config)
    {
        config = EnsureAndLoad();
        tempDirectory = null;

        List<string> args =
        [
            "--config-locations", ConfigPath,
            url,
            "--ffmpeg-location", fmBinary.BinDirectory
        ];

        if (!string.IsNullOrWhiteSpace(downloadPath))
        {
            args.Add("-P");
            args.Add(downloadPath);

            if (config.LiveFromStart)
            {
                tempDirectory = Helper.GetTempDirectory(downloadPath);
                args.Add("-P");
                args.Add($"temp:{tempDirectory}");
            }
        }

        // 單次執行同時取得中繼資料與進度，避免播放清單重複解析造成啟動延遲
        args.Add("--no-simulate");
        args.Add("--no-quiet");
        args.Add("--print");
        args.Add($"pre_process:{ItemPrefix}%(.{{id,title,webpage_url,original_url,thumbnail,playlist_index,playlist_count}})j");
        args.Add("--progress");
        args.Add("--newline");
        args.Add("--progress-template");
        args.Add($"download:{ProgressPrefix}%(progress._percent_str)s|%(progress._total_bytes_str)s|%(progress._total_bytes_estimate_str)s|%(progress._downloaded_bytes_str)s|%(progress._speed_str)s|%(progress._eta_str)s|%(progress.fragment_index)s|%(progress.fragment_count)s|%(info.format_id)s");

        return args;
    }

    /// <summary>解析現有的 yt-dlp.gui.conf 並還原設定物件。</summary>
    public static YTDLPConfig Load()
    {
        if (!File.Exists(ConfigPath))
            return CreateDefault();

        var cfg = new YTDLPConfig
        {
            WriteThumbnail = false,
            EmbedMetadata = false,
            EmbedThumbnail = false,
            EmbedChapters = false
        };

        foreach (string raw in File.ReadLines(ConfigPath, Encoding.UTF8))
        {
            ReadOnlySpan<char> line = raw.AsSpan().Trim();
            if (line.IsEmpty)
                continue;

            if (line.StartsWith(DownloadPathCommentPrefix, StringComparison.OrdinalIgnoreCase))
            {
                cfg.DownloadPath = line[DownloadPathCommentPrefix.Length..].Trim().ToString();
                continue;
            }

            if (line.StartsWith(LogThemeCommentPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string themeId = line[LogThemeCommentPrefix.Length..].Trim().ToString();
                if (!string.IsNullOrEmpty(themeId))
                    cfg.LogTheme = themeId;
                continue;
            }

            if (line[0] == '#')
                continue;

            if (TryReadOptionValue(line, "-o", out string outputTemplate) ||
                TryReadOptionValue(line, "--output", out outputTemplate))
            {
                if (!string.IsNullOrEmpty(outputTemplate))
                    cfg.OutputTemplate = outputTemplate;
            }
            else if (line.StartsWith("--cookies ", StringComparison.OrdinalIgnoreCase))
            {
                cfg.UseCookies = true;
            }
            else if (line.StartsWith("--extractor-args ", StringComparison.OrdinalIgnoreCase) &&
                     line.Contains("youtube:", StringComparison.OrdinalIgnoreCase))
            {
                if (line.Contains("web_music", StringComparison.OrdinalIgnoreCase))
                    cfg.YtMusicHighQuality = true;
            }
            else if (TryReadOptionValue(line, "--limit-rate", out string limitRate))
            {
                if (!string.IsNullOrEmpty(limitRate))
                    cfg.LimitRate = limitRate.ToUpperInvariant();
            }
            else if (TryReadOptionValue(line, "--concurrent-fragments", out string fragments))
            {
                if (!string.IsNullOrEmpty(fragments))
                    cfg.ConcurrentFragments = fragments;
            }
            else if (line.Equals("--yes-playlist", StringComparison.OrdinalIgnoreCase))
            {
                cfg.PlayList = true;
            }
            else if (line.Equals("--no-playlist", StringComparison.OrdinalIgnoreCase))
            {
                cfg.PlayList = false;
            }
            else if (TryReadOptionValue(line, "--playlist-items", out string playlistItems))
            {
                cfg.PlaylistItems = playlistItems;
            }
            else if (line.Equals("--live-from-start", StringComparison.OrdinalIgnoreCase))
            {
                cfg.LiveFromStart = true;
            }
            else if (line.Equals("--write-subs", StringComparison.OrdinalIgnoreCase))
            {
                cfg.WriteSubs = true;
            }
            else if (line.Equals("--embed-subs", StringComparison.OrdinalIgnoreCase))
            {
                cfg.EmbedSubs = true;
            }
            else if (TryReadOptionValue(line, "--convert-subs", out string convertSubs))
            {
                if (!string.IsNullOrEmpty(convertSubs))
                    cfg.ConvertSubs = convertSubs.ToLowerInvariant();
            }
            else if (TryReadOptionValue(line, "--sub-format", out _))
            {
                // 舊版設定參數，已改由 --convert-subs 控制，讀取時自動略過以免殘留於自訂區
            }
            else if (TryReadOptionValue(line, "--sub-langs", out string subLangs))
            {
                if (!string.IsNullOrEmpty(subLangs))
                    cfg.SubLangs = subLangs;
            }
            else if (line.Equals("--write-thumbnail", StringComparison.OrdinalIgnoreCase))
            {
                cfg.WriteThumbnail = true;
            }
            else if (line.Equals("--embed-metadata", StringComparison.OrdinalIgnoreCase))
            {
                cfg.EmbedMetadata = true;
            }
            else if (line.Equals("--embed-thumbnail", StringComparison.OrdinalIgnoreCase))
            {
                cfg.EmbedThumbnail = true;
            }
            else if (line.Equals("--embed-chapters", StringComparison.OrdinalIgnoreCase))
            {
                cfg.EmbedChapters = true;
            }
            else if (IsManagedDefaultLine(line))
            {
                // 由程式統一管理的隱藏預設參數，儲存時會自動重新輸出
            }
            else
            {
                cfg.ExtraLines.Add(line.ToString());
            }
        }

        return cfg;
    }

    /// <summary>將目前設定寫入無 BOM 的 UTF-8 yt-dlp.gui.conf。</summary>
    public void Save()
    {
        var sb = new StringBuilder(512);
        sb.AppendLine("# yt-dlp configuration managed by YTDLPGUI");
        if (!string.IsNullOrWhiteSpace(DownloadPath))
            sb.AppendLine($"{DownloadPathCommentPrefix}{DownloadPath.Trim()}");
        if (!string.IsNullOrWhiteSpace(LogTheme))
            sb.AppendLine($"{LogThemeCommentPrefix}{LogTheme.Trim()}");
        sb.AppendLine();

        // 基礎穩定性與編碼設定（--ignore-config 阻斷外部全域設定檔覆寫）
        foreach (string line in ManagedDefaultLines)
            sb.AppendLine(line);

        // 輸出檔名模版
        string outTemplate = string.IsNullOrWhiteSpace(OutputTemplate) ? DefaultOutputTemplate : OutputTemplate.Trim();
        sb.AppendLine($"-o \"{outTemplate}\"");

        // 下載與效能設定（啟用 cookies.txt 與 web_music 可解鎖 256K 高音質音軌）
        if (UseCookies)
            sb.AppendLine($"--cookies \"{CookiesPath}\"");

        sb.AppendLine(UseCookies && YtMusicHighQuality
            ? "--extractor-args \"youtube:lang=zh-TW;player_client=web_music,default;player_skip=configs;\""
            : "--extractor-args \"youtube:lang=zh-TW;player_skip=configs;\"");

        if (!string.IsNullOrWhiteSpace(LimitRate) && LimitRate != "無限制")
            sb.AppendLine($"--limit-rate {LimitRate.Trim()}");

        if (!string.IsNullOrWhiteSpace(ConcurrentFragments))
            sb.AppendLine($"--concurrent-fragments {ConcurrentFragments.Trim()}");

        // 播放清單與直播
        sb.AppendLine(PlayList ? "--yes-playlist" : "--no-playlist");
        if (PlayList && !string.IsNullOrWhiteSpace(PlaylistItems))
            sb.AppendLine($"--playlist-items {PlaylistItems.Trim()}");

        if (LiveFromStart)
            sb.AppendLine("--live-from-start");

        // 字幕設定
        if (WriteSubs)
            sb.AppendLine("--write-subs");

        if (EmbedSubs)
            sb.AppendLine("--embed-subs");

        if (!string.IsNullOrWhiteSpace(ConvertSubs) &&
            !ConvertSubs.Equals("none", StringComparison.OrdinalIgnoreCase))
            sb.AppendLine($"--convert-subs {ConvertSubs.Trim()}");

        if (!string.IsNullOrWhiteSpace(SubLangs))
            sb.AppendLine($"--sub-langs \"{SubLangs.Trim()}\"");

        // 中繼資料、縮圖與章節
        if (WriteThumbnail)
            sb.AppendLine("--write-thumbnail");

        if (EmbedMetadata)
            sb.AppendLine("--embed-metadata");

        if (EmbedThumbnail)
            sb.AppendLine("--embed-thumbnail");

        // 隱藏規則：只要啟用任何縮圖功能，自動轉為最高品質 JPEG 確保播放器相容
        if (EmbedThumbnail || WriteThumbnail)
        {
            sb.AppendLine("--convert-thumbnails jpg");
            sb.AppendLine("--ppa \"ThumbnailsConvertor:-q:v 1\"");
        }

        if (EmbedChapters)
            sb.AppendLine("--embed-chapters");

        if (ExtraLines.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("# Custom options");
            foreach (string extra in ExtraLines)
                sb.AppendLine(extra);
        }

        File.WriteAllText(ConfigPath, sb.ToString(), Utf8NoBom);
    }

    private static bool IsManagedDefaultLine(ReadOnlySpan<char> line)
    {
        if (line.Equals("--ignore-config", StringComparison.OrdinalIgnoreCase) ||
            line.Equals("--windows-filenames", StringComparison.OrdinalIgnoreCase))
            return true;

        foreach (string prefix in ManagedDefaultPrefixes)
        {
            if (line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static bool TryReadOptionValue(ReadOnlySpan<char> line, ReadOnlySpan<char> optionName, out string value)
    {
        if (line.Length > optionName.Length &&
            line.StartsWith(optionName, StringComparison.OrdinalIgnoreCase) &&
            line[optionName.Length] == ' ')
        {
            value = line[(optionName.Length + 1)..].Trim().Trim('"').ToString();
            return true;
        }

        value = string.Empty;
        return false;
    }
}
