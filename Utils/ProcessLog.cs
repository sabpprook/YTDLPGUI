namespace YTDLPGUI.Utils;

internal enum LogStream
{
    Stdout,
    Stderr,
    System
}

internal enum LogKind
{
    Normal,
    Tag,
    Ffmpeg,
    Warning,
    Error,
    Success
}

/// <summary>單筆主控台執行紀錄項目。</summary>
internal readonly record struct LogEntry(
    DateTime Time,
    LogStream Stream,
    LogKind Kind,
    string Source,
    string Message);

/// <summary>
/// 執行緒安全的子行程 stdout / stderr 環形紀錄緩衝區（最多保留 800 筆）：
/// 自動過濾高頻進度洗版訊息（PROG|、ITEM|、FILE|、[download] xx% 等），
/// 僅保留具參考價值的階段資訊、警告與錯誤供 fmLog 即時檢視。
/// </summary>
internal static class ProcessLog
{
    public const int MaxEntries = 800;

    private static readonly Lock SyncLock = new();
    private static readonly Queue<LogEntry> Entries = new(MaxEntries);
    private static string? _activeProcess;

    public static string? ActiveProcess
    {
        get
        {
            lock (SyncLock)
                return _activeProcess;
        }
    }

    public static event Action<LogEntry>? EntryAdded;
    public static event Action? Cleared;
    public static event Action<string?>? ActiveProcessChanged;

    public static void SetActiveProcess(string? processName)
    {
        lock (SyncLock)
        {
            if (string.Equals(_activeProcess, processName, StringComparison.Ordinal))
                return;
            _activeProcess = processName;
        }
        ActiveProcessChanged?.Invoke(processName);
    }

    public static void Append(LogStream stream, string source, string rawLine)
    {
        if (string.IsNullOrWhiteSpace(rawLine))
            return;

        ReadOnlySpan<char> trimmed = rawLine.AsSpan().Trim();
        if (IsProgressNoise(trimmed))
            return;

        string message = trimmed.ToString();
        LogKind kind = Classify(stream, source, trimmed);
        var entry = new LogEntry(DateTime.Now, stream, kind, source, message);

        lock (SyncLock)
        {
            while (Entries.Count >= MaxEntries)
                Entries.Dequeue();
            Entries.Enqueue(entry);
        }

        EntryAdded?.Invoke(entry);
    }

    public static void AppendSystem(string message, LogKind kind = LogKind.Success)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        var entry = new LogEntry(DateTime.Now, LogStream.System, kind, "YTDLPGUI", message.Trim());
        lock (SyncLock)
        {
            while (Entries.Count >= MaxEntries)
                Entries.Dequeue();
            Entries.Enqueue(entry);
        }

        EntryAdded?.Invoke(entry);
    }

    public static LogEntry[] GetSnapshot()
    {
        lock (SyncLock)
            return [.. Entries];
    }

    public static void Clear()
    {
        lock (SyncLock)
            Entries.Clear();
        Cleared?.Invoke();
    }

    private static bool IsProgressNoise(ReadOnlySpan<char> line)
    {
        if (line.IsEmpty)
            return true;

        // 過濾 GUI 內部結構化進度／項目／路徑模版輸出
        if (line.Contains(YTDLPConfig.ProgressPrefix, StringComparison.Ordinal) ||
            line.Contains(YTDLPConfig.ItemPrefix, StringComparison.Ordinal) ||
            line.Contains(YTDLPConfig.FilePrefix, StringComparison.Ordinal))
        {
            return true;
        }

        // 過濾一般 [download] 百分比進度與直播分片計數刷屏
        if (line.StartsWith("[download]", StringComparison.OrdinalIgnoreCase) &&
            (line.Contains("% of ", StringComparison.OrdinalIgnoreCase) ||
             line.Contains(" at ", StringComparison.OrdinalIgnoreCase) && line.Contains(" ETA ", StringComparison.OrdinalIgnoreCase) ||
             line.Contains("(frag ", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        // 過濾 ffmpeg 即時進度串流（size=... time=... bitrate=...）
        if (line.Contains("size=", StringComparison.OrdinalIgnoreCase) &&
            line.Contains("time=", StringComparison.OrdinalIgnoreCase) &&
            line.Contains("bitrate=", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }

    private static LogKind Classify(LogStream stream, string source, ReadOnlySpan<char> line)
    {
        if (line.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
            return LogKind.Error;

        if (line.StartsWith("WARNING:", StringComparison.OrdinalIgnoreCase))
            return LogKind.Warning;

        if (string.Equals(source, "ffmpeg", StringComparison.OrdinalIgnoreCase))
            return stream == LogStream.Stderr ? LogKind.Error : LogKind.Ffmpeg;

        if (line.StartsWith('['))
            return LogKind.Tag;

        return stream == LogStream.Stderr ? LogKind.Warning : LogKind.Normal;
    }
}
