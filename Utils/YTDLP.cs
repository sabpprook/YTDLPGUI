using System.Collections.Concurrent;
using System.Diagnostics;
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

/// <summary>即時回報至主畫面的下載進度快照。</summary>
internal sealed record DownloadProgress(
    string Progress = "",
    string Size = "",
    string Speed = "",
    string Eta = "");

[JsonSerializable(typeof(YTDLP.Info))]
internal sealed partial class YtdlpJsonContext : JsonSerializerContext;

/// <summary>封裝 yt-dlp 行程啟動、參數組裝、單次中繼資料擷取與一般／直播進度解析。</summary>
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

    /// <summary>強制中止所有執行中的 yt-dlp 行程樹（含子行程 ffmpeg）。</summary>
    public static void AbortAll()
    {
        foreach (var (_, process) in ActiveProcesses)
            TryKillProcess(process);
    }

    /// <summary>從 YTDLPConfig 取得基礎參數，僅附加 UI 的 VIDEO / AUDIO 格式與後處理選項。</summary>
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
        }
        else if (options.TabIndex == 1)
        {
            bool normalize = options.NormalizeLoudness && options.ConvertFormat != "best";

            args.Add("-f");
            args.Add("ba/b");

            // yt-dlp 的 --embed-subs 僅支援影片容器（mp4/webm/mkv），純音訊（m4a/mp3/opus/flac）皆無法安全內嵌
            // 因此一律停用內嵌；若使用者在設定中開啟下載或內嵌字幕，改為輸出外掛 .lrc 同步歌詞檔
            args.Add("--no-embed-subs");
            if (config.WriteSubs || config.EmbedSubs)
            {
                args.Add("--write-subs");
                args.Add("--convert-subs");
                args.Add("lrc");
            }

            // 免重編碼策略：以 -S 排序偏好優先抓對應原生音軌（非硬性過濾，無原生軌時仍會自動退回轉檔）
            // 開啟響度正規化（loudnorm 須重新編碼）時，M4A 不強挑原生 m4a，讓 yt-dlp 抓最高品質音軌（如 48kHz Opus）再濾波轉碼
            string? acodecSort = options.ConvertFormat switch
            {
                "m4a" when !normalize => "acodec:m4a",
                "opus" => "acodec:opus",
                _ => null
            };
            if (acodecSort is not null)
            {
                args.Add("-S");
                args.Add(acodecSort);
            }

            args.Add("--extract-audio");
            args.Add("--audio-format");
            args.Add(options.ConvertFormat);

            if (options.ConvertFormat is "mp3" or "m4a")
            {
                args.Add("--audio-quality");
                args.Add(options.ConvertBitrate);
            }

            if (normalize)
            {
                // EBU R128 響度正規化（-14 LUFS / -1.5 dBTP / LRA 11）
                // OPUS 來源為 .webm 時 ExtractAudio 預設用 -acodec copy，須明確指定 -c:a libopus 覆寫才不會與濾鏡衝突
                string loudnormArgs = options.ConvertFormat == "opus"
                    ? $"ExtractAudio+ffmpeg:-c:a libopus -b:a {options.ConvertBitrate} -af loudnorm=I=-14:TP=-1.5:LRA=11"
                    : "ExtractAudio+ffmpeg:-af loudnorm=I=-14:TP=-1.5:LRA=11";
                args.Add("--postprocessor-args");
                args.Add(loudnormArgs);
            }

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

    /// <summary>以單次 yt-dlp 行程執行下載，同時串流回報曲目資訊與即時下載進度。</summary>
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

        await RunProcessAsync(
            args,
            onOutputLine: line =>
            {
                if (TryParseItem(line, out var item))
                {
                    liveAudio = ("0", 0);
                    liveVideo = ("0", 0);
                    onItemStarted?.Invoke(item);
                    return;
                }

                if (TryParseProgress(line, ref liveAudio, ref liveVideo, out var parsed))
                    progress?.Report(parsed);
            },
            onErrorLine: line =>
            {
                if (TryParseProgress(line, ref liveAudio, ref liveVideo, out var parsed))
                    progress?.Report(parsed);
            },
            cancellationToken).ConfigureAwait(false);

        // 直播從頭下載成功完成後自動清理暫存分片目錄（失敗或中止時保留以利續傳）
        if (!string.IsNullOrEmpty(tempDirectory))
            Helper.TryDeleteDirectory(tempDirectory);
    }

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

    private static async Task RunProcessAsync(
        IReadOnlyList<string> arguments,
        Action<string> onOutputLine,
        Action<string>? onErrorLine,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var startInfo = new ProcessStartInfo
        {
            FileName = YtDlpPath,
            WorkingDirectory = fmBinary.BinDirectory,
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };

        foreach (string arg in arguments)
            startInfo.ArgumentList.Add(arg);

        var errorLines = new ConcurrentQueue<string>();
        var recentStageLines = new ConcurrentQueue<string>();
        using var process = new Process { StartInfo = startInfo };

        process.OutputDataReceived += (_, e) =>
        {
            if (string.IsNullOrEmpty(e.Data)) return;
            Debug.WriteLine(e.Data);
            onOutputLine(e.Data);

            if (!e.Data.Contains(YTDLPConfig.ProgressPrefix, StringComparison.Ordinal) &&
                !e.Data.Contains(YTDLPConfig.ItemPrefix, StringComparison.Ordinal))
            {
                recentStageLines.Enqueue(e.Data);
                while (recentStageLines.Count > 8)
                    recentStageLines.TryDequeue(out string? _);
            }
        };

        process.ErrorDataReceived += (_, e) =>
        {
            if (string.IsNullOrEmpty(e.Data)) return;
            Debug.WriteLine($"[stderr] {e.Data}");
            onErrorLine?.Invoke(e.Data);
            errorLines.Enqueue(e.Data);
            while (errorLines.Count > 20)
                errorLines.TryDequeue(out string? _);
        };

        process.Start();
        int pid = process.Id;
        ActiveProcesses[pid] = process;

        using var reg = cancellationToken.Register(() => TryKillProcess(process));

        try
        {
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                string stderr = string.Join(Environment.NewLine, errorLines);
                string stages = string.Join(Environment.NewLine, recentStageLines);
                string details = (string.IsNullOrWhiteSpace(stderr), string.IsNullOrWhiteSpace(stages)) switch
                {
                    (false, false) => $"{stderr}{Environment.NewLine}{Environment.NewLine}最近執行階段：{Environment.NewLine}{stages}",
                    (false, true) => stderr,
                    (true, false) => stages,
                    _ => $"yt-dlp 執行失敗 (ExitCode: {process.ExitCode})。"
                };
                throw new InvalidOperationException(details);
            }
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

    private static bool TryParseProgress(
        string text,
        ref (string frag, long size) liveAudio,
        ref (string frag, long size) liveVideo,
        out DownloadProgress progress)
    {
        int prefixIdx = text.IndexOf(YTDLPConfig.ProgressPrefix, StringComparison.Ordinal);
        if (prefixIdx >= 0)
        {
            ReadOnlySpan<char> payload = text.AsSpan(prefixIdx);
            Span<Range> ranges = stackalloc Range[10];
            int count = payload.Split(ranges, '|');
            if (count >= 5)
            {
                ReadOnlySpan<char> pctSpan = CleanFieldSpan(payload[ranges[1]]);
                ReadOnlySpan<char> sizeSpan;
                ReadOnlySpan<char> speedSpan;
                ReadOnlySpan<char> etaSpan;
                ReadOnlySpan<char> fragIdxSpan = default;
                ReadOnlySpan<char> fragCountSpan = default;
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

                string pct = !pctSpan.IsEmpty
                    ? FormatField(pctSpan)
                    : (!fragIdxSpan.IsEmpty, !fragCountSpan.IsEmpty) switch
                    {
                        (true, true) => $"frag {fragIdxSpan}/{fragCountSpan}",
                        (true, false) => $"frag {fragIdxSpan}",
                        _ when !downloadedSpan.IsEmpty => "LIVE",
                        _ => string.Empty
                    };

                progress = new DownloadProgress(pct, FormatField(sizeSpan), FormatField(speedSpan), FormatField(etaSpan));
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
