namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Sends a request again when the API answers 429. The environment keeps its production rate
/// limits, and one run makes more anonymous calls than the limit allows.
/// </summary>
public sealed class RateLimitHandler(HttpMessageHandler innerHandler) : DelegatingHandler(innerHandler)
{
    private const int MaxRetries = 4;
    private static readonly TimeSpan DefaultWait = TimeSpan.FromSeconds(30);
    /// <summary>
    /// The longest time one request waits for the limit in total. A client must allow more than this.
    /// </summary>
    public static readonly TimeSpan MaxTotalWait = TimeSpan.FromSeconds(150);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Content is not null)
            await request.Content.LoadIntoBufferAsync(cancellationToken);

        var response = await base.SendAsync(request, cancellationToken);
        var waited = TimeSpan.Zero;

        for (var retry = 1; retry <= MaxRetries && response.StatusCode == HttpStatusCode.TooManyRequests; retry++)
        {
            var wait = WaitTime(response);
            if (waited + wait > MaxTotalWait)
                break;

            response.Dispose();
            await Task.Delay(wait, cancellationToken);
            waited += wait;

            using var retryRequest = await Clone(request, cancellationToken);
            response = await base.SendAsync(retryRequest, cancellationToken);
        }

        return response;
    }

    private static TimeSpan WaitTime(HttpResponseMessage response)
    {
        var retryAfter = response.Headers.RetryAfter;

        var wait = retryAfter?.Delta
            ?? (retryAfter?.Date is { } date ? date - DateTimeOffset.UtcNow : DefaultWait);

        return wait < TimeSpan.Zero ? TimeSpan.Zero : wait;
    }

    private static async Task<HttpRequestMessage> Clone(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version,
            VersionPolicy = request.VersionPolicy,
        };

        foreach (var header in request.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

        if (request.Content is not null)
        {
            var content = new ByteArrayContent(await request.Content.ReadAsByteArrayAsync(cancellationToken));
            foreach (var header in request.Content.Headers)
                content.Headers.TryAddWithoutValidation(header.Key, header.Value);

            clone.Content = content;
        }

        return clone;
    }
}
