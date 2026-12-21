using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;

namespace Senswave.Users.Infrastructure.Diagnostics;

internal sealed class UsersStatisticsWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<OpenTelemetryOptions> options,
    UsersMetrics metrics,
    TimeProvider timeProvider,
    ILogger<UsersStatisticsWorker> logger) : StatisticsWorker(scopeFactory, options, logger)
{
    protected override async Task Refresh(IServiceProvider services, CancellationToken cancellationToken)
    {
        var context = services.GetRequiredService<UsersContext>();
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var registered = await context.Users.LongCountAsync(cancellationToken);
        var active = new List<long>();

        foreach (var (_, length) in UsersMetrics.Windows)
        {
            var since = now - length;
            active.Add(await context.Users.LongCountAsync(u => u.LastActiveAtUtc >= since, cancellationToken));
        }

        metrics.SetUsers(registered, active);
    }
}
