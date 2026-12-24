using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace YTDLPGUI.Utils;

/// <summary>由主畫面 UI 傳入的單次下載格式與後處理選項。</summary>
internal sealed record DownloadOptions(
    string DownloadPath,
    int TabIndex,
    bool VideoDefault,
    bool VideoCustom,
    string VideoMaxRes,
    string VideoCodec,
    string AudioCodec,
    bool UseMkv,
    string ConvertFormat,
    string ConvertBitrate,
    bool SplitChapters = false,
    bool NormalizeLoudness = false);

/// <summary>下載與後處理進度所處階段（用於切換 UI 配色與小卡標題）。</summary>
internal enum ProgressStage
{
    Download,
    Transcode,
    Normalize
}

/// <summary>即時回報至主畫面的下載進度快照。</summary>
internal sealed record DownloadProgress(
    string Progress = "",
    string Size = "",
    string Speed = "",
    string Eta = "",
    ProgressStage Stage = ProgressStage.Download);

[JsonSerializable(typeof(YTDLP.Info))]
internal sealed partial class YtdlpJsonContext : JsonSerializerContext;

/// <summary>封裝 yt-dlp 下載、ffprobe 音訊探測與 ffmpeg 轉檔／響度正規化與即時進度解析。</summary>
internal static partial class YTDLP
{
    private const string LoudnormFilter = "loudnorm=I=-14:TP=-1.5:LRA=11";
    private const double BitrateTolerance = 1.05;

