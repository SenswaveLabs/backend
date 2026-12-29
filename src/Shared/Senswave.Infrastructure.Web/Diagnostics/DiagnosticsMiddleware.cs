using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Senswave.Infrastructure.Diagnostics.Logging;
using Serilog.Context;
using System.Diagnostics;
using System.Globalization;

namespace Senswave.Infrastructure.Web.Diagnostics;

public class DiagnosticsMiddleware(ILogger<DiagnosticsMiddleware> logger) : IMiddleware
{
    private const int MaxRequestIdLength = 64;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();

        var path = context.Request.Path;
        var requestId = GetRequestId(context);
        Activity.Current?.SetBaggage(RequestTracking.BaggageName, requestId);

        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();
            logger.LogInformation("[Path: {Path}] [ElapsedMilliseconds: {ElapsedMilliseconds}] Request finished.", path, stopwatch.ElapsedMilliseconds);
            context.Response.Headers[RequestTracking.HeaderName] = requestId;
            context.Response.Headers["Response-Time"] = stopwatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture);
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("Path", path))
        {
            await next.Invoke(context);
        }
    }

    private static string GetRequestId(HttpContext context)
    {
        var header = context.Request.Headers[RequestTracking.HeaderName].FirstOrDefault();

        return IsValidRequestId(header) ? header! : context.TraceIdentifier;
    }

    // The id is written into every log row, so a client must not be able to write false labels with it.
    private static bool IsValidRequestId(string? value) =>
        value is { Length: > 0 and <= MaxRequestIdLength } &&
        value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' or ':');
}
