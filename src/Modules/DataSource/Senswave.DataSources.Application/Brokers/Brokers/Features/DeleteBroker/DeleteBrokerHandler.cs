using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.Integration.DataSource.Events;
using Senswave.Integration.Devices.UnlinkDataPoints;
using Senswave.Integration.Homes.DetachDataSource;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBroker;

public class DeleteBrokerHandler(
    TimeProvider timeProvider,
    IClientProxy clientProxy,
    IBrokerCommandRepository repository,
    ISubscribtionQueryRepository subscribtionQueryRepository,
    IRequestClient<UnlinkDataPointsRequest> unlinkDataPointsClient,
    IRequestClient<DetachDataSourceRequest> detachDataSourceClient,
    IPublishMessageBus messageBus,
    ILogger<DeleteBrokerHandler> logger) : ICommandHandler<DeleteBrokerCommand>
{

    public async Task<Result> Handle(DeleteBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker == null)
        {
            logger.LogWarning("[BrokerId: {BrokerId}] Broker not found.", request.BrokerId);
            return Result.Failure(DeleteBrokerConnectionErrors.BrokerNotFound);
        }

        if (!await StopClientIfExists(broker.Id, cancellationToken))
        {
            logger.LogError("[BrokerId: {BrokerId}] Failed to stop the client of the broker.", broker.Id);
            return Result.Failure(DeleteBrokerConnectionErrors.FailedToStopClient);
        }

        var subscribtionIds = await subscribtionQueryRepository.GetSubscribtionIds(broker.Id, cancellationToken);

        var unlinkResponse = await unlinkDataPointsClient
            .GetResponse<UnlinkDataPointsResponse>(
                new UnlinkDataPointsRequest { DataPointIds = subscribtionIds },
                cancellationToken);

        if (unlinkResponse.Message.IsFailure)
        {
            logger.LogError("[BrokerId: {BrokerId}] Failed to unlink operations from the broker.", broker.Id);
            return Result.Failure(unlinkResponse.Message.Error);
        }

        var detachResponse = await detachDataSourceClient
            .GetResponse<DetachDataSourceResponse>(
                new DetachDataSourceRequest { DataSourceId = broker.Id },
                cancellationToken);

        if (detachResponse.Message.IsFailure)
        {
            logger.LogError("[BrokerId: {BrokerId}] Failed to detach the broker from its home.", broker.Id);
            return Result.Failure(detachResponse.Message.Error);
        }

        var removeResult = await repository.DeleteBroker(broker, cancellationToken);

        if (removeResult.IsFailure)
        {
            logger.LogError("[BrokerId: {BrokerId}] Failed to remove broker.", request.BrokerId);
            return Result.Failure(DeleteBrokerConnectionErrors.FailedToRemoveBroker);
        }

        logger.LogInformation("[BrokerId: {BrokerId}] Broker was removed.", request.BrokerId);
        await messageBus.Publish(new DataSourceChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DataSourceId = broker.Id,
            OwnerId = broker.OwnerId,
            Resource = DataSourceChangeResource.Topology,
            Change = DataSourceChangeKind.Deleted,
        }, cancellationToken);

        // A client can start while the broker is being deleted, and its owner could not stop it anymore.
        // The broker is already deleted, so nothing here may fail the request.
        try
        {
            if (!await StopClientIfExists(broker.Id, cancellationToken))
                logger.LogError("[BrokerId: {BrokerId}] Failed to stop the client of the removed broker.", broker.Id);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "[BrokerId: {BrokerId}] Failed to stop the client of the removed broker.", broker.Id);
        }

        return Result.Success();
    }

    private async Task<bool> StopClientIfExists(Guid brokerId, CancellationToken cancellationToken)
    {
        var clientExists = await clientProxy.ClientExists(brokerId, cancellationToken);

        if (clientExists.IsFailure)
            return true;

        var stopped = await clientProxy.Stop(brokerId, cancellationToken);

        return stopped.IsSuccess;
    }
}
