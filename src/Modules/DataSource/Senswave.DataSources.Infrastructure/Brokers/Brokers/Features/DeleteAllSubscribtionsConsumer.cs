using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;
using Senswave.Integration.DataSource.DeleteAllSubscribtions;
using Senswave.Integration.DataSource.Events;
using Senswave.Integration.Devices.UnlinkDataPoints;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

internal sealed class DeleteAllSubscribtionsConsumer(
    TimeProvider timeProvider,
    ISubscribtionCommandRepository repository,
    ISubscribtionQueryRepository queryRepository,
    IBrokerQueryRepository brokerQueryRepository,
    IRequestClient<UnlinkDataPointsRequest> unlinkDataPointsClient,
    IPublishMessageBus messageBus,
    ILogger<DeleteAllSubscribtionsConsumer> logger) : IConsumer<DeleteAllSubscribtionsRequest>
{
    public async Task Consume(ConsumeContext<DeleteAllSubscribtionsRequest> context)
    {
        var brokerId = context.Message.DataSourceId;
        var subscribtionIds = await queryRepository.GetSubscribtionIds(brokerId, context.CancellationToken);

        var unlinkResponse = await unlinkDataPointsClient.GetResponse<UnlinkDataPointsResponse>(
            new UnlinkDataPointsRequest { DataPointIds = subscribtionIds },
            context.CancellationToken);

        if (unlinkResponse.Message.IsFailure)
        {
            logger.LogError("[BrokerId: {BrokerId}] [Error: {Error}] Failed to unlink operations from the broker.", brokerId, unlinkResponse.Message.Error.Code);
            await context.RespondAsync<DeleteAllSubscribtionsResponse>(BaseInternalResponse.Failure(unlinkResponse.Message.Error));
            return;
        }

        var removeResult = await repository.DeleteAllSubscribtions(brokerId, context.CancellationToken);

        if (removeResult.IsFailure)
        {
            logger.LogError("[BrokerId: {BrokerId}] [Error: {Error}] Failed to delete all subscriptions.", brokerId, removeResult.Errors[0].Code);
            await context.RespondAsync<DeleteAllSubscribtionsResponse>(BaseInternalResponse.Failure(removeResult.Errors[0]));
            return;
        }

        logger.LogInformation("[BrokerId: {BrokerId}] [Count: {Count}] Deleted all subscriptions.", brokerId, removeResult.Data.Count);

        foreach (var subscribtion in removeResult.Data)
            await messageBus.Publish(new UnsubscribeNotifications { BrokerId = brokerId, Topic = subscribtion.Topic }, context.CancellationToken);

        var broker = await brokerQueryRepository.GetBroker(brokerId, context.CancellationToken);

        if (broker is not null && removeResult.Data.Count > 0)
        {
            await messageBus.Publish(new DataSourceChangedEvent
            {
                OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
                DataSourceId = brokerId,
                OwnerId = broker.OwnerId,
                Resource = DataSourceChangeResource.Subscriptions,
                Change = DataSourceChangeKind.Reset,
            }, context.CancellationToken);
        }

        await context.RespondAsync<DeleteAllSubscribtionsResponse>(BaseInternalResponse.Success());
    }
}
