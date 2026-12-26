using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace YTDLPGUI.Utils;

/// <summary>由主畫面 UI 傳入的單次下載格式與後處理選項。</summary>
internal sealed record DownloadOptions(
    string DownloadPath,
    int TabIndex,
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

/// <summary>封裝 yt-dlp 下載參數組裝、執行、直播正常收尾判定與即時進度解析。</summary>
internal static partial class YTDLP
{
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
            Id;

        [JsonIgnore]
        public string DisplayTitle =>
            PlaylistIndex is > 0
                ? (PlaylistCount is > 0 ? $"[{PlaylistIndex}/{PlaylistCount}] {Title}" : $"[{PlaylistIndex}] {Title}")
                : Title;
    }

    [GeneratedRegex(@"(\d+(?:\.\d+)?%)\s+of\s+~?\s*(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|B))\s+at\s+(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|B)/s)\s+ETA\s+([\d:]+)", RegexOptions.IgnoreCase)]
    private static partial Regex StandardProgressRegex();

    [GeneratedRegex(@"(\d+):\s*\[download\]\s+(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|B))\s+at\s+(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|B)/s).*\(frag\s*(\d+)\)", RegexOptions.IgnoreCase)]
    private static partial Regex LiveProgressRegex();

    [GeneratedRegex(@"^\s*(\d+):\s*$")]
    private static partial Regex StreamPrefixRegex();

    [GeneratedRegex(@"size=\s*(\d+(?:\.\d+)?\s*(?:KiB|MiB|GiB|kB|MB|GB|B))\s+time=(\d{2}:\d{2}:\d{2})(?:\.\d+)?\s+bitrate=\s*([^\s]+)(?:.*?speed=\s*([^\s]+))?", RegexOptions.IgnoreCase)]
    private static partial Regex FFmpegProgressRegex();

    private static string YtDlpPath => Path.Combine(fmBinary.BinDirectory, "yt-dlp.exe");

    /// <summary>強制中止所有執行中的 yt-dlp、ffprobe 與 ffmpeg 行程樹。</summary>
    public static void AbortAll() => Helper.AbortAllProcesses();

    /// <summary>從 YTDLPConfig 取得基礎參數，附加 UI 的 VIDEO / AUDIO 格式與後處理選項。</summary>
    public static IReadOnlyList<string> BuildDownloadArguments(string url, DownloadOptions options, out string? liveTempDirectory)
    {
        var args = YTDLPConfig.BuildBaseDownloadArguments(url, options.DownloadPath, out liveTempDirectory, out var config);

        if (options.TabIndex == 0)
        {
            args.AddRange(["-f", "bv*+ba/b"]);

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
                    args.AddRange(["-S", string.Join(",", sortTerms)]);

                args.AddRange(["--merge-output-format", options.UseMkv ? "mkv" : "mp4"]);
            }
            else
            {
                args.AddRange(["--merge-output-format", "mp4"]);
            }
        }
        else if (options.TabIndex == 1)
        {
            // yt-dlp 的 --embed-subs 僅支援影片容器（mp4/webm/mkv），純音訊皆無法安全內嵌
            // 因此一律停用內嵌；若使用者開啟下載或內嵌字幕，改為輸出外掛 .lrc 同步歌詞檔
            args.AddRange(["-f", "ba/b", "--no-embed-subs"]);
            if (config.WriteSubs || config.EmbedSubs)
                args.AddRange(["--write-subs", "--convert-subs", "lrc"]);

            // M4A 優先抓取原生 m4a 音軌；MP3 / FLAC / BEST 抓最高品質原生音軌
            // yt-dlp 一律只做無損音軌分離（--audio-format best）與內嵌中繼資料／封面／章節，
            // 實際轉檔（m4a / mp3 / flac）與響度正規化統一由後續 FFmpeg 執行並回報即時進度
            if (options.ConvertFormat == "m4a")
                args.AddRange(["-S", "acodec:m4a"]);

            args.AddRange(["--extract-audio", "--audio-format", "best"]);

            if (options.SplitChapters)
                args.AddRange(["--split-chapters", "-o", "chapter:%(title)s/%(section_number)02d - %(section_title)s.%(ext)s"]);
        }

        if (options.TabIndex is 0 or 1)
            args.AddRange(["--print", $"after_move:{YTDLPConfig.FilePrefix}%(filepath)s"]);

        Debug.WriteLine(string.Join(" ", args));
        return args;
    }

    /// <summary>執行 yt-dlp 下載，並於 AUDIO 模式自動串接 FFmpeg 音訊轉檔／正規化與 .ytdlp_tmp 空目錄自動清理。</summary>
    public static async Task DownloadAsync(
        string url,
        DownloadOptions options,
        IProgress<DownloadProgress>? progress = null,
        Action<Info>? onItemStarted = null,
        CancellationToken cancellationToken = default)
    {
        string tempDirectory = Helper.GetTempDirectory(options.DownloadPath);
        Helper.TryDeleteEmptyDirectory(tempDirectory);

        var args = BuildDownloadArguments(url, options, out string? liveTempDirectory);
        (string frag, long size) liveAudio = ("0", 0);
        (string frag, long size) liveVideo = ("0", 0);
        var streamSizes = new ConcurrentDictionary<string, long>(StringComparer.Ordinal);
        var downloadedFiles = new ConcurrentQueue<string>();
        var recentStageLines = new ConcurrentQueue<string>();
        bool willPostProcessAudio = options.TabIndex == 1 && FFmpeg.IsManagedAudioFormat(options.ConvertFormat);
        int startedItems = 0;
        bool sawNoLongerLive = false;
        bool hasUnexpectedError = false;

        try
        {
            ProcessLog.SetActiveProcess("yt-dlp");
            ProcessLog.AppendSystem($"開始下載：{url}", LogKind.Tag);

            var (exitCode, stderr) = await Helper.RunManagedProcessAsync(
                YtDlpPath,
                args,
                redirectStdout: true,
                redirectStderr: true,
                onStdoutLine: line =>
                {
                    Debug.WriteLine(line);
                    if (TryParseItem(line, out var item))
                    {
                        Interlocked.Increment(ref startedItems);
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
                            Helper.ReportFinalFileSize(outputPath, speed: string.Empty, progress, ProgressStage.Download);
                        return;
                    }

                    if (TryParseProgress(line, ref liveAudio, ref liveVideo, streamSizes, out var parsed))
                    {
                        progress?.Report(parsed);
                        return;
                    }

                    ProcessLog.Append(LogStream.Stdout, "yt-dlp", line);
                    recentStageLines.Enqueue(line);
                    while (recentStageLines.Count > 8)
                        recentStageLines.TryDequeue(out _);
                },
                onStderrLine: line =>
                {
                    Debug.WriteLine($"[stderr] {line}");
                    if (line.Contains("Video is no longer live", StringComparison.OrdinalIgnoreCase))
                        sawNoLongerLive = true;
                    else if (line.AsSpan().TrimStart().StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase) &&
                             !line.Contains("Did not get any data blocks", StringComparison.OrdinalIgnoreCase))
                        hasUnexpectedError = true;

                    if (TryParseProgress(line, ref liveAudio, ref liveVideo, streamSizes, out var parsed))
                    {
                        progress?.Report(parsed);
                        return;
                    }

                    ProcessLog.Append(LogStream.Stderr, "yt-dlp", line);
                },
                cancellationToken).ConfigureAwait(false);

            if (exitCode != 0)
            {
                if (!IsNormalLiveStreamEnd(sawNoLongerLive, hasUnexpectedError, startedItems, downloadedFiles))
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

                ProcessLog.AppendSystem("直播已正常結束並完成合併落盤，視為正常完成。", LogKind.Success);
            }

            // AUDIO 模式統一由 FFmpeg 進行位元率探測、格式轉換（m4a/mp3/flac）與響度正規化
            if (willPostProcessAudio && !downloadedFiles.IsEmpty)
            {
                await FFmpeg.PostProcessAudioFilesAsync([.. downloadedFiles], options, tempDirectory, progress, cancellationToken).ConfigureAwait(false);
            }

            // 直播從頭下載成功完成後清理暫存分片目錄（失敗或中止時保留未完成分片以利續傳）
            if (!string.IsNullOrEmpty(liveTempDirectory))
                Helper.TryDeleteDirectory(liveTempDirectory);

            ProcessLog.AppendSystem("作業完成。", LogKind.Success);
        }
        finally
        {
            ProcessLog.SetActiveProcess(null);
            Helper.TryDeleteEmptyDirectory(tempDirectory);
        }
    }

    /// <summary>
    /// 判斷 yt-dlp 非 0 結束碼是否屬於直播正常結束收尾：
    /// 直播結束時尾端分片會觸發「Did not get any data blocks」與「Video is no longer live」導致 ExitCode = 1，
    /// 只要沒有其他致命錯誤且所有已開始項目的最終輸出檔皆已合併落盤且非空，即視為正常完成。
    /// </summary>
    private static bool IsNormalLiveStreamEnd(
        bool sawNoLongerLive,
        bool hasUnexpectedError,
        int startedItems,
        ConcurrentQueue<string> downloadedFiles)
    {
        if (!sawNoLongerLive || hasUnexpectedError || downloadedFiles.IsEmpty)
            return false;

        string[] files = [.. downloadedFiles];
        if (startedItems > 0 && files.Length < startedItems)
            return false;

        return files.All(path =>
        {
            try
            {
                var info = new FileInfo(path);
                return info.Exists && info.Length > 0;
            }
            catch
            {
                return false;
            }
        });
    }

    // ─── 輸出與進度解析輔助 ────────────────────────────────────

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
        static DownloadProgress BuildLiveProgress(
            ReadOnlySpan<char> streamId,
            string fragText,
            long streamBytes,
            string fallbackSize,
            string speed,
            string eta,
            ref (string frag, long size) audio,
            ref (string frag, long size) video)
        {
            if (streamId.SequenceEqual("1"))
                audio = (fragText, streamBytes);
            else if (streamId.SequenceEqual("2"))
                video = (fragText, streamBytes);

            long combinedBytes = video.size + audio.size;
            return new DownloadProgress(
                $"frag: {video.frag}, {audio.frag}",
                combinedBytes > 0 ? Helper.FormatSize(combinedBytes) : fallbackSize,
                speed,
                eta);
        }

        int prefixIdx = text.IndexOf(YTDLPConfig.ProgressPrefix, StringComparison.Ordinal);
        if (prefixIdx >= 0)
        {
            ReadOnlySpan<char> payload = text.AsSpan(prefixIdx);
            Span<Range> ranges = stackalloc Range[12];
            int count = payload.Split(ranges, '|');
            if (count >= 9)
            {
                ReadOnlySpan<char> pctSpan = payload[ranges[1]].CleanField();
                ReadOnlySpan<char> total = payload[ranges[2]].CleanField();
                ReadOnlySpan<char> totalEst = payload[ranges[3]].CleanField();
                ReadOnlySpan<char> downloadedSpan = payload[ranges[4]].CleanField();
                ReadOnlySpan<char> sizeSpan = !total.IsEmpty ? total : (!totalEst.IsEmpty ? totalEst : downloadedSpan);
                ReadOnlySpan<char> speedSpan = payload[ranges[5]].CleanField();
                ReadOnlySpan<char> etaSpan = payload[ranges[6]].CleanField();
                ReadOnlySpan<char> fragIdxSpan = payload[ranges[7]].CleanField();
                ReadOnlySpan<char> fragCountSpan = payload[ranges[8]].CleanField();
                ReadOnlySpan<char> formatIdSpan = count >= 10 ? payload[ranges[9]].CleanField() : default;

                // 直播 --live-from-start 雙串流格式（例如 "1: PROG|..." / "2: PROG|..."）
                if (prefixIdx > 0)
                {
                    var streamMatch = StreamPrefixRegex().Match(text, 0, prefixIdx);
                    if (streamMatch.Success)
                    {
                        long streamBytes = (!downloadedSpan.IsEmpty ? downloadedSpan : sizeSpan).ParseByteSize();
                        string fragText = !fragIdxSpan.IsEmpty ? fragIdxSpan.ToString() : "0";
                        progress = BuildLiveProgress(
                            streamMatch.Groups[1].ValueSpan,
                            fragText,
                            streamBytes,
                            FormatField(sizeSpan),
                            FormatField(speedSpan),
                            etaSpan.IsEmpty ? "LIVE" : FormatField(etaSpan),
                            ref liveAudio,
                            ref liveVideo);
                        return true;
                    }
                }

                // bv+ba 分別下載影像與音訊時依 format_id 累加總大小，避免切到音訊串流時顯示大小突然縮水
                string sizeText = FormatField(sizeSpan);
                if (!formatIdSpan.IsEmpty)
                {
                    long streamBytes = sizeSpan.ParseByteSize();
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
            progress = BuildLiveProgress(
                liveMatch.Groups[1].ValueSpan,
                liveMatch.Groups[4].Value,
                liveMatch.Groups[2].ValueSpan.ParseByteSize(),
                liveMatch.Groups[2].Value.Trim(),
                liveMatch.Groups[3].Value.Trim(),
                "LIVE",
                ref liveAudio,
                ref liveVideo);
            return true;
        }

        // 一般直播（未開 --live-from-start）由 ffmpeg 寫入 stderr 的即時進度
        var ffMatch = FFmpegProgressRegex().Match(text);
        if (ffMatch.Success)
        {
            long bytes = ffMatch.Groups[1].ValueSpan.ParseByteSize();
            ReadOnlySpan<char> bitrate = ffMatch.Groups[3].ValueSpan.CleanField();
            ReadOnlySpan<char> ffSpeed = ffMatch.Groups[4].Success ? ffMatch.Groups[4].ValueSpan.CleanField() : default;

            progress = new DownloadProgress(
                $"LIVE {ffMatch.Groups[2].Value}",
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

    private static string FormatField(ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
            return string.Empty;
        return value.StartsWith("~ ")
            ? string.Concat("~", value[1..].TrimStart())
            : value.ToString();
    }
}
