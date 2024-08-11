using MassTransit;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;

namespace Senswave.DataSources.Application.Brokers.Clients.GetClientState;

internal sealed class ClientStateHandler(
    IBrokerRepository brokerRepository,
    ISessionRepository sessionRepository,
    IRequestClient<ClientStateRequest> requestClient)
    : IQueryHandler<ClientStateQuery, ClientStateModel>
{
    public async Task<IResult<ClientStateModel>> Handle(ClientStateQuery request, CancellationToken cancellationToken)
    {
        var broker = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
            return Result<ClientStateModel>.Failure([ClientStateErrors.BrokerNotFound]);

        var state = await requestClient.GetResponse<ClientStateResponse>(new ClientStateRequest { BrokerId = request.BrokerId }, cancellationToken);

        if (state.Message.IsFailure)
            return Result<ClientStateModel>.Failure([ClientStateErrors.FailedToGetStatus]);

        var response = new ClientStateModel
        {
            State = (ClientState)state.Message.ClientState,
        };

        var latestSession = await sessionRepository.GetLatestSessionForBroker(request.BrokerId, request.UserId, cancellationToken);

        if (latestSession is not null && latestSession.Id != Guid.Empty)
            response.LatestSession = latestSession.Id;

        return Result<ClientStateModel>.Success(response);
    }
}
