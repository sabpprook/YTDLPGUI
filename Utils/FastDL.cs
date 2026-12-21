using System.Buffers;
using System.Net;
using System.Net.Http.Headers;
using Microsoft.Win32.SafeHandles;

namespace YTDLPGUI.Utils;

/// <summary>
/// 高速多執行緒分段下載器（供核心執行檔與主程式更新使用）：
/// 支援 HEAD → GET Range 0-0 探測、動態分片預先配置、強 ETag 驗證、
/// CDN 預簽章 URL 過期單飛刷新與單調遞增進度回報。
/// </summary>
internal sealed class FastDL(string url)
{
    private readonly record struct Chunk(long From, long To);

    private sealed record ProbeResult(Uri ResolvedUri, long? ContentLength, bool SupportsRange, EntityTagHeaderValue? ETag);

    /// <summary>跨分片共用的執行期狀態（原位進度累加與預簽章網址單飛刷新鎖）。</summary>
    private sealed class DownloadState(Uri resolvedUri, long totalBytes, EntityTagHeaderValue? eTag) : IDisposable
    {
        private Uri _resolvedUri = resolvedUri;
        private long _downloadedBytes;
        private int _lastReportedProgress = -1;
        private readonly SemaphoreSlim _refreshGate = new(1, 1);

        public Uri ResolvedUri => Volatile.Read(ref _resolvedUri);
        public long TotalBytes { get; } = totalBytes;
        public EntityTagHeaderValue? ETag { get; } = eTag;

        public long AddDownloaded(long delta) => Interlocked.Add(ref _downloadedBytes, delta);

        /// <summary>以 CAS 確保進度百分比單調遞增，避免多執行緒交錯回報倒退。</summary>
        public void ReportProgress(IProgress<int>? progress, int percent)
        {
            if (progress is null) return;

            int clamped = Math.Clamp(percent, 0, 100);
            while (true)
            {
                int current = Volatile.Read(ref _lastReportedProgress);
                if (clamped <= current)
                    return;

                if (Interlocked.CompareExchange(ref _lastReportedProgress, clamped, current) == current)
                {
                    progress.Report(clamped);
                    return;
                }
            }
        }

        /// <summary>多條分片同時遇預簽章過期時，僅放行首條重新探測並共用新網址。</summary>
        public async Task<Uri> RefreshUriAsync(Uri failedUri, Func<CancellationToken, Task<Uri>> refreshFactory, CancellationToken ct)
        {
            await _refreshGate.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                Uri current = Volatile.Read(ref _resolvedUri);
                if (current != failedUri)
                    return current;

                Uri refreshed = await refreshFactory(ct).ConfigureAwait(false);
                Volatile.Write(ref _resolvedUri, refreshed);
                return refreshed;
            }
            finally
            {
                _refreshGate.Release();
            }
        }

