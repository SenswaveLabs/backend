using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;

namespace Senswave.Homes.Infrastructure.Diagnostics;

internal sealed class HomesStatisticsWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<OpenTelemetryOptions> options,
    HomesMetrics metrics,
    ILogger<HomesStatisticsWorker> logger) : StatisticsWorker(scopeFactory, options, logger)
{
    protected override async Task Refresh(IServiceProvider services, CancellationToken cancellationToken)
    {
        var context = services.GetRequiredService<HomesContext>();

        metrics.SetHomes(await context.Homes.LongCountAsync(cancellationToken));
    }
}
