using MassTransit;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;

namespace Senswave.DataSources.Application.Brokers.Clients.GetClientState;

internal sealed class GetClientStateHandler(
    IBrokerRepository brokerRepository,
    ISessionRepository sessionRepository,
    IRequestClient<ClientStateRequest> requestClient)
    : IQueryHandler<GetClientStateQuery, GetClientStateModel>
{
    public async Task<IResult<GetClientStateModel>> Handle(GetClientStateQuery request, CancellationToken cancellationToken)
    {
        var broker = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
            return Result<GetClientStateModel>.Failure([GetClientStateErrors.BrokerNotFound]);

        var state = await requestClient.GetResponse<ClientStateResponse>(new ClientStateRequest { BrokerId = request.BrokerId }, cancellationToken);

        if (state.Message.IsFailure)
            return Result<GetClientStateModel>.Failure([GetClientStateErrors.FailedToGetStatus]);

        var response = new GetClientStateModel
        {
            State = (ClientState)state.Message.ClientState,
        };

        var latestSession = await sessionRepository.GetLatestSessionForBroker(request.BrokerId, request.UserId, cancellationToken);

        if (latestSession is not null && latestSession.Id != Guid.Empty)
            response.LatestSession = latestSession.Id;

        return Result<GetClientStateModel>.Success(response);
    }
}
