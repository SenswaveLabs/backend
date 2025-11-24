
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Senswave.Infrastructure.Web.Diagnostics.Health;

public class HealthCheckMiddleware(IOptionsSnapshot<HealthOptions> options) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (context.Connection.LocalPort != options.Value.Port || 
            context.Request.Path != options.Value.Path)
        {
            await next(context);
            return;
        }

        var logger = context.RequestServices
            .GetRequiredService<ILogger<HealthCheckMiddleware>>();

        var healthCheckService = context.RequestServices
            .GetRequiredService<HealthCheckService>();

        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(options.Value.HealthCheckTimeoutSeconds));

        var report = await healthCheckService.CheckHealthAsync(cts.Token);

        if (report.Status == HealthStatus.Healthy)
        {
            logger.LogDebug("[Health: {status}] Health check enusred good service status.", report.Status);
            context.Response.StatusCode = 200;
        }
        else
        {
            logger.LogError("[Health: {status}] Health check failed indicates service problem.", report.Status);
            context.Response.StatusCode = 503;
        }

        await UIResponseWriter.WriteHealthCheckUIResponse(context, report);
    }
}
