using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.Integration.DataSource.Events;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBrokerV2;

/// <summary>
/// Deletes a broker even when a home uses it or its client runs. The client is stopped first,
/// then the broker is deleted with its subscriptions, then other modules clean up after the events.
/// </summary>
internal sealed class DeleteBrokerV2Handler(
    IClientProxy clientProxy,
    IBrokerCommandRepository brokerRepository,
    ISubscribtionQueryRepository subscriptionRepository,
    IPublishMessageBus messageBus,
    ILogger<DeleteBrokerV2Handler> logger) : ICommandHandler<DeleteBrokerV2Command>
{
    public async Task<Result> Handle(DeleteBrokerV2Command request, CancellationToken cancellationToken)
    {
        var broker = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
        {
            logger.LogWarning("[User: {userId}] [Broker: {brokerId}] Broker not found.", request.UserId, request.BrokerId);
            return Result.Failure(DeleteBrokerV2Errors.BrokerNotFound);
        }

        await ForceStopClient(request, cancellationToken);

        var subscriptionIds = await subscriptionRepository.GetSubscriptionIds(request.BrokerId, cancellationToken);

        // Subscriptions and sessions are deleted by the database cascade.
        var removeResult = await brokerRepository.DeleteBroker(broker, cancellationToken);

        if (removeResult.IsFailure)
        {
            logger.LogError("[User: {userId}] [Broker: {brokerId}] Failed to remove broker.", request.UserId, request.BrokerId);
            return Result.Failure(DeleteBrokerV2Errors.FailedToRemoveBroker);
        }

        logger.LogInformation("[User: {userId}] [Broker: {brokerId}] Broker was removed with {count} subscriptions.",
            request.UserId, request.BrokerId, subscriptionIds.Count);

        await messageBus.Publish(new SubscriptionsDeletedEvent
        {
            SubscriptionIds = subscriptionIds
        }, cancellationToken);

        await messageBus.Publish(new DataSourceChangedEvent
        {
            DataSourceId = broker.Id,
            OwnerId = broker.OwnerId,
            Resource = DataSourceChangeResource.Topology,
            Change = DataSourceChangeKind.Deleted,
        }, cancellationToken);

        await messageBus.Publish(new DataSourceDeletedEvent
        {
            BrokerId = broker.Id,
            OwnerId = broker.OwnerId
        }, cancellationToken);

        return Result.Success();
    }

    /// <summary>
    /// A client that cannot be stopped does not block the delete. The broker connection stops it
    /// again when it receives <see cref="DataSourceDeletedEvent"/>.
    /// </summary>
    private async Task ForceStopClient(DeleteBrokerV2Command request, CancellationToken cancellationToken)
    {
        try
        {
            var exists = await clientProxy.ClientExists(request.BrokerId, cancellationToken);

            if (exists.IsFailure)
                return;

            var stopped = await clientProxy.Stop(request.BrokerId, cancellationToken);

            if (stopped.IsFailure)
            {
                logger.LogWarning("[User: {userId}] [Broker: {brokerId}] Failed to stop client before delete.",
                    request.UserId, request.BrokerId);
                return;
            }

            logger.LogInformation("[User: {userId}] [Broker: {brokerId}] Client stopped before delete.",
                request.UserId, request.BrokerId);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "[User: {userId}] [Broker: {brokerId}] Failed to stop client before delete.",
                request.UserId, request.BrokerId);
        }
    }
}
