using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Senswave.Infrastructure.Diagnostics.OpenTelemetry;

/// <summary>
/// Refreshes gauges that need the database. A gauge callback runs on the exporter thread and must
/// not query the database, so a worker reads the values on a timer and the gauge only returns them.
/// Does nothing when OpenTelemetry is disabled.
/// </summary>
public abstract class StatisticsWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<OpenTelemetryOptions> options,
    ILogger logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled)
            return;

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.StatisticsRefreshSeconds));

        do
        {
            await RefreshOnce(stoppingToken);
        }
        while (await WaitForNextTick(timer, stoppingToken));
    }

    protected abstract Task Refresh(IServiceProvider services, CancellationToken cancellationToken);

    private async Task RefreshOnce(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            await Refresh(scope.ServiceProvider, cancellationToken);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "[Worker: {worker}] Failed to refresh statistics.", GetType().Name);
        }
    }

    private static async Task<bool> WaitForNextTick(PeriodicTimer timer, CancellationToken cancellationToken)
    {
        try
        {
            return await timer.WaitForNextTickAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }
}
