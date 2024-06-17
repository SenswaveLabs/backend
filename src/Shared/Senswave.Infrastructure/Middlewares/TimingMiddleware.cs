using Microsoft.AspNetCore.Http;
using System.Diagnostics;

namespace Senswave.Infrastructure.Middlewares;

public class TimingMiddleware(ILogger<TimingMiddleware> logger) : IMiddleware
{
    private readonly ILogger<TimingMiddleware> _logger = logger;
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();

        context.Response.OnStarting(() =>
        {
            stopwatch.Stop(); 
            _logger.LogDebug("Request: {@RequestPath}. Request Id: {RequestId}. Executed total of: {ElapsedMilliseconds} ms.", context.Request.Path, stopwatch.ElapsedMilliseconds);
            context.Response.Headers.Append("Response-Time", stopwatch.ElapsedMilliseconds.ToString());
            return Task.CompletedTask;
        });

        await next(context); 
    }
}
