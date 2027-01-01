using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Integration.Devices.Events;
using Senswave.Integration.Devices.UnlinkDataPoints;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Operations.Consumers;

internal sealed class UnlinkDataPointsConsumer(
    TimeProvider timeProvider,
    IDataPointCommandRepository repository,
    IPublishMessageBus messageBus,
    ILogger<UnlinkDataPointsConsumer> logger) : IConsumer<UnlinkDataPointsRequest>
{
    public async Task Consume(ConsumeContext<UnlinkDataPointsRequest> context)
    {
        var result = await repository.Unlink(context.Message.DataPointIds, context.CancellationToken);

        if (result.IsFailure)
        {
            await context.RespondAsync<UnlinkDataPointsResponse>(BaseInternalResponse.Failure(result.Errors[0]));
            return;
        }

        foreach (var operation in result.Data)
        {
            await messageBus.Publish(new DeviceConfigurationChangedEvent
            {
                OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
                DeviceId = operation.DeviceId,
                OperationId = operation.OperationId,
                ChangeType = DeviceConfigurationChangeType.Operations,
                Change = DeviceChangeKind.Updated
            }, context.CancellationToken);
        }

        logger.LogInformation("[Count: {Count}] Unlinked operations from data points.", result.Data.Count);

        await context.RespondAsync<UnlinkDataPointsResponse>(BaseInternalResponse.Success());
    }
}
