using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Features.DeleteBroker;

public class DeleteBrokerConnectionHandler(
    IBrokerRepository repository,
    IBrokerConnectionService brokerConnectionService,
    ILogger<DeleteBrokerConnectionHandler> logger)
    : ICommandHandler<DeleteBrokerCommand>
{

    public async Task<IResult> Handle(DeleteBrokerCommand request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker == null)
            return Result.Failure([DeleteBrokerConnectionErrors.BrokerNotFound]);

        await repository.RemoveBroker(broker, cancellationToken);

        await brokerConnectionService.RemoveConnection(broker.Id);

        logger.LogInformation("BrokerConnection with id = {} has been removed.", request.UserId);

        return Result.Success();
    }
}