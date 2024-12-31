using MassTransit;
using Senswave.Integration.Homes.BrokerUsedInHome;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.DataSources.Application.Brokers.Brokers.Features.UpdateBroker;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBroker;

public class DeleteBrokerConnectionHandler(
    IClientProxy clienProxy,
    IBrokerCommandRepository repository,
    IRequestClient<BrokerUsageRequest> requestClient,
    ILogger<DeleteBrokerConnectionHandler> logger) : ICommandHandler<DeleteBrokerCommand>
{

    public async Task<Result> Handle(DeleteBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker == null)
            return Result.Failure(DeleteBrokerConnectionErrors.BrokerNotFound);

        var isUsed = await requestClient.GetResponse<BrokerUsageResponse>(new BrokerUsageRequest { BrokerId = request.BrokerId }, cancellationToken);

        if (isUsed.Message.UsedInHomes > 0)
            return Result.Failure(DeleteBrokerConnectionErrors.BrokerIsUsed);

        var exists = await clienProxy.ClientExists(request.BrokerId, cancellationToken);

        if (exists.IsSuccess)
            return Result<Broker>.Failure([UpdateBrokerErrors.ClientExists]);

        var removeResult = await repository.DeleteBroker(broker, cancellationToken);

        if (removeResult.IsFailure)
            return Result.Failure(DeleteBrokerConnectionErrors.FailedToRemoveBroker);

        logger.LogInformation("BrokerConnection with id = {} has been removed.", request.UserId);

        return Result.Success();
    }
}