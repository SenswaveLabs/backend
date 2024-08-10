using MassTransit;
using Senswave.Integration.Homes.BrokerUsedInHome;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Brokers.DeleteBroker;

public class DeleteBrokerConnectionHandler(
    IBrokerRepository repository,
    IRequestClient<ClientExistsRequest> clientExistsClient,
    IRequestClient<BrokerUsageRequest> requestClient,
    ILogger<DeleteBrokerConnectionHandler> logger)
    : ICommandHandler<DeleteBrokerCommand>
{

    public async Task<IResult> Handle(DeleteBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker == null)
            return Result.Failure([DeleteBrokerConnectionErrors.BrokerNotFound]);

        var isUsed = await requestClient.GetResponse<BrokerUsageResponse>(new BrokerUsageRequest { BrokerId = request.BrokerId }, cancellationToken);

        if (isUsed.Message.UsedInHomes > 0)
            return Result.Failure([DeleteBrokerConnectionErrors.BrokerIsUsed]);

        var exists = await clientExistsClient.GetResponse<ClientExistsResponse>(new ClientExistsRequest { BrokerId = request.BrokerId }, cancellationToken);

        if (exists.Message.ClientExists)
            return Result.Failure([DeleteBrokerConnectionErrors.ClientExists]);

        await repository.RemoveBroker(broker, cancellationToken);

        logger.LogInformation("BrokerConnection with id = {} has been removed.", request.UserId);

        return Result.Success();
    }
}