        public void Dispose() => _refreshGate.Dispose();
    }

    private const long MinChunkSize = 2 * 1024 * 1024; // 2 MB
    private const long MaxChunkSize = 8 * 1024 * 1024; // 8 MB
    private const long ChunkAlignment = 256 * 1024;    // 256 KB
    private const int BufferSize = 81920;              // 80 KB
    private const int MaxRetry = 3;
    private const int MaxConcurrency = 8;
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan IdleReadTimeout = TimeSpan.FromSeconds(30);

    private static readonly HttpClient SharedClient = CreateHttpClient();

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

    /// <summary>下載目標檔案；支援 Range 且大於最小分片時啟用並行分片下載，否則退回單串流。</summary>
    public async Task DownloadFileAsync(string filename, CancellationToken cancellationToken = default, IProgress<int>? progress = null)
    {
        var probe = await ProbeWithRetryAsync(cancellationToken).ConfigureAwait(false);
        long totalBytes = probe.ContentLength ?? 0;

        using var state = new DownloadState(probe.ResolvedUri, totalBytes, probe.ETag);
        bool completed = false;
        try
        {
            if (probe.SupportsRange && totalBytes > MinChunkSize)
                await DownloadChunkedAsync(state, filename, cancellationToken, progress).ConfigureAwait(false);
            else
                await DownloadSingleStreamAsync(state, filename, cancellationToken, progress).ConfigureAwait(false);

            state.ReportProgress(progress, 100);
            completed = true;
        }
        finally
        {
            if (!completed)
                Helper.TryDeleteFile(filename);
        }
    }

    private async Task<ProbeResult> ProbeWithRetryAsync(CancellationToken cancellationToken)
    {
        Exception? lastException = null;

        for (int attempt = 0; attempt <= MaxRetry; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return await ProbeOnceAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (attempt < MaxRetry && IsTransientException(ex))
            {
                lastException = ex;
                await DelayBackoffAsync(attempt, retryAfter: null, cancellationToken).ConfigureAwait(false);
            }
        }

        throw new IOException($"無法探測下載資源 {_baseUri}（已重試 {MaxRetry + 1} 次）。", lastException);
    }

    private async Task<ProbeResult> ProbeOnceAsync(CancellationToken cancellationToken)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(IdleReadTimeout);

        using (var headReq = CreateRequest(HttpMethod.Head, _baseUri))
        using (var headResp = await SharedClient.SendAsync(headReq, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token).ConfigureAwait(false))
        {
            if (headResp.IsSuccessStatusCode)
            {
                var resolvedUri = headResp.RequestMessage?.RequestUri ?? _baseUri;
                var contentLength = headResp.Content.Headers.ContentLength;
                bool supportsRange = headResp.Headers.AcceptRanges.Contains("bytes", StringComparer.OrdinalIgnoreCase);
                var etag = GetStrongETag(headResp);

                if (contentLength.HasValue && supportsRange)
                    return new ProbeResult(resolvedUri, contentLength, true, etag);
            }
            else if (headResp.StatusCode is not (HttpStatusCode.MethodNotAllowed or HttpStatusCode.Forbidden or HttpStatusCode.BadRequest))
            {
                ThrowForStatusCode(headResp);
            }
        }

        // 部分 CDN 封鎖 HEAD 或省略 Accept-Ranges，退回 GET Range: bytes=0-0 探測真實長度與續傳支援
        timeoutCts.CancelAfter(IdleReadTimeout);
        using var rangeReq = CreateRequest(HttpMethod.Get, _baseUri);
        rangeReq.Headers.Range = new RangeHeaderValue(0, 0);

        using var rangeResp = await SharedClient.SendAsync(rangeReq, HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token).ConfigureAwait(false);
        if (rangeResp.StatusCode == HttpStatusCode.PartialContent)
        {
            var resolvedUri = rangeResp.RequestMessage?.RequestUri ?? _baseUri;
            long? totalLength = rangeResp.Content.Headers.ContentRange?.Length;
            return new ProbeResult(resolvedUri, totalLength, totalLength.HasValue, GetStrongETag(rangeResp));
        }

        if (rangeResp.IsSuccessStatusCode)
        {
            var resolvedUri = rangeResp.RequestMessage?.RequestUri ?? _baseUri;
            return new ProbeResult(resolvedUri, rangeResp.Content.Headers.ContentLength, false, GetStrongETag(rangeResp));
        }

        if (rangeResp.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable)
        {
            var resolvedUri = rangeResp.RequestMessage?.RequestUri ?? _baseUri;
            return new ProbeResult(resolvedUri, rangeResp.Content.Headers.ContentRange?.Length ?? 0, false, GetStrongETag(rangeResp));
        }

        ThrowForStatusCode(rangeResp);
        return new ProbeResult(_baseUri, null, false, null);
    }

    private async Task DownloadChunkedAsync(DownloadState state, string filename, CancellationToken cancellationToken, IProgress<int>? progress)
    {
        var chunks = BuildChunks(state.TotalBytes);

        using SafeFileHandle fileHandle = File.OpenHandle(
            filename,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            FileOptions.Asynchronous | FileOptions.RandomAccess,
            preallocationSize: state.TotalBytes);

        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = Math.Min(MaxConcurrency, chunks.Count),
            CancellationToken = cancellationToken
        };

        await Parallel.ForEachAsync(chunks, parallelOptions, async (chunk, ct) =>
        {
            await DownloadChunkWithRetryAsync(state, fileHandle, chunk, ct, progress).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    private async Task DownloadChunkWithRetryAsync(
        DownloadState state,
        SafeFileHandle fileHandle,
        Chunk chunk,
        CancellationToken cancellationToken,
        IProgress<int>? progress)
    {
        long expectedLength = chunk.To - chunk.From + 1;
        Exception? lastException = null;
        bool hasRefreshedUri = false;

        for (int attempt = 0; attempt <= MaxRetry; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            long attemptWritten = 0;
            TimeSpan? retryAfter = null;
            Uri currentUri = state.ResolvedUri;

            try
            {
                using var idleCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                idleCts.CancelAfter(IdleReadTimeout);

                using var req = CreateRequest(HttpMethod.Get, currentUri);
                req.Headers.Range = new RangeHeaderValue(chunk.From, chunk.To);
                if (state.ETag is not null)
                    req.Headers.IfRange = new RangeConditionHeaderValue(state.ETag);

                using var resp = await SharedClient.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, idleCts.Token).ConfigureAwait(false);

                // GitHub / CDN 預簽章網址中途過期時重新解析一次原始網址
                if (resp.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized &&
                    !hasRefreshedUri && currentUri != _baseUri)
                {
                    hasRefreshedUri = true;
                    await state.RefreshUriAsync(currentUri, async ct =>
                    {
                        var refreshed = await ProbeOnceAsync(ct).ConfigureAwait(false);
                        return refreshed.ResolvedUri;
                    }, cancellationToken).ConfigureAwait(false);
                    continue;
                }

                if (resp.StatusCode != HttpStatusCode.PartialContent)
                {
                    retryAfter = GetRetryAfterDelay(resp);
                    ThrowForStatusCode(resp, $"區段 {chunk.From}-{chunk.To} 預期回傳 206，實際為 {(int)resp.StatusCode} {resp.ReasonPhrase}。");
                }

                await using var stream = await resp.Content.ReadAsStreamAsync(idleCts.Token).ConfigureAwait(false);
                byte[] buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
                try
                {
                    long writeOffset = chunk.From;
                    while (true)
                    {
                        idleCts.CancelAfter(IdleReadTimeout);
                        int bytesRead = await stream.ReadAsync(buffer.AsMemory(0, BufferSize), idleCts.Token).ConfigureAwait(false);
                        if (bytesRead <= 0) break;

                        if (attemptWritten + bytesRead > expectedLength)
                            throw new IOException($"區段 {chunk.From}-{chunk.To} 回傳位元組數超出請求範圍。");

                        await RandomAccess.WriteAsync(fileHandle, buffer.AsMemory(0, bytesRead), writeOffset, cancellationToken).ConfigureAwait(false);
                        writeOffset += bytesRead;
                        attemptWritten += bytesRead;

                        long totalDownloaded = state.AddDownloaded(bytesRead);
                        if (state.TotalBytes > 0)
                            state.ReportProgress(progress, (int)(totalDownloaded * 100 / state.TotalBytes));
                    }
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(buffer);
                }

                if (attemptWritten != expectedLength)
                    throw new IOException($"區段 {chunk.From}-{chunk.To} 下載不完整：預期 {expectedLength} 位元組，實收 {attemptWritten} 位元組。");

                return;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                if (attemptWritten > 0)
                    state.AddDownloaded(-attemptWritten);
                throw;
            }
            catch (Exception ex)
            {
                if (attemptWritten > 0)
                    state.AddDownloaded(-attemptWritten);

                lastException = ex;
                if (attempt < MaxRetry && IsTransientException(ex))
                {
                    await DelayBackoffAsync(attempt, retryAfter, cancellationToken).ConfigureAwait(false);
                    continue;
                }
                break;
            }
        }

        throw new IOException($"區段 {chunk.From}-{chunk.To} 下載失敗（已重試 {MaxRetry + 1} 次）。", lastException);
    }

    private async Task DownloadSingleStreamAsync(DownloadState state, string filename, CancellationToken cancellationToken, IProgress<int>? progress)
    {
        Exception? lastException = null;

        for (int attempt = 0; attempt <= MaxRetry; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            TimeSpan? retryAfter = null;

            try
            {
                using var idleCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                idleCts.CancelAfter(IdleReadTimeout);

                using var req = CreateRequest(HttpMethod.Get, state.ResolvedUri);
                using var resp = await SharedClient.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, idleCts.Token).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                {
                    retryAfter = GetRetryAfterDelay(resp);
                    ThrowForStatusCode(resp);
                }

                long totalBytes = resp.Content.Headers.ContentLength ?? state.TotalBytes;
                long downloaded = 0;

                await using var stream = await resp.Content.ReadAsStreamAsync(idleCts.Token).ConfigureAwait(false);
                await using var fileStream = new FileStream(
                    filename,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    BufferSize,
                    FileOptions.Asynchronous | FileOptions.SequentialScan);

                byte[] buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
                try
                {
                    while (true)
                    {
                        idleCts.CancelAfter(IdleReadTimeout);
                        int bytesRead = await stream.ReadAsync(buffer.AsMemory(0, BufferSize), idleCts.Token).ConfigureAwait(false);
                        if (bytesRead <= 0) break;

                        await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken).ConfigureAwait(false);
                        downloaded += bytesRead;

                        if (totalBytes > 0)
                            state.ReportProgress(progress, (int)(downloaded * 100 / totalBytes));
                    }
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(buffer);
                }

                if (totalBytes > 0 && downloaded != totalBytes)
                    throw new IOException($"下載不完整：預期 {totalBytes} 位元組，實收 {downloaded} 位元組。");

                return;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                lastException = ex;
                if (attempt < MaxRetry && IsTransientException(ex))
                {
                    await DelayBackoffAsync(attempt, retryAfter, cancellationToken).ConfigureAwait(false);
                    continue;
                }
                break;
            }
        }

        throw new IOException($"下載 {state.ResolvedUri} 失敗（已重試 {MaxRetry + 1} 次）。", lastException);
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

    private static HttpRequestMessage CreateRequest(HttpMethod method, Uri uri) =>
        new(method, uri)
        {
            Version = HttpVersion.Version20,
            VersionPolicy = HttpVersionPolicy.RequestVersionOrHigher
        };

    private static EntityTagHeaderValue? GetStrongETag(HttpResponseMessage resp)
    {
        var etag = resp.Headers.ETag;
        return etag is { IsWeak: false } ? etag : null;
    }

    private static TimeSpan? GetRetryAfterDelay(HttpResponseMessage resp)
    {
        var ra = resp.Headers.RetryAfter;
        if (ra is null) return null;
        if (ra.Delta.HasValue && ra.Delta.Value > TimeSpan.Zero)
            return ra.Delta.Value < TimeSpan.FromSeconds(15) ? ra.Delta.Value : TimeSpan.FromSeconds(15);
        if (ra.Date.HasValue)
        {
            var delta = ra.Date.Value - DateTimeOffset.UtcNow;
            if (delta > TimeSpan.Zero)
                return delta < TimeSpan.FromSeconds(15) ? delta : TimeSpan.FromSeconds(15);
        }
        return null;
    }

    private static void ThrowForStatusCode(HttpResponseMessage resp, string? message = null) =>
        throw new HttpRequestException(
            message ?? $"HTTP {(int)resp.StatusCode} ({resp.ReasonPhrase})",
            inner: null,
            statusCode: resp.StatusCode);

    private static bool IsTransientException(Exception ex) => ex switch
    {
        HttpRequestException { StatusCode: HttpStatusCode code } =>
            code is HttpStatusCode.RequestTimeout
                or HttpStatusCode.TooManyRequests
                or HttpStatusCode.InternalServerError
                or HttpStatusCode.BadGateway
                or HttpStatusCode.ServiceUnavailable
                or HttpStatusCode.GatewayTimeout,
        HttpRequestException => true,
        IOException => true,
        TimeoutException => true,
        TaskCanceledException => true,
        _ => false
    };

    private static Task DelayBackoffAsync(int attempt, TimeSpan? retryAfter, CancellationToken cancellationToken)
    {
        if (retryAfter.HasValue)
            return Task.Delay(retryAfter.Value, cancellationToken);

        int baseDelayMs = 500 * (1 << attempt);
        int jitterMs = Random.Shared.Next(0, 250);
        return Task.Delay(baseDelayMs + jitterMs, cancellationToken);
    }
}
