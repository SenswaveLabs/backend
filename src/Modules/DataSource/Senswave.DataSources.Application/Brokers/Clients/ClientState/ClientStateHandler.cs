using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;

namespace Senswave.DataSources.Application.Brokers.Clients.GetClientState;

internal sealed class ClientStateHandler(
    IBrokerRepository brokerRepository,
    ISessionRepository sessionRepository,
    IClientProxy clientProxy)
    : IQueryHandler<ClientStateQuery, ClientStateModel>
{
    public async Task<IResult<ClientStateModel>> Handle(ClientStateQuery request, CancellationToken cancellationToken)
    {
        var broker = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
            return Result<ClientStateModel>.Failure([ClientStateErrors.BrokerNotFound]);

        var state = await clientProxy.ClientState(request.BrokerId, cancellationToken);

        if (state.IsFailure)
            return Result<ClientStateModel>.Failure([ClientStateErrors.FailedToGetStatus]);

        var response = new ClientStateModel
        {
            State = state.Data,
        };

        var latestSession = await sessionRepository.GetLatestSessionForBroker(request.BrokerId, request.UserId, cancellationToken);

        if (latestSession is not null && latestSession.Id != Guid.Empty)
            response.LatestSession = latestSession.Id;

        return Result<ClientStateModel>.Success(response);
    }
}