    /// <summary>由 pre_process:ITEM| JSON 反序列化的單筆影片／曲目資訊。</summary>
    public sealed class Info
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("webpage_url")]
        public string? WebpageUrl { get; set; }

        [JsonPropertyName("original_url")]
        public string? OriginalUrl { get; set; }

        [JsonPropertyName("url")]
        public string? FlatUrl { get; set; }

        [JsonPropertyName("thumbnail")]
        public string? Thumbnail { get; set; }

        [JsonPropertyName("playlist_index")]
        public int? PlaylistIndex { get; set; }

        [JsonPropertyName("playlist_count")]
        public int? PlaylistCount { get; set; }

        [JsonIgnore]
        public string EffectiveUrl =>
            !string.IsNullOrWhiteSpace(WebpageUrl) ? WebpageUrl :
            !string.IsNullOrWhiteSpace(OriginalUrl) ? OriginalUrl :
            !string.IsNullOrWhiteSpace(FlatUrl) ? FlatUrl :
            Id;

        [JsonIgnore]
        public string DisplayTitle =>
            PlaylistIndex is > 0
                ? (PlaylistCount is > 0 ? $"[{PlaylistIndex}/{PlaylistCount}] {Title}" : $"[{PlaylistIndex}] {Title}")
                : Title;
    }

    /// <summary>單次 ffprobe 探測結果（音軌位元率與總時長）。</summary>
    private readonly record struct AudioProbeInfo(long? BitrateBps, double? DurationSeconds);

    /// <summary>解析 ffmpeg -progress pipe:1 串流區塊的狀態機。</summary>
    private struct FfmpegProgressState
    {
        public long OutTimeUs;
        public long TotalSize;
        public string Speed;
        public string Bitrate;

        public void ConsumeLine(string line)
        {
            int eq = line.IndexOf('=');
            if (eq <= 0) return;

            ReadOnlySpan<char> key = line.AsSpan(0, eq).Trim();
            ReadOnlySpan<char> val = line.AsSpan(eq + 1).Trim();

            if (key.SequenceEqual("out_time_us") || key.SequenceEqual("out_time_ms"))
            {
                // ffmpeg 的 out_time_ms 實際單位同為微秒，優先使用 out_time_us
                if (key.SequenceEqual("out_time_us") || OutTimeUs == 0)
                {
                    if (long.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out long us) && us >= 0)
                        OutTimeUs = us;
                }
            }
            else if (key.SequenceEqual("total_size"))
            {
                if (long.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out long bytes) && bytes >= 0)
                    TotalSize = bytes;
            }
            else if (key.SequenceEqual("speed"))
            {
                ReadOnlySpan<char> cleaned = CleanFieldSpan(val);
                if (!cleaned.IsEmpty)
                    Speed = cleaned.ToString();
            }
            else if (key.SequenceEqual("bitrate"))
            {
                ReadOnlySpan<char> cleaned = CleanFieldSpan(val);
                if (!cleaned.IsEmpty)
                    Bitrate = cleaned.ToString();
            }
        }

        public readonly DownloadProgress BuildSnapshot(string stageLabel, ProgressStage stage, double? durationSeconds, bool isEnd)
        {
            string pctText;
            if (isEnd)
            {
                pctText = $"{stageLabel} 100%";
            }
            else if (durationSeconds is > 0)
            {
                double pct = Math.Clamp(OutTimeUs / (durationSeconds.Value * 1_000_000.0) * 100.0, 0.0, 99.9);
                pctText = string.Format(CultureInfo.InvariantCulture, "{0} {1:0.0}%", stageLabel, pct);
            }
            else if (OutTimeUs > 0)
            {
                TimeSpan elapsed = TimeSpan.FromMicroseconds(OutTimeUs);
                pctText = elapsed.TotalHours >= 1
                    ? $"{stageLabel} {elapsed:hh\\:mm\\:ss}"
                    : $"{stageLabel} {elapsed:mm\\:ss}";
            }
            else
            {
                pctText = $"{stageLabel} 0.0%";
            }

            string sizeText = TotalSize > 0 ? Helper.FormatSize(TotalSize) : string.Empty;
            string speedText = !string.IsNullOrEmpty(Speed) ? Speed : (Bitrate ?? string.Empty);

            string etaText = string.Empty;
            if (isEnd)
            {
                etaText = "00:00";
            }
            else if (durationSeconds is > 0 && TryParseSpeedMultiplier(Speed, out double mult) && mult > 0.01)
            {
                double remainingSec = Math.Max(0.0, durationSeconds.Value - OutTimeUs / 1_000_000.0) / mult;
                etaText = FormatEta(remainingSec);
            }

            return new DownloadProgress(pctText, sizeText, speedText, etaText, stage);
        }
    }

    [GeneratedRegex(@"(\d+(?:\.\d+)?%)\s+of\s+~?\s*(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|B))\s+at\s+(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|B)/s)\s+ETA\s+([\d:]+)", RegexOptions.IgnoreCase)]
    private static partial Regex StandardProgressRegex();

    [GeneratedRegex(@"(\d+):\s*\[download\]\s+(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|B))\s+at\s+(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|B)/s).*\(frag\s*(\d+)\)", RegexOptions.IgnoreCase)]
    private static partial Regex LiveProgressRegex();

    [GeneratedRegex(@"^\s*(\d+):\s*$")]
    private static partial Regex StreamPrefixRegex();

    [GeneratedRegex(@"size=\s*(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|kB|MB|GB|B))\s+time=(\d{2}:\d{2}:\d{2})(?:\.\d+)?\s+bitrate=\s*([^\s]+)(?:.*?speed=\s*([^\s]+))?", RegexOptions.IgnoreCase)]
    private static partial Regex FfmpegProgressRegex();

    private static readonly ConcurrentDictionary<int, Process> ActiveProcesses = new();

    private static string YtDlpPath => Path.Combine(fmBinary.BinDirectory, "yt-dlp.exe");
    private static string FfmpegPath => Path.Combine(fmBinary.BinDirectory, "ffmpeg.exe");
    private static string FfprobePath => Path.Combine(fmBinary.BinDirectory, "ffprobe.exe");

    /// <summary>強制中止所有執行中的 yt-dlp、ffprobe 與 ffmpeg 行程樹。</summary>
    public static void AbortAll()
    {
        foreach (var (_, process) in ActiveProcesses)
            TryKillProcess(process);
    }

    /// <summary>從 YTDLPConfig 取得基礎參數，附加 UI 的 VIDEO / AUDIO 格式與後處理選項。</summary>
    public static IReadOnlyList<string> BuildDownloadArguments(string url, DownloadOptions options, out string? tempDirectory)
    {
        var args = YTDLPConfig.BuildBaseDownloadArguments(url, options.DownloadPath, out tempDirectory, out var config);

        if (options.TabIndex == 0)
        {
            args.Add("-f");
            args.Add("bv*+ba/b");

            if (options.VideoCustom)
            {
                List<string> sortTerms = [];
                if (!string.IsNullOrWhiteSpace(options.VideoMaxRes))
                    sortTerms.Add($"res:{options.VideoMaxRes}");

                string? vcodecSort = options.VideoCodec switch
                {
                    "avc" => "vcodec:h264",
                    "vp9" => "vcodec:vp9",
                    "av1" => "vcodec:av01",
                    _ => null
                };
                if (vcodecSort is not null)
                    sortTerms.Add(vcodecSort);

                string? acodecSort = options.AudioCodec switch
                {
                    "mp4a" => "acodec:m4a",
                    "opus" => "acodec:opus",
                    _ => null
                };
                if (acodecSort is not null)
                    sortTerms.Add(acodecSort);

                if (sortTerms.Count > 0)
                {
                    args.Add("-S");
                    args.Add(string.Join(",", sortTerms));
                }

                args.Add("--merge-output-format");
                args.Add(options.UseMkv ? "mkv" : "mp4");
            }
            else
            {
                args.Add("--merge-output-format");
                args.Add("mp4");
            }

            args.Add("--print");
            args.Add($"after_move:{YTDLPConfig.FilePrefix}%(filepath)s");
        }
        else if (options.TabIndex == 1)
        {
            args.Add("-f");
            args.Add("ba/b");

            // yt-dlp 的 --embed-subs 僅支援影片容器（mp4/webm/mkv），純音訊皆無法安全內嵌
            // 因此一律停用內嵌；若使用者開啟下載或內嵌字幕，改為輸出外掛 .lrc 同步歌詞檔
            args.Add("--no-embed-subs");
            if (config.WriteSubs || config.EmbedSubs)
            {
                args.Add("--write-subs");
                args.Add("--convert-subs");
                args.Add("lrc");
            }

            // M4A 優先抓取原生 m4a 音軌；MP3 / FLAC / BEST 抓最高品質原生音軌
            // yt-dlp 一律只做無損音軌分離（--audio-format best）與內嵌中繼資料／封面／章節，
            // 實際轉檔（m4a / mp3 / flac）與響度正規化統一由後續 ffprobe + ffmpeg 執行並回報即時進度
            if (options.ConvertFormat == "m4a")
            {
                args.Add("-S");
                args.Add("acodec:m4a");
            }

            args.Add("--extract-audio");
            args.Add("--audio-format");
            args.Add("best");

            args.Add("--print");
            args.Add($"after_move:{YTDLPConfig.FilePrefix}%(filepath)s");

            if (options.SplitChapters)
            {
                args.Add("--split-chapters");
                args.Add("-o");
                args.Add("chapter:%(title)s/%(section_number)02d - %(section_title)s.%(ext)s");
            }
        }

        Debug.WriteLine(string.Join(" ", args));
        return args;
    }

    /// <summary>執行 yt-dlp 下載，並於 AUDIO 模式自動串接 ffprobe 探測與 ffmpeg 轉檔（含即時進度與最終檔案大小回報）。</summary>
    public static async Task DownloadAsync(
        string url,
        DownloadOptions options,
        IProgress<DownloadProgress>? progress = null,
        Action<Info>? onItemStarted = null,
        CancellationToken cancellationToken = default)
    {
        var args = BuildDownloadArguments(url, options, out string? tempDirectory);
        (string frag, long size) liveAudio = ("0", 0);
        (string frag, long size) liveVideo = ("0", 0);
        var streamSizes = new ConcurrentDictionary<string, long>(StringComparer.Ordinal);
        var downloadedFiles = new ConcurrentQueue<string>();
        var recentStageLines = new ConcurrentQueue<string>();
        bool willPostProcessAudio = options.TabIndex == 1 && IsManagedAudioFormat(options.ConvertFormat);

        var (exitCode, stderr) = await RunManagedProcessAsync(
            YtDlpPath,
            args,
            redirectStdout: true,
            redirectStderr: true,
            onStdoutLine: line =>
            {
                Debug.WriteLine(line);
                if (TryParseItem(line, out var item))
                {
                    liveAudio = ("0", 0);
                    liveVideo = ("0", 0);
                    streamSizes.Clear();
                    onItemStarted?.Invoke(item);
                    return;
                }

                if (TryParseOutputFile(line, out string outputPath))
                {
                    downloadedFiles.Enqueue(outputPath);
                    // VIDEO 合併落盤或 AUDIO BEST 不走後續轉檔時，立即以實際磁碟大小更新 UI（避免停留在音訊串流大小）
                    if (!willPostProcessAudio)
                        ReportFinalFileSize(outputPath, speed: string.Empty, progress, ProgressStage.Download);
                    return;
                }

                if (TryParseProgress(line, ref liveAudio, ref liveVideo, streamSizes, out var parsed))
                {
                    progress?.Report(parsed);
                    return;
                }

                recentStageLines.Enqueue(line);
                while (recentStageLines.Count > 8)
                    recentStageLines.TryDequeue(out _);
            },
            onStderrLine: line =>
            {
                Debug.WriteLine($"[stderr] {line}");
                if (TryParseProgress(line, ref liveAudio, ref liveVideo, streamSizes, out var parsed))
                    progress?.Report(parsed);
            },
            cancellationToken).ConfigureAwait(false);

        if (exitCode != 0)
        {
            string stages = string.Join(Environment.NewLine, recentStageLines);
            string details = (string.IsNullOrWhiteSpace(stderr), string.IsNullOrWhiteSpace(stages)) switch
            {
                (false, false) => $"{stderr}{Environment.NewLine}{Environment.NewLine}最近執行階段：{Environment.NewLine}{stages}",
                (false, true) => stderr,
                (true, false) => stages,
                _ => $"yt-dlp 執行失敗 (ExitCode: {exitCode})。"
            };
            throw new InvalidOperationException(details);
        }

        // AUDIO 模式統一由 ffprobe + ffmpeg 進行位元率判斷、格式轉換（m4a/mp3/flac）與響度正規化
        if (options.TabIndex == 1 && IsManagedAudioFormat(options.ConvertFormat) && !downloadedFiles.IsEmpty)
        {
            await PostProcessAudioFilesAsync([.. downloadedFiles], options, progress, cancellationToken).ConfigureAwait(false);
        }

        // 直播從頭下載成功完成後自動清理暫存分片目錄（失敗或中止時保留以利續傳）
        if (!string.IsNullOrEmpty(tempDirectory))
            Helper.TryDeleteDirectory(tempDirectory);
    }

    private static bool IsManagedAudioFormat(string format) =>
        format is "m4a" or "mp3" or "flac";

    // ─── 共用受控子行程執行器 ──────────────────────────────────

    private static async Task<(int ExitCode, string Stderr)> RunManagedProcessAsync(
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

    // ─── ffprobe 音訊探測與 ffmpeg 統一轉檔管線 ────────────────

    /// <summary>
    /// 針對下載完成的音檔統一進行 ffprobe 探測與 ffmpeg 轉檔：
    /// 1. 來源格式與目標格式不同（如轉 MP3 / FLAC / 跨容器 M4A）→ 一律轉檔並刪除中間檔；
    /// 2. 勾選響度正規化 → 一律轉檔套用 EBU R128 loudnorm；
    /// 3. 同格式且未正規化（M4A / MP3）→ 僅當原檔位元率明顯高於目標音質（> 105%）時才降碼，否則免重轉；
    /// 4. 轉檔過程即時解析 ffmpeg -progress pipe:1 回報進度、速度與剩餘時間，完成後以實際磁碟大小更新檔案大小。
    /// </summary>
    private static async Task PostProcessAudioFilesAsync(
        IReadOnlyList<string> reportedFiles,
        DownloadOptions options,
        IProgress<DownloadProgress>? progress,
        CancellationToken cancellationToken)
    {
        long targetBitrateBps = ParseBitrateBps(options.ConvertBitrate);
        string targetFormat = options.ConvertFormat;
        List<string> targetFiles = CollectAudioFiles(reportedFiles, options.SplitChapters);

        foreach (string sourcePath in targetFiles)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string sourceExt = Path.GetExtension(sourcePath).TrimStart('.').ToLowerInvariant();
            bool sameFormat = string.Equals(sourceExt, targetFormat, StringComparison.OrdinalIgnoreCase);
            string finalPath = sameFormat ? sourcePath : Path.ChangeExtension(sourcePath, "." + targetFormat);

            AudioProbeInfo probe = await ProbeAudioAsync(sourcePath, cancellationToken).ConfigureAwait(false);

            bool needTranscode = !sameFormat || options.NormalizeLoudness;
            if (!needTranscode && targetFormat is "m4a" or "mp3" && targetBitrateBps > 0)
            {
                // 允許 5% 容器／VBR 波動容忍（例如 YouTube 128K 原生 M4A 實測約 129.5K，設 128K 時不重複轉檔）
                if (probe.BitrateBps is > 0 && probe.BitrateBps.Value > (long)(targetBitrateBps * BitrateTolerance))
                    needTranscode = true;
            }

            if (!needTranscode)
            {
                ReportFinalFileSize(sourcePath, speed: string.Empty, progress);
                continue;
            }

            await TranscodeAudioAsync(
                sourcePath,
                finalPath,
                sourceExt,
                targetFormat,
                options.ConvertBitrate,
                options.NormalizeLoudness,
                probe.DurationSeconds,
                progress,
                cancellationToken).ConfigureAwait(false);
        }
    }

    private static List<string> CollectAudioFiles(IReadOnlyList<string> reportedFiles, bool splitChapters)
    {
        List<string> files = [];
        HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);

        void TryAdd(string path)
        {
            if (File.Exists(path) && seen.Add(path))
                files.Add(path);
        }

        foreach (string path in reportedFiles)
        {
            TryAdd(path);

            if (splitChapters)
            {
                string ext = Path.GetExtension(path);
                string? dir = Path.GetDirectoryName(path);
                string chapterDir = Path.Combine(dir ?? string.Empty, Path.GetFileNameWithoutExtension(path));
                if (!string.IsNullOrEmpty(ext) && Directory.Exists(chapterDir))
                {
                    foreach (string chapterFile in Directory.EnumerateFiles(chapterDir, "*" + ext))
                        TryAdd(chapterFile);
                }
            }
        }

        return files;
    }

    /// <summary>單次呼叫 ffprobe 取得音軌位元率（優先 stream，次選 format）與總時長。</summary>
    private static async Task<AudioProbeInfo> ProbeAudioAsync(string filePath, CancellationToken cancellationToken)
    {
        if (!File.Exists(FfprobePath))
            return default;

        string[] args =
        [
            "-v", "error",
            "-select_streams", "a:0",
            "-show_entries", "stream=bit_rate,duration:format=bit_rate,duration",
            "-of", "default=noprint_wrappers=1",
            filePath
        ];

        long? bitrate = null;
        double? duration = null;

        var (exitCode, _) = await RunManagedProcessAsync(
            FfprobePath,
            args,
            redirectStdout: true,
            redirectStderr: false,
            onStdoutLine: line =>
            {
                int eq = line.IndexOf('=');
                if (eq <= 0) return;

                ReadOnlySpan<char> key = line.AsSpan(0, eq).Trim();
                ReadOnlySpan<char> val = line.AsSpan(eq + 1).Trim();

                // stream 區塊會先於 format 區塊輸出，優先採用第一個有效正值（stream bit_rate），無則自動退回 format
                if (bitrate is null && key.SequenceEqual("bit_rate") &&
                    long.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out long bps) && bps > 0)
                {
                    bitrate = bps;
                }
                else if (key.SequenceEqual("duration") &&
                         double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out double dur) && dur > 0)
                {
                    duration = dur;
                }
            },
            onStderrLine: null,
            cancellationToken).ConfigureAwait(false);

        return exitCode == 0 ? new AudioProbeInfo(bitrate, duration) : default;
    }

    /// <summary>
    /// 以 ffmpeg 統一執行 M4A / MP3 / FLAC 轉檔與響度正規化（原生保留中繼資料、章節與內嵌封面），
    /// 透過 -progress pipe:1 即時回報進度給 UI，完成後原子替換並更新最終檔案大小。
    /// </summary>
    private static async Task TranscodeAudioAsync(
        string sourcePath,
        string finalPath,
        string sourceExt,
        string targetFormat,
        string targetBitrate,
        bool normalize,
        double? durationSeconds,
        IProgress<DownloadProgress>? progress,
        CancellationToken cancellationToken)
    {
        string dir = Path.GetDirectoryName(finalPath) ?? string.Empty;
        string baseName = Path.GetFileNameWithoutExtension(finalPath);
        string tempPath = Path.Combine(dir, $"{baseName}.ytdlpgui_tmp.{targetFormat}");

        try
        {
            List<string> args = BuildFfmpegAudioArgs(
                sourcePath,
                tempPath,
                sourceIsOgg: sourceExt is "opus" or "ogg",
                targetFormat,
                targetBitrate,
                normalize);

            ProgressStage stage = normalize ? ProgressStage.Normalize : ProgressStage.Transcode;
            string stageLabel = normalize ? "正規化" : "轉檔";
            progress?.Report(new DownloadProgress(
                Progress: $"{stageLabel} 0.0%",
                Size: "0 B",
                Speed: string.Empty,
                Eta: "--:--",
                Stage: stage));

            var state = new FfmpegProgressState();

            var (exitCode, stderr) = await RunManagedProcessAsync(
                FfmpegPath,
                args,
                redirectStdout: true,
                redirectStderr: true,
                onStdoutLine: line =>
                {
                    if (line.StartsWith("progress=", StringComparison.Ordinal))
                    {
                        bool isEnd = line.AsSpan(9).Trim().SequenceEqual("end");
                        progress?.Report(state.BuildSnapshot(stageLabel, stage, durationSeconds, isEnd));
                        return;
                    }

                    state.ConsumeLine(line);
                },
                onStderrLine: line => Debug.WriteLine($"[ffmpeg] {line}"),
                cancellationToken).ConfigureAwait(false);

            if (exitCode != 0)
            {
                throw new InvalidOperationException(
                    string.IsNullOrWhiteSpace(stderr)
                        ? $"ffmpeg 音訊轉檔失敗 (ExitCode: {exitCode})。"
                        : stderr.Trim());
            }

            File.Move(tempPath, finalPath, overwrite: true);
            if (!string.Equals(sourcePath, finalPath, StringComparison.OrdinalIgnoreCase))
                Helper.TryDeleteFile(sourcePath);

            // 轉檔完成並落盤後，以實際磁碟大小更新 UI 檔案大小（不覆蓋外部已設的「完成」狀態）
            ReportFinalFileSize(finalPath, !string.IsNullOrEmpty(state.Speed) ? state.Speed : state.Bitrate, progress, stage);
        }
        catch
        {
            Helper.TryDeleteFile(tempPath);
            throw;
        }
    }

    private static List<string> BuildFfmpegAudioArgs(
        string sourcePath,
        string outputPath,
        bool sourceIsOgg,
        string targetFormat,
        string targetBitrate,
        bool normalize)
    {
        // M4A / MP3 / FLAC 皆原生支援以 video attached_pic 串流無損保存內嵌封面與容器層中繼資料；
        // 若來源為 Ogg/Opus，其 VorbisComment 標籤位於音軌層（0:s:a:0）而非容器層（0）
        List<string> args =
        [
            "-y",
            "-hide_banner",
            "-loglevel", "error",
            "-nostats",
            "-progress", "pipe:1",
            "-i", sourcePath,
            "-map", "0:a:0",
            "-map", "0:v?",
            "-map_metadata", sourceIsOgg ? "0:s:a:0" : "0",
            "-map_chapters", "0",
            "-c:v", "copy"
        ];

        switch (targetFormat)
        {
            case "m4a":
                args.Add("-c:a");
                args.Add("aac");
                args.Add("-b:a");
                args.Add(targetBitrate);
                if (normalize)
                {
                    args.Add("-af");
                    args.Add(LoudnormFilter);
                }
                args.Add("-movflags");
                args.Add("+faststart");
                break;

            case "mp3":
                args.Add("-c:a");
                args.Add("libmp3lame");
                args.Add("-b:a");
                args.Add(targetBitrate);
                if (normalize)
                {
                    args.Add("-af");
                    args.Add(LoudnormFilter);
                }
                args.Add("-id3v2_version");
                args.Add("3");
                break;

            case "flac":
                args.Add("-c:a");
                args.Add("flac");
                if (normalize)
                {
                    args.Add("-af");
                    args.Add(LoudnormFilter);
                }
                break;
        }

        args.Add(outputPath);
        return args;
    }

    private static void ReportFinalFileSize(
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
                    Size: Helper.FormatSize(info.Length),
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

    // ─── 解析與格式化輔助 ──────────────────────────────────────

    private static bool TryParseItem(string text, out Info info)
    {
        int idx = text.IndexOf(YTDLPConfig.ItemPrefix, StringComparison.Ordinal);
        if (idx >= 0)
        {
            try
            {
                ReadOnlySpan<char> json = text.AsSpan(idx + YTDLPConfig.ItemPrefix.Length);
                var parsed = JsonSerializer.Deserialize(json, YtdlpJsonContext.Default.Info);
                if (parsed is not null && !string.IsNullOrWhiteSpace(parsed.Title))
                {
                    info = parsed;
                    return true;
                }
            }
            catch
            {
                // 略過非完整 JSON 的項目行
            }
        }

        info = default!;
        return false;
    }

    private static bool TryParseOutputFile(string text, out string filePath)
    {
        int idx = text.IndexOf(YTDLPConfig.FilePrefix, StringComparison.Ordinal);
        if (idx >= 0)
        {
            string candidate = text[(idx + YTDLPConfig.FilePrefix.Length)..].Trim();
            if (!string.IsNullOrWhiteSpace(candidate) && candidate != "NA")
            {
                filePath = candidate;
                return true;
            }
        }

        filePath = string.Empty;
        return false;
    }

    private static bool TryParseProgress(
        string text,
        ref (string frag, long size) liveAudio,
        ref (string frag, long size) liveVideo,
        ConcurrentDictionary<string, long> streamSizes,
        out DownloadProgress progress)
    {
        int prefixIdx = text.IndexOf(YTDLPConfig.ProgressPrefix, StringComparison.Ordinal);
        if (prefixIdx >= 0)
        {
            ReadOnlySpan<char> payload = text.AsSpan(prefixIdx);
            Span<Range> ranges = stackalloc Range[12];
            int count = payload.Split(ranges, '|');
            if (count >= 5)
            {
                ReadOnlySpan<char> pctSpan = CleanFieldSpan(payload[ranges[1]]);
                ReadOnlySpan<char> sizeSpan;
                ReadOnlySpan<char> speedSpan;
                ReadOnlySpan<char> etaSpan;
                ReadOnlySpan<char> fragIdxSpan = default;
                ReadOnlySpan<char> fragCountSpan = default;
                ReadOnlySpan<char> formatIdSpan = default;
                ReadOnlySpan<char> downloadedSpan;

                if (count >= 9)
                {
                    ReadOnlySpan<char> total = CleanFieldSpan(payload[ranges[2]]);
                    ReadOnlySpan<char> totalEst = CleanFieldSpan(payload[ranges[3]]);
                    downloadedSpan = CleanFieldSpan(payload[ranges[4]]);
                    sizeSpan = !total.IsEmpty ? total : (!totalEst.IsEmpty ? totalEst : downloadedSpan);
                    speedSpan = CleanFieldSpan(payload[ranges[5]]);
                    etaSpan = CleanFieldSpan(payload[ranges[6]]);
                    fragIdxSpan = CleanFieldSpan(payload[ranges[7]]);
                    fragCountSpan = CleanFieldSpan(payload[ranges[8]]);
                    if (count >= 10)
                        formatIdSpan = CleanFieldSpan(payload[ranges[9]]);
                }
                else
                {
                    sizeSpan = CleanFieldSpan(payload[ranges[2]]);
                    downloadedSpan = sizeSpan;
                    speedSpan = CleanFieldSpan(payload[ranges[3]]);
                    etaSpan = CleanFieldSpan(payload[ranges[4]]);
                }

                // 直播 --live-from-start 雙串流格式（例如 "1: PROG|..." / "2: PROG|..."）
                if (prefixIdx > 0)
                {
                    var streamMatch = StreamPrefixRegex().Match(text, 0, prefixIdx);
                    if (streamMatch.Success)
                    {
                        ReadOnlySpan<char> streamId = streamMatch.Groups[1].ValueSpan;
                        long streamBytes = Helper.GetSize(!downloadedSpan.IsEmpty ? downloadedSpan : sizeSpan);
                        string fragText = !fragIdxSpan.IsEmpty ? fragIdxSpan.ToString() : "0";

                        if (streamId.SequenceEqual("1"))
                            liveAudio = (fragText, streamBytes);
                        else if (streamId.SequenceEqual("2"))
                            liveVideo = (fragText, streamBytes);

                        long combinedBytes = liveVideo.size + liveAudio.size;
                        progress = new DownloadProgress(
                            $"frag: {liveVideo.frag}, {liveAudio.frag}",
                            combinedBytes > 0 ? Helper.FormatSize(combinedBytes) : FormatField(sizeSpan),
                            FormatField(speedSpan),
                            etaSpan.IsEmpty ? "LIVE" : FormatField(etaSpan));
                        return true;
                    }
                }

                // bv+ba 分別下載影像與音訊時依 format_id 累加總大小，避免切到音訊串流時顯示大小突然縮水
                string sizeText = FormatField(sizeSpan);
                if (!formatIdSpan.IsEmpty)
                {
                    long streamBytes = Helper.GetSize(sizeSpan);
                    if (streamBytes > 0)
                    {
                        streamSizes[formatIdSpan.ToString()] = streamBytes;
                        long totalBytes = 0;
                        foreach (long b in streamSizes.Values)
                            totalBytes += b;
                        if (totalBytes > 0)
                            sizeText = Helper.FormatSize(totalBytes);
                    }
                }

                string pct = !pctSpan.IsEmpty
                    ? FormatField(pctSpan)
                    : (!fragIdxSpan.IsEmpty, !fragCountSpan.IsEmpty) switch
                    {
                        (true, true) => $"frag {fragIdxSpan}/{fragCountSpan}",
                        (true, false) => $"frag {fragIdxSpan}",
                        _ when !downloadedSpan.IsEmpty => "LIVE",
                        _ => string.Empty
                    };

                progress = new DownloadProgress(pct, sizeText, FormatField(speedSpan), FormatField(etaSpan));
                return true;
            }
        }

        var liveMatch = LiveProgressRegex().Match(text);
        if (liveMatch.Success)
        {
            ReadOnlySpan<char> idx = liveMatch.Groups[1].ValueSpan;
            long size = Helper.GetSize(liveMatch.Groups[2].ValueSpan);
            string speed = liveMatch.Groups[3].Value.Trim();
            string frag = liveMatch.Groups[4].Value;

            if (idx.SequenceEqual("1"))
                liveAudio = (frag, size);
            else if (idx.SequenceEqual("2"))
                liveVideo = (frag, size);

            progress = new DownloadProgress(
                $"frag: {liveVideo.frag}, {liveAudio.frag}",
                Helper.FormatSize(liveVideo.size + liveAudio.size),
                speed,
                "LIVE");
            return true;
        }

        // 一般直播（未開 --live-from-start）由 ffmpeg 寫入 stderr 的即時進度
        var ffMatch = FfmpegProgressRegex().Match(text);
        if (ffMatch.Success)
        {
            long bytes = Helper.GetSize(ffMatch.Groups[1].ValueSpan);
            string time = ffMatch.Groups[2].Value;
            ReadOnlySpan<char> bitrate = CleanFieldSpan(ffMatch.Groups[3].ValueSpan);
            ReadOnlySpan<char> ffSpeed = ffMatch.Groups[4].Success ? CleanFieldSpan(ffMatch.Groups[4].ValueSpan) : default;

            progress = new DownloadProgress(
                $"LIVE {time}",
                bytes > 0 ? Helper.FormatSize(bytes) : ffMatch.Groups[1].Value.Trim(),
                !bitrate.IsEmpty ? FormatField(bitrate) : FormatField(ffSpeed),
                "LIVE");
            return true;
        }

        var stdMatch = StandardProgressRegex().Match(text);
        if (stdMatch.Success)
        {
            progress = new DownloadProgress(
                stdMatch.Groups[1].Value.Trim(),
                stdMatch.Groups[2].Value.Trim(),
                stdMatch.Groups[3].Value.Trim(),
                stdMatch.Groups[4].Value.Trim());
            return true;
        }

        progress = default!;
        return false;
    }

    private static long ParseBitrateBps(string bitrateText)
    {
        ReadOnlySpan<char> span = bitrateText.AsSpan().Trim();
        if (span.IsEmpty)
            return 0;

        bool isKilo = span.EndsWith("K", StringComparison.OrdinalIgnoreCase);
        if (isKilo)
            span = span[..^1].TrimEnd();

        return long.TryParse(span, NumberStyles.Integer, CultureInfo.InvariantCulture, out long value) && value > 0
            ? (isKilo ? value * 1000L : value)
            : 0;
    }

    private static bool TryParseSpeedMultiplier(string? speedText, out double multiplier)
    {
        multiplier = 0;
        if (string.IsNullOrWhiteSpace(speedText))
            return false;

        ReadOnlySpan<char> span = speedText.AsSpan().Trim();
        if (span.EndsWith("x", StringComparison.OrdinalIgnoreCase))
            span = span[..^1].TrimEnd();

        return double.TryParse(span, NumberStyles.Float, CultureInfo.InvariantCulture, out multiplier) && multiplier > 0;
    }

    private static string FormatEta(double seconds)
    {
        var ts = TimeSpan.FromSeconds(Math.Ceiling(Math.Clamp(seconds, 0, 359999)));
        return ts.TotalHours >= 1 ? ts.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture) : ts.ToString(@"mm\:ss", CultureInfo.InvariantCulture);
    }

    private static ReadOnlySpan<char> CleanFieldSpan(ReadOnlySpan<char> value)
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

    private static string FormatField(ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
            return string.Empty;
        return value.StartsWith("~ ")
            ? string.Concat("~", value[1..].TrimStart())
            : value.ToString();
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
}
