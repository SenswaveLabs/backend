using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Senswave.Automations.Infrastructure;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Senswave.Users.Infrastructure;

namespace Senswave.Presentation.Statistics.Worker.Statistics;

/// <summary>
/// Reads the counts of every module regularly and records them as gauges. Skips modules whose meter
/// is turned off, and does nothing when OpenTelemetry is disabled.
/// </summary>
public sealed class StatisticsWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<OpenTelemetryOptions> options,
    StatisticsMetrics metrics,
    TimeProvider timeProvider,
    ILogger<StatisticsWorker> logger) : BackgroundService
{
    private static readonly int[] ActivityWindowsInDays = [1, 7, 30];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled)
            return;

        var switches = options.Value.Metrics;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.StatisticsRefreshSeconds), timeProvider);

        do
        {
            if (switches.Users)
                await Refresh<UsersContext>(ReadUsers, stoppingToken);

            if (switches.Devices)
                await Refresh<DevicesContext>(ReadDevices, stoppingToken);

            if (switches.Homes)
                await Refresh<HomesContext>(ReadHomes, stoppingToken);

            if (switches.Automations)
                await Refresh<AutomationsContext>(ReadAutomations, stoppingToken);

            if (switches.DataSources)
                await Refresh<DataSourcesContext>(ReadDataSources, stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    /// <summary>
    /// A failed read is only logged, so the other modules are still read. The next refresh tries again.
    /// </summary>
    private async Task Refresh<TContext>(Func<TContext, CancellationToken, Task> read, CancellationToken cancellationToken)
        where TContext : DbContext
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            await read(scope.ServiceProvider.GetRequiredService<TContext>(), cancellationToken);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "[Context: {Context}] Failed to read statistics.", typeof(TContext).Name);
        }
    }

    private async Task ReadUsers(UsersContext context, CancellationToken cancellationToken)
    {
        metrics.RecordRegisteredUsers(await context.Users.LongCountAsync(cancellationToken));

        foreach (var days in ActivityWindowsInDays)
        {
            var since = timeProvider.GetUtcNow().UtcDateTime.AddDays(-days);
            metrics.RecordActiveUsers(days, await context.Users.LongCountAsync(user => user.LastActiveAtUtc >= since, cancellationToken));
        }
    }

    private async Task ReadDevices(DevicesContext context, CancellationToken cancellationToken) =>
        metrics.RecordDevices(await context.Devices.LongCountAsync(cancellationToken));

    private async Task ReadHomes(HomesContext context, CancellationToken cancellationToken) =>
        metrics.RecordHomes(await context.Homes.LongCountAsync(cancellationToken));

    private async Task ReadAutomations(AutomationsContext context, CancellationToken cancellationToken)
    {
        metrics.RecordAutomations(enabled: true, await context.Automations.LongCountAsync(x => x.IsEnabled, cancellationToken));
        metrics.RecordAutomations(enabled: false, await context.Automations.LongCountAsync(x => !x.IsEnabled, cancellationToken));
    }

    private async Task ReadDataSources(DataSourcesContext context, CancellationToken cancellationToken) =>
        metrics.RecordBrokers(await context.Brokers.LongCountAsync(cancellationToken));
}
