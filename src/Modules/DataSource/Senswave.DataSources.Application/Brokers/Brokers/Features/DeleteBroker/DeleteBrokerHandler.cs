using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Application.Brokers.Brokers.Features.UpdateBroker;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.Integration.DataSource.Events;
using Senswave.Integration.Homes.BrokerUsedInHome;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBroker;

public class DeleteBrokerHandler(
    TimeProvider timeProvider,
    IClientProxy clienProxy,
    IBrokerCommandRepository repository,
    IRequestClient<BrokerUsageRequest> requestClient,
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

        // It is fine as long as one user can remove home and remove broker
        // else proper distributed transaction has to occurhere.
        var isUsed = await requestClient.GetResponse<BrokerUsageResponse>(new BrokerUsageRequest { BrokerId = request.BrokerId }, cancellationToken);

        if (isUsed.Message.UsedInHomes > 0)
        {
            logger.LogWarning("[BrokerId: {BrokerId}] [Count: {Count}] Broker is used in homes.", request.BrokerId, isUsed.Message.UsedInHomes);
            return Result.Failure(DeleteBrokerConnectionErrors.BrokerIsUsed);
        }

        var exists = await clienProxy.ClientExists(request.BrokerId, cancellationToken);

        if (exists.IsSuccess)
        {
            logger.LogWarning("[BrokerId: {BrokerId}] Broker has an active client.", request.BrokerId);
            return Result<Broker>.Failure(UpdateBrokerErrors.ClientExists);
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

        return Result.Success();
    }
}
