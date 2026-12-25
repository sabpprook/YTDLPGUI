using System.Buffers;
using System.Net;
using System.Net.Http.Headers;
using Microsoft.Win32.SafeHandles;

namespace YTDLPGUI.Utils;

/// <summary>
/// 高速多執行緒分段下載器（供核心執行檔與主程式更新使用）：
/// 支援單次 Range 探測、並行分片預先配置寫入、空閒逾時重試與單調遞增進度回報。
/// </summary>
internal sealed class FastDL(string url)
{
    private readonly record struct Chunk(long From, long To);

    private sealed class ProgressTracker(long totalBytes, IProgress<int>? progress)
    {
        private long _downloadedBytes;
        private int _lastReported = -1;

        public long TotalBytes { get; } = totalBytes;

        public void AddBytes(long delta)
        {
            long total = Interlocked.Add(ref _downloadedBytes, delta);
            if (TotalBytes > 0 && delta > 0)
                ReportPercent((int)(total * 100 / TotalBytes));
        }

        public void ReportPercent(int percent)
        {
            if (progress is null) return;

            int clamped = Math.Clamp(percent, 0, 100);
            while (true)
            {
                int current = Volatile.Read(ref _lastReported);
                if (clamped <= current)
                    return;

                if (Interlocked.CompareExchange(ref _lastReported, clamped, current) == current)
                {
                    progress.Report(clamped);
                    return;
                }
            }
        }
    }

    private const long MinChunkSize = 2 * 1024 * 1024; // 2 MB
    private const long MaxChunkSize = 8 * 1024 * 1024; // 8 MB
    private const long ChunkAlignment = 256 * 1024;    // 256 KB
    private const int BufferSize = 81920;              // 80 KB
    private const int MaxRetry = 3;
    private const int MaxConcurrency = 8;
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan IdleReadTimeout = TimeSpan.FromSeconds(30);

    private readonly Uri _baseUri = new(url);

    private static HttpClient CreateHttpClient()
    {
        var handler = new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(2),
            ConnectTimeout = ConnectTimeout,
            MaxConnectionsPerServer = 16,
            EnableMultipleHttp2Connections = true,
            AllowAutoRedirect = true,
            AutomaticDecompression = DecompressionMethods.None
        };

