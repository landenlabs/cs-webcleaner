// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Threading.Channels;

namespace WebCleanerNS.Core;

/// <summary>
/// Reads a web site over HTTP: follows its links, or asks for given files.
/// </summary>
public static class WebSite
{
    /// <summary>Simultaneous requests.</summary>
    private const int Workers = 8;
    /// <summary>Guards against sites that generate endless links.</summary>
    private const int MaxLinks = 50_000;
    private const int MaxPageBytes = 16 * 1024 * 1024;

    // One client for the life of the program: a client per request leaks sockets.
    private static readonly HttpClient Client = CreateClient();

    private static readonly HashSet<string> PageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        "", ".html", ".htm", ".xhtml", ".shtml", ".php", ".asp", ".aspx", ".jsp", ".cgi", ".pl", ".css",
    };

    private static HttpClient CreateClient()
    {
        SocketsHttpHandler handler = new()
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            ConnectTimeout = TimeSpan.FromSeconds(15),
            PooledConnectionIdleTimeout = TimeSpan.FromSeconds(10),     // a crawl visits hundreds of other servers once
            MaxConnectionsPerServer = Workers,
            // No automatic decompression: sizes must be those of the files.
        };
        HttpClient client = new(handler) { Timeout = TimeSpan.FromSeconds(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; WebCleaner/2.0)");
        client.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue { NoCache = true };
        return client;
    }

    /// <summary>
    /// Where a page really is. "http://site/photos" can lead to "https://www.site/photos/", and links are relative to that.
    /// </summary>
    public static async Task<Uri> ResolveAsync(Uri page, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await SendAsync(HttpMethod.Get, page, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return response.RequestMessage?.RequestUri ?? page;
    }

    /// <summary>List the links of one page without requesting them.</summary>
    public static async Task<IReadOnlyList<WebLink>> ReadPageAsync(Uri page, CancellationToken cancellationToken)
    {
        Uri baseUrl = SitePath.BaseOf(page);
        Response response = await RequestAsync(new WebLink(page, "", LinkZone.Start) { IsInSite = true }, baseUrl, cancellationToken)
            .ConfigureAwait(false);
        HashSet<string> seen = [SitePath.UrlKey(page)];
        return [response.Link, .. response.Links
            .Where(link => seen.Add(SitePath.UrlKey(link.Url)))
            .Select(link => link with { IsInSite = SitePath.IsInSite(baseUrl, link.Url) })];
    }

    /// <summary>
    /// Request a page and everything it links to, continuing with the pages in the same directory and below.
    /// Links to other sites are checked but not followed. Each link is reported once, when it has been checked.
    /// </summary>
    public static IAsyncEnumerable<IReadOnlyList<WebLink>> CrawlAsync(Uri start, CancellationToken cancellationToken) =>
        Batcher.RunAsync<WebLink>(async (writer, token) =>
        {
            Uri baseUrl = SitePath.BaseOf(start);
            Channel<WebLink> work = Channel.CreateUnbounded<WebLink>();
            HashSet<string> seen = [];
            int pending = 0;            // links found but not finished; the crawl is over when it drops to zero
            using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(token);

            Enqueue([new WebLink(start, "", LinkZone.Start)]);
            await Task.WhenAll(Enumerable.Range(0, Workers).Select(_ => WorkAsync())).ConfigureAwait(false);

            void Enqueue(IEnumerable<WebLink> links)
            {
                lock (seen)
                {
                    foreach (WebLink link in links)
                    {
                        if (!seen.Add(SitePath.UrlKey(link.Url)))
                            continue;
                        if (!SitePath.IsWeb(link.Url))
                            writer.TryWrite(link with { State = LinkState.Ignored, Status = $"{link.Url.Scheme}: not checked" });
                        else if (seen.Count > MaxLinks)
                            writer.TryWrite(link with { State = LinkState.Ignored, Status = "Link limit reached" });
                        else
                        {
                            Interlocked.Increment(ref pending);
                            work.Writer.TryWrite(link with { IsInSite = SitePath.IsInSite(baseUrl, link.Url) });
                        }
                    }
                }
            }

            async Task WorkAsync()
            {
                try
                {
                    await foreach (WebLink link in work.Reader.ReadAllAsync(stop.Token).ConfigureAwait(false))
                    {
                        Response response = await RequestAsync(link, baseUrl, stop.Token).ConfigureAwait(false);
                        writer.TryWrite(response.Link);
                        Enqueue(response.Links);
                        if (Interlocked.Decrement(ref pending) == 0)
                            work.Writer.TryComplete();
                    }
                }
                catch
                {
                    stop.Cancel();      // otherwise the other workers wait forever for the link lost here
                    throw;
                }
            }
        }, cancellationToken);

    /// <summary>Ask the server for each of the files, whether or not a page links to them.</summary>
    public static IAsyncEnumerable<IReadOnlyList<WebFile>> ProbeAsync(Uri baseUrl, IReadOnlyCollection<string> paths, CancellationToken cancellationToken) =>
        Batcher.RunAsync<WebFile>((writer, token) =>
            Parallel.ForEachAsync(paths, new ParallelOptions { MaxDegreeOfParallelism = Workers, CancellationToken = token },
                async (path, itemToken) =>
                {
                    WebLink link = new(SitePath.ToUrl(baseUrl, path), "", LinkZone.Link) { IsInSite = true };
                    Response response = await RequestAsync(link, null, itemToken).ConfigureAwait(false);
                    writer.TryWrite(ToWebFile(path, response.Link, response.StatusCode, isLinked: false));
                }), cancellationToken);

    /// <summary>The web inventory according to a crawl. Several links can lead to the same file.</summary>
    public static Dictionary<string, WebFile> ToInventory(Uri baseUrl, IEnumerable<WebLink> links)
    {
        Dictionary<string, WebFile> files = new(StringComparer.Ordinal);
        foreach (WebLink link in links)
        {
            if (link.State is LinkState.Ok or LinkState.Broken or LinkState.Refused && SitePath.FromUrl(baseUrl, link.Url) is { } path)
            {
                WebFile file = ToWebFile(path, link, null, isLinked: true);
                if (!files.TryGetValue(path, out WebFile? known) || known.Presence != WebPresence.Exists)
                    files[path] = file;
            }
        }
        return files;
    }

    /// <summary>Download a static file as stored on the server.</summary>
    public static async Task DownloadAsync(Uri url, Stream target, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await Client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        if (!IsStatic(response))
            throw new IOException("The web server generates this file, so the original can only be read by FTP.");
        if (response.RequestMessage?.RequestUri is { } final && SitePath.UrlKey(final) != SitePath.UrlKey(url))
            throw new IOException($"The web server redirects this file to {final}.");
        await response.Content.CopyToAsync(target, cancellationToken).ConfigureAwait(false);
        if (response.Content.Headers.ContentLength is { } length && target.Length != length)
            throw new IOException($"The download is incomplete: {target.Length:N0} of {length:N0} bytes.");
    }

    private static WebFile ToWebFile(string path, WebLink link, HttpStatusCode? code, bool isLinked)
    {
        // Only "not found" proves that a file is missing. Others, like .htaccess, exist but are never served.
        bool missing = code is HttpStatusCode.NotFound or HttpStatusCode.Gone
            || (code is null && link.State == LinkState.Broken && link.Status.StartsWith("404", StringComparison.Ordinal));
        WebPresence presence = link.State == LinkState.Ok ? WebPresence.Exists : missing ? WebPresence.Missing : WebPresence.Unknown;
        return new WebFile(path, presence, link.Status, link.IsStatic ? link.Size : null, link.IsStatic ? link.ModifiedUtc : null, isLinked);
    }

    private sealed record Response(WebLink Link, IReadOnlyList<WebLink> Links, HttpStatusCode? StatusCode);

    /// <summary>
    /// Request a link. With a followUrl, pages below it are read and their links returned.
    /// Failures are results, not exceptions; only cancellation is thrown.
    /// </summary>
    private static async Task<Response> RequestAsync(WebLink link, Uri? followUrl, CancellationToken cancellationToken)
    {
        bool read = followUrl is not null && SitePath.IsInSite(followUrl, link.Url)
            && link.Url.Query.Length == 0       // a query can generate any number of pages
            && PageExtensions.Contains(Path.GetExtension(link.Url.AbsolutePath));

        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await SendAsync(link, read ? followUrl : null, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested
                && ex is HttpRequestException or IOException or OperationCanceledException or InvalidOperationException or NotSupportedException)
            {
                bool permanent = ex is HttpRequestException { HttpRequestError: HttpRequestError.NameResolutionError or HttpRequestError.SecureConnectionError }
                    or InvalidOperationException or NotSupportedException;
                if (attempt == 1 && !permanent)
                    continue;
                return new Response(link with { State = LinkState.Broken, Status = Describe(ex) }, [], null);
            }
        }
    }

    private static async Task<Response> SendAsync(WebLink link, Uri? followUrl, CancellationToken cancellationToken)
    {
        HttpMethod method = followUrl is null ? HttpMethod.Head : HttpMethod.Get;
        HttpResponseMessage response = await SendAsync(method, link.Url, cancellationToken).ConfigureAwait(false);
        try
        {
            // Some servers refuse HEAD, or answer it wrongly. A 404 for HEAD is only trusted on the site itself.
            if (method == HttpMethod.Head && !response.IsSuccessStatusCode
                && (!link.IsInSite || response.StatusCode is HttpStatusCode.MethodNotAllowed or HttpStatusCode.NotImplemented))
            {
                response.Dispose();
                response = await SendAsync(HttpMethod.Get, link.Url, cancellationToken).ConfigureAwait(false);
            }

            if (IsRefusal(response) && RetryDelay(response) is { } delay)
            {
                response.Dispose();
                await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
                response = await SendAsync(method, link.Url, cancellationToken).ConfigureAwait(false);
            }

            HttpContentHeaders headers = response.Content.Headers;
            Uri final = response.RequestMessage?.RequestUri ?? link.Url;
            bool redirected = SitePath.UrlKey(final) != SitePath.UrlKey(link.Url);
            bool ok = response.IsSuccessStatusCode;
            string status = $"{(int)response.StatusCode} {response.ReasonPhrase}".TrimEnd();

            // Some sites and providers redirect to an error page instead of answering 404.
            if (ok && redirected && final.AbsolutePath.Contains("error", StringComparison.OrdinalIgnoreCase)
                && !link.Url.AbsolutePath.Contains("error", StringComparison.OrdinalIgnoreCase))
            {
                ok = false;
            }
            if (redirected)
                status += $" -> {final}";

            long? size = headers.ContentLength;
            IReadOnlyList<WebLink> links = [];
            if (ok && followUrl is not null && SitePath.IsInSite(followUrl, final)
                && headers.ContentType?.MediaType is "text/html" or "application/xhtml+xml" or "text/css")
            {
                using MemoryStream body = await ReadBodyAsync(response, cancellationToken).ConfigureAwait(false);
                size ??= body.Length;
                links = headers.ContentType.MediaType == "text/css"
                    ? [.. LinkParser.ParseCss(Encoding.UTF8.GetString(body.GetBuffer(), 0, (int)body.Length), final, final.AbsoluteUri)]
                    : LinkParser.ParseHtml(body, final);
            }

            WebLink result = link with
            {
                State = ok ? LinkState.Ok : IsRefusal(response) ? LinkState.Refused : LinkState.Broken,
                Status = status,
                Size = ok ? size : null,
                ModifiedUtc = ok ? headers.LastModified?.UtcDateTime : null,
                IsStatic = ok && !redirected && IsStatic(response),
            };
            return new Response(result, links, response.StatusCode);
        }
        finally
        {
            response.Dispose();
        }
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpMethod method, Uri url, CancellationToken cancellationToken)
    {
        using HttpRequestMessage request = new(method, url);
        return await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
    }

    private static bool IsRefusal(HttpResponseMessage response) =>
        response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable;

    /// <summary>How long the server asks to wait, if it does and that is reasonable.</summary>
    private static TimeSpan? RetryDelay(HttpResponseMessage response)
    {
        TimeSpan? delay = response.Headers.RetryAfter is { } retry ? retry.Delta ?? retry.Date - DateTimeOffset.UtcNow : null;
        return delay > TimeSpan.FromSeconds(30) ? null : delay < TimeSpan.Zero ? TimeSpan.Zero : delay;
    }

    /// <summary>
    /// A stored file has a length and a date. Servers leave them out when they generate the content.
    /// </summary>
    private static bool IsStatic(HttpResponseMessage response) =>
        response.Content.Headers is { ContentLength: not null, LastModified: not null, ContentEncoding.Count: 0 };

    // HttpClient.Timeout ends with the headers when they are read separately, so the body needs its own limit.
    private static async Task<MemoryStream> ReadBodyAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));
        await using Stream stream = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
        MemoryStream body = new();
        byte[] buffer = new byte[81920];
        int count;
        while ((count = await stream.ReadAsync(buffer, timeout.Token).ConfigureAwait(false)) > 0)
        {
            body.Write(buffer, 0, count);
            if (body.Length > MaxPageBytes)
                break;
        }
        body.Position = 0;
        return body;
    }

    private static string Describe(Exception ex) => ex switch
    {
        OperationCanceledException => "Timeout",
        HttpRequestException { HttpRequestError: HttpRequestError.NameResolutionError } => "Unknown host",
        HttpRequestException { HttpRequestError: HttpRequestError.SecureConnectionError } => "TLS error: " + (ex.InnerException?.Message ?? ex.Message),
        { InnerException: SocketException socket } => socket.SocketErrorCode.ToString(),
        _ => ex.Message,
    };
}
