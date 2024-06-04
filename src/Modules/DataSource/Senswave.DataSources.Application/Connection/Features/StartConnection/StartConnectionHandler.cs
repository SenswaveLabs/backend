using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Connection.Services;

namespace Senswave.DataSources.Application.Connection.Features.StartConnection;

internal sealed class StartConnectionHandler(
    IConnectionClientService brokerConnectionService,
    IBrokerRepository brokerRepository)
    : ICommandHandler<StartConnectionCommand>
{
    public async Task<IResult> Handle(StartConnectionCommand request, CancellationToken cancellationToken)
    {
        var broker = await brokerRepository.GetBrokerWithSubscribtions(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
            return Result.Failure([StartConnectionErrors.ConnectionNotFound]);

        var exists = brokerConnectionService.ConnectionExists(broker.Id);

        if (exists)
        {
            var connectionResult = await brokerConnectionService.StopAndRemoveConnection(broker.Id);

            if(connectionResult.IsFailure)
                return Result.Failure([StartConnectionErrors.FailedToStopConnection]);
        }

        var startConnection = await brokerConnectionService
            .AddAndStartConnection(broker.Id, broker.BrokerInfo, request.Username, request.Password, broker.Subscribtions);

        return startConnection;
    }
}
