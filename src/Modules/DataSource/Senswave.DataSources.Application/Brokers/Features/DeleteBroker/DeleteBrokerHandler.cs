using Senswave.DataSources.Domain.Brokers.Repositories;
using MassTransit;
using Senswave.Integration.Homes.BrokerUsedInHome;
using Senswave.DataSources.Domain.Connection.Services;

namespace Senswave.DataSources.Application.Brokers.Features.DeleteBroker;

public class DeleteBrokerConnectionHandler(
    IBrokerRepository repository,
    IConnectionClientService brokerConnectionService,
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

        var exists = brokerConnectionService.ConnectionExists(request.BrokerId);

        if (exists)
            return Result.Failure([DeleteBrokerConnectionErrors.ConnectionExists]);

        await repository.RemoveBroker(broker, cancellationToken);

        logger.LogInformation("BrokerConnection with id = {} has been removed.", request.UserId);

        return Result.Success();
    }
}