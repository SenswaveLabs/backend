using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;
using Senswave.Integration.DataSource.Events;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteSubscribtionV2;

/// <summary>
/// Deletes a subscription even when operations use it. Devices unlinks them after <see cref="SubscriptionsDeletedEvent"/>.
/// </summary>
internal sealed class DeleteSubscribtionV2Handler(
    IPublishMessageBus messageBus,
    ISubscribtionCommandRepository commandRepository,
    ISubscribtionQueryRepository queryRepository,
    ILogger<DeleteSubscribtionV2Handler> logger) : ICommandHandler<DeleteSubscribtionV2Command>
{
    public async Task<Result> Handle(DeleteSubscribtionV2Command request, CancellationToken cancellationToken)
    {
        var brokerExists = await queryRepository
            .BrokerExistsForOwner(request.BrokerId, request.UserId, cancellationToken);

        if (!brokerExists)
        {
            logger.LogWarning("[User: {userId}] [Broker: {brokerId}] Broker not found for subscription deletion.",
                request.UserId, request.BrokerId);

            return Result.Failure(DeleteSubscribtionV2Errors.BrokerNotFound);
        }

        var subscription = await queryRepository
            .GetSubscription(request.SubscriptionId, cancellationToken);

        if (subscription is null || subscription.BrokerId != request.BrokerId)
        {
            logger.LogWarning("[Broker: {brokerId}] [Subscription: {subscriptionId}] Subscription not found.",
                request.BrokerId, request.SubscriptionId);

            return Result.Failure(DeleteSubscribtionV2Errors.SubscribtionNotFound);
        }

        var deleteResult = await commandRepository.DeleteSubscribtion(request.SubscriptionId, cancellationToken);

        if (deleteResult.IsFailure)
        {
            logger.LogError("[Broker: {brokerId}] [Subscription: {subscriptionId}] Failed to delete subscription.",
                request.BrokerId, request.SubscriptionId);

            return Result.Failure(DeleteSubscribtionV2Errors.FailedToDeleteSubscribtion);
        }

        await messageBus.Publish(new UnsubscribeNotifications
        {
            BrokerId = request.BrokerId,
            Topic = subscription.Topic
        }, cancellationToken);

        await messageBus.Publish(new SubscriptionsDeletedEvent
        {
            SubscriptionIds = [request.SubscriptionId]
        }, cancellationToken);

        await messageBus.Publish(new DataSourceChangedEvent
        {
            DataSourceId = request.BrokerId,
            OwnerId = request.UserId,
            Resource = DataSourceChangeResource.Subscriptions,
            Change = DataSourceChangeKind.Deleted,
            SubscriptionId = request.SubscriptionId,
        }, cancellationToken);

        logger.LogInformation("[Broker: {brokerId}] [Subscription: {subscriptionId}] Subscription deleted for topic: {topic}.",
            request.BrokerId, request.SubscriptionId, subscription.Topic);

        return Result.Success();
    }
}
