using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Application.Diagnostics;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;

namespace Senswave.Automations.Infrastructure.Workers;

internal sealed class AutomationsStatisticsWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<OpenTelemetryOptions> options,
    AutomationsInventoryMetrics metrics,
    ILogger<AutomationsStatisticsWorker> logger) : StatisticsWorker(scopeFactory, options, logger)
{
    protected override async Task Refresh(IServiceProvider services, CancellationToken cancellationToken)
    {
        var context = services.GetRequiredService<AutomationsContext>();

        var counts = await context.Automations
            .GroupBy(automation => automation.IsEnabled)
            .Select(group => new { IsEnabled = group.Key, Count = group.LongCount() })
            .ToListAsync(cancellationToken);

        metrics.SetAutomations(
            counts.Where(x => x.IsEnabled).Sum(x => x.Count),
            counts.Where(x => !x.IsEnabled).Sum(x => x.Count));
    }
}
