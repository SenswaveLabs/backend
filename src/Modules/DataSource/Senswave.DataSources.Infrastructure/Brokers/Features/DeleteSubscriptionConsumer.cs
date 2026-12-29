using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;
using Senswave.Integration.DataSource.DeleteSubscription;
using Senswave.Integration.DataSource.Events;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Features;

internal sealed class DeleteSubscriptionConsumer(
    TimeProvider timeProvider,
    ISubscribtionCommandRepository commandRepository,
    IPublishMessageBus messageBus,
    ILogger<DeleteSubscriptionConsumer> logger) : IConsumer<DeleteSubscriptionRequest>
{
    public async Task Consume(ConsumeContext<DeleteSubscriptionRequest> context)
    {
        var subscription = await commandRepository.GetSubscriptionWithBroker(context.Message.SubscriptionId, context.CancellationToken);
        if (subscription is null)
        {
            await context.RespondAsync<DeleteSubscriptionResponse>(BaseInternalResponse.Success());
            return;
        }

        var result = await commandRepository.DeleteSubscribtion(subscription.Id, context.CancellationToken);
        if (result.IsFailure)
        {
            logger.LogError("[SubscriptionId: {SubscriptionId}] Failed to compensate subscription creation.", subscription.Id);
            await context.RespondAsync<DeleteSubscriptionResponse>(BaseInternalResponse.Failure(result.Errors.First()));
            return;
        }

        await messageBus.Publish(new UnsubscribeNotifications { BrokerId = subscription.BrokerId, Topic = subscription.Topic }, context.CancellationToken);
        await messageBus.Publish(new DataSourceChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DataSourceId = subscription.BrokerId,
            OwnerId = subscription.Broker.OwnerId,
            Resource = DataSourceChangeResource.Subscriptions,
            Change = DataSourceChangeKind.Deleted,
            SubscriptionId = subscription.Id,
        }, context.CancellationToken);
        await context.RespondAsync<DeleteSubscriptionResponse>(BaseInternalResponse.Success());
    }
}
