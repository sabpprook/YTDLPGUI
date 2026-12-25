using System.Diagnostics;
using System.Globalization;

namespace YTDLPGUI.Utils;

/// <summary>封裝 ffprobe 音訊探測與 ffmpeg 轉檔／響度正規化（含 -progress pipe:1 即時進度解析）。</summary>
internal static class FFmpeg
{
    private const string LoudnormFilter = "loudnorm=I=-14:TP=-1.5:LRA=11";
    private const double BitrateTolerance = 1.05;

    private static string FfmpegPath => Path.Combine(fmBinary.BinDirectory, "ffmpeg.exe");
    private static string FfprobePath => Path.Combine(fmBinary.BinDirectory, "ffprobe.exe");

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
                ReadOnlySpan<char> cleaned = val.CleanField();
                if (!cleaned.IsEmpty)
                    Speed = cleaned.ToString();
            }
            else if (key.SequenceEqual("bitrate"))
            {
                ReadOnlySpan<char> cleaned = val.CleanField();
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

    public static bool IsManagedAudioFormat(string format) =>
        format is "m4a" or "mp3" or "flac";

    /// <summary>
    /// 針對下載完成的音檔統一進行 ffprobe 探測與 ffmpeg 轉檔：
    /// 1. 來源格式與目標格式不同（如轉 MP3 / FLAC / 跨容器 M4A）→ 一律轉檔並刪除中間檔；
    /// 2. 勾選響度正規化 → 一律轉檔套用 EBU R128 loudnorm；
    /// 3. 同格式且未正規化（M4A / MP3）→ 僅當原檔位元率明顯高於目標音質（> 105%）時才降碼，否則免重轉；
    /// 4. 轉檔暫存統一寫入 .ytdlp_tmp，完成後原子替換並於 .ytdlp_tmp 為空時自動清理。
    /// </summary>
    public static async Task PostProcessAudioFilesAsync(
        IReadOnlyList<string> reportedFiles,
        DownloadOptions options,
        string tempDirectory,
        IProgress<DownloadProgress>? progress,
        CancellationToken cancellationToken)
    {
        long targetBitrateBps = ParseBitrateBps(options.ConvertBitrate);
        string targetFormat = options.ConvertFormat;
        List<string> targetFiles = CollectAudioFiles(reportedFiles, options.SplitChapters);

        try
        {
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
                    Helper.ReportFinalFileSize(sourcePath, speed: string.Empty, progress);
                    continue;
                }

                await TranscodeAudioAsync(
                    sourcePath,
                    finalPath,
                    tempDirectory,
                    sourceExt,
                    targetFormat,
                    options.ConvertBitrate,
                    options.NormalizeLoudness,
                    probe.DurationSeconds,
                    progress,
                    cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            Helper.TryDeleteEmptyDirectory(tempDirectory);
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

        var (exitCode, _) = await Helper.RunManagedProcessAsync(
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
        string tempDirectory,
        string sourceExt,
        string targetFormat,
        string targetBitrate,
        bool normalize,
        double? durationSeconds,
        IProgress<DownloadProgress>? progress,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(tempDirectory);
        string baseName = Path.GetFileNameWithoutExtension(finalPath);
        string tempPath = Path.Combine(tempDirectory, $"{baseName}_{Helper.ShortId()}.{targetFormat}");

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
            ProcessLog.SetActiveProcess("ffmpeg");
            ProcessLog.Append(LogStream.Stdout, "ffmpeg", $"[ffmpeg] 開始{stageLabel}：{Path.GetFileName(finalPath)} ({targetFormat.ToUpperInvariant()}{(targetFormat is "m4a" or "mp3" ? $" {targetBitrate}" : string.Empty)}{(normalize ? " · loudnorm" : string.Empty)})");
            progress?.Report(new DownloadProgress(
                Progress: $"{stageLabel} 0.0%",
                Size: "0 B",
                Speed: string.Empty,
                Eta: "--:--",
                Stage: stage));

            var state = new FfmpegProgressState();

            var (exitCode, stderr) = await Helper.RunManagedProcessAsync(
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
                onStderrLine: line =>
                {
                    Debug.WriteLine($"[ffmpeg] {line}");
                    ProcessLog.Append(LogStream.Stderr, "ffmpeg", line);
                },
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

            ProcessLog.Append(LogStream.Stdout, "ffmpeg", $"[ffmpeg] {stageLabel}完成：{Path.GetFileName(finalPath)}");
            // 轉檔完成並落盤後，以實際磁碟大小更新 UI 檔案大小（不覆蓋外部已設的「完成」狀態）
            Helper.ReportFinalFileSize(finalPath, !string.IsNullOrEmpty(state.Speed) ? state.Speed : state.Bitrate, progress, stage);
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
                args.AddRange(["-c:a", "aac", "-b:a", targetBitrate, "-movflags", "+faststart"]);
                break;
            case "mp3":
                args.AddRange(["-c:a", "libmp3lame", "-b:a", targetBitrate, "-id3v2_version", "3"]);
                break;
            case "flac":
                args.AddRange(["-c:a", "flac"]);
                break;
        }

        if (normalize)
            args.AddRange(["-af", LoudnormFilter]);

        args.Add(outputPath);
        return args;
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
        return ts.TotalHours >= 1
            ? ts.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture)
            : ts.ToString(@"mm\:ss", CultureInfo.InvariantCulture);
    }
}
