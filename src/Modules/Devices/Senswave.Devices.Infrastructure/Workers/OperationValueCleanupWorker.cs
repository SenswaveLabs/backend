using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Senswave.Devices.Domain.Devices.Options;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Infrastructure.Workers;

public sealed class OperationValueCleanupWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<DevicesOptions> options,
    TimeProvider timeProvider,
    ILogger<OperationValueCleanupWorker> logger) : BackgroundService
{
    private readonly ValueHistoryOptions _history = options.Value.ValueHistory;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await SleepUntilMidnight(stoppingToken);
            await RemoveExpiredValues(stoppingToken);
        }
    }

    private Task SleepUntilMidnight(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        return Task.Delay(now.Date.AddDays(1) - now, timeProvider, cancellationToken);
    }

    private async Task RemoveExpiredValues(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IOperationCleanupRepository>();
            var olderThanUtc = timeProvider.GetUtcNow().UtcDateTime.AddDays(-_history.RetentionDays);
            var operationIds = await repository.GetOperationIds(cancellationToken);
            var removed = 0;

            // One operation at a time. A single delete for all of them reads the whole table and can
            // run into the database timeout.
            foreach (var operationId in operationIds)
            {
                removed += await repository.RemoveValuesOverLimit(operationId, _history.MaxValuesPerOperation, cancellationToken);
                removed += await repository.RemoveOldValues(operationId, olderThanUtc, _history.MinValuesPerOperation, cancellationToken);
            }

            logger.LogInformation("[Count: {Count}] Old operation values removed.", removed);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Failed to remove old operation values.");
        }
    }
}