        var client = new HttpClient(handler, disposeHandler: true)
        {
            DefaultRequestVersion = HttpVersion.Version20,
            DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrHigher,
            Timeout = Timeout.InfiniteTimeSpan
        };

        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
        return client;
    }

    /// <summary>下載目標檔案；支援 Range 且大於最小分片時啟用並行分片下載，否則退回單串流。完成後即時釋放專屬 HttpClient。</summary>
    public async Task DownloadFileAsync(string filename, CancellationToken cancellationToken = default, IProgress<int>? progress = null)
    {
        using var client = CreateHttpClient();

        var (totalBytes, supportsRange) = await ExecuteWithRetryAsync(
            ct => ProbeOnceAsync(client, ct),
            $"無法探測下載資源 {_baseUri}",
            cancellationToken).ConfigureAwait(false);

        var tracker = new ProgressTracker(totalBytes, progress);
        bool completed = false;
        try
        {
            if (supportsRange && totalBytes > MinChunkSize)
                await DownloadChunkedAsync(client, tracker, filename, cancellationToken).ConfigureAwait(false);
            else
                await DownloadSingleStreamAsync(client, tracker, filename, cancellationToken).ConfigureAwait(false);

            tracker.ReportPercent(100);
            completed = true;
        }
        finally
        {
            if (!completed)
                Helper.TryDeleteFile(filename);
        }
    }

    private async Task<(long TotalBytes, bool SupportsRange)> ProbeOnceAsync(HttpClient client, CancellationToken cancellationToken)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(IdleReadTimeout);

        using var req = new HttpRequestMessage(HttpMethod.Get, _baseUri);
        req.Headers.Range = new RangeHeaderValue(0, 0);

        using var resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token).ConfigureAwait(false);
        if (resp.StatusCode == HttpStatusCode.PartialContent)
        {
            long? totalLength = resp.Content.Headers.ContentRange?.Length;
            return (totalLength ?? 0, totalLength.HasValue);
        }
        if (resp.IsSuccessStatusCode)
            return (resp.Content.Headers.ContentLength ?? 0, false);
        if (resp.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable)
            return (resp.Content.Headers.ContentRange?.Length ?? 0, false);

        throw CreateStatusException(resp);
    }

    private async Task DownloadChunkedAsync(HttpClient client, ProgressTracker tracker, string filename, CancellationToken cancellationToken)
    {
        var chunks = BuildChunks(tracker.TotalBytes);

        using SafeFileHandle fileHandle = File.OpenHandle(
            filename,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            FileOptions.Asynchronous | FileOptions.RandomAccess,
            preallocationSize: tracker.TotalBytes);

        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = Math.Min(MaxConcurrency, chunks.Count),
            CancellationToken = cancellationToken
        };

        await Parallel.ForEachAsync(chunks, parallelOptions, async (chunk, ct) =>
        {
            long expectedLength = chunk.To - chunk.From + 1;
            await ExecuteWithRetryAsync(async attemptCt =>
            {
                long attemptWritten = 0;
                try
                {
                    using var idleCts = CancellationTokenSource.CreateLinkedTokenSource(attemptCt);
                    idleCts.CancelAfter(IdleReadTimeout);

                    using var req = new HttpRequestMessage(HttpMethod.Get, _baseUri);
                    req.Headers.Range = new RangeHeaderValue(chunk.From, chunk.To);

                    using var resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, idleCts.Token).ConfigureAwait(false);
                    if (resp.StatusCode != HttpStatusCode.PartialContent)
                        throw CreateStatusException(resp, $"區段 {chunk.From}-{chunk.To} 預期回傳 206，實際為 {(int)resp.StatusCode} {resp.ReasonPhrase}。");

                    await using var stream = await resp.Content.ReadAsStreamAsync(idleCts.Token).ConfigureAwait(false);
                    await CopyStreamWithTimeoutAsync(
                        stream,
                        (mem, offset, ct2) => RandomAccess.WriteAsync(fileHandle, mem, chunk.From + offset, ct2),
                        maxBytes: expectedLength,
                        onBytesWritten: n => { attemptWritten += n; tracker.AddBytes(n); },
                        idleCts,
                        attemptCt).ConfigureAwait(false);

                    if (attemptWritten != expectedLength)
                        throw new IOException($"區段 {chunk.From}-{chunk.To} 下載不完整：預期 {expectedLength} 位元組，實收 {attemptWritten} 位元組。");

                    return true;
                }
                catch
                {
                    if (attemptWritten > 0)
                        tracker.AddBytes(-attemptWritten);
                    throw;
                }
            }, $"區段 {chunk.From}-{chunk.To} 下載失敗", ct).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    private Task DownloadSingleStreamAsync(HttpClient client, ProgressTracker tracker, string filename, CancellationToken cancellationToken) =>
        ExecuteWithRetryAsync(async attemptCt =>
        {
            using var idleCts = CancellationTokenSource.CreateLinkedTokenSource(attemptCt);
            idleCts.CancelAfter(IdleReadTimeout);

            using var req = new HttpRequestMessage(HttpMethod.Get, _baseUri);
            using var resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, idleCts.Token).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode)
                throw CreateStatusException(resp);

            long totalBytes = resp.Content.Headers.ContentLength ?? tracker.TotalBytes;
            long downloaded = 0;

            await using var stream = await resp.Content.ReadAsStreamAsync(idleCts.Token).ConfigureAwait(false);
            await using var fileStream = new FileStream(
                filename,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                BufferSize,
                FileOptions.Asynchronous | FileOptions.SequentialScan);

            await CopyStreamWithTimeoutAsync(
                stream,
                (mem, _, ct2) => fileStream.WriteAsync(mem, ct2),
                maxBytes: -1,
                onBytesWritten: n =>
                {
                    downloaded += n;
                    if (totalBytes > 0)
                        tracker.ReportPercent((int)(downloaded * 100 / totalBytes));
                },
                idleCts,
                attemptCt).ConfigureAwait(false);

            if (totalBytes > 0 && downloaded != totalBytes)
                throw new IOException($"下載不完整：預期 {totalBytes} 位元組，實收 {downloaded} 位元組。");

            return true;
        }, $"下載 {_baseUri} 失敗", cancellationToken);

    private static async Task CopyStreamWithTimeoutAsync(
        Stream source,
        Func<ReadOnlyMemory<byte>, long, CancellationToken, ValueTask> writeChunk,
        long maxBytes,
        Action<int> onBytesWritten,
        CancellationTokenSource idleCts,
        CancellationToken cancellationToken)
    {
        long written = 0;
        byte[] buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
        try
        {
            while (true)
            {
                idleCts.CancelAfter(IdleReadTimeout);
                int bytesRead = await source.ReadAsync(buffer.AsMemory(0, BufferSize), idleCts.Token).ConfigureAwait(false);
                if (bytesRead <= 0) break;

                if (maxBytes >= 0 && written + bytesRead > maxBytes)
                    throw new IOException("伺服器回傳位元組數超出請求範圍。");

                await writeChunk(buffer.AsMemory(0, bytesRead), written, cancellationToken).ConfigureAwait(false);
                written += bytesRead;
                onBytesWritten(bytesRead);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    private static async Task<T> ExecuteWithRetryAsync<T>(
        Func<CancellationToken, Task<T>> action,
        string errorContext,
        CancellationToken cancellationToken)
    {
        Exception? lastException = null;

        for (int attempt = 0; attempt <= MaxRetry; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return await action(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (attempt < MaxRetry && IsTransientException(ex))
            {
                lastException = ex;
                int delayMs = 500 * (1 << attempt) + Random.Shared.Next(0, 250);
                await Task.Delay(delayMs, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                lastException = ex;
                break;
            }
        }

        throw new IOException($"{errorContext}（已重試 {MaxRetry + 1} 次）。", lastException);
    }

    private static List<Chunk> BuildChunks(long totalBytes)
    {
        long targetSize = totalBytes / (MaxConcurrency * 3);
        long alignedSize = ((targetSize + ChunkAlignment - 1) / ChunkAlignment) * ChunkAlignment;
        long chunkSize = Math.Clamp(alignedSize, MinChunkSize, MaxChunkSize);

        var chunks = new List<Chunk>((int)((totalBytes + chunkSize - 1) / chunkSize));
        for (long offset = 0; offset < totalBytes; offset += chunkSize)
            chunks.Add(new Chunk(offset, Math.Min(offset + chunkSize - 1, totalBytes - 1)));
        return chunks;
    }

    private static HttpRequestException CreateStatusException(HttpResponseMessage resp, string? message = null) =>
        new(message ?? $"HTTP {(int)resp.StatusCode} ({resp.ReasonPhrase})", inner: null, statusCode: resp.StatusCode);

    private static bool IsTransientException(Exception ex) => ex switch
    {
        HttpRequestException { StatusCode: HttpStatusCode code } =>
            code is HttpStatusCode.RequestTimeout
                or HttpStatusCode.TooManyRequests
                or HttpStatusCode.InternalServerError
                or HttpStatusCode.BadGateway
                or HttpStatusCode.ServiceUnavailable
                or HttpStatusCode.GatewayTimeout,
        HttpRequestException or IOException or TimeoutException or TaskCanceledException => true,
        _ => false
    };
}
