using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Application.Diagnostics;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;

namespace Senswave.Devices.Infrastructure.Workers;

internal sealed class DevicesStatisticsWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<OpenTelemetryOptions> options,
    DevicesInventoryMetrics metrics,
    ILogger<DevicesStatisticsWorker> logger) : StatisticsWorker(scopeFactory, options, logger)
{
    protected override async Task Refresh(IServiceProvider services, CancellationToken cancellationToken)
    {
        var context = services.GetRequiredService<DevicesContext>();

        metrics.SetDevices(await context.Devices.LongCountAsync(cancellationToken));
    }
}
