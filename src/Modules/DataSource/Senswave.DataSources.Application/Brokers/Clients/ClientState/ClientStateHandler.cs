using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;

namespace Senswave.DataSources.Application.Brokers.Clients.ClientState;

internal sealed class ClientStateHandler(
    ISessionQueryRepository repository,
    IClientProxy clientProxy,
    ILogger<ClientStateHandler> logger) : IQueryHandler<ClientStateQuery, ClientStateModel>
{
    public async Task<Result<ClientStateModel>> Handle(ClientStateQuery request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.UserId, request.BrokerId, cancellationToken);

        if (broker is null)
        {
            logger.LogWarning("[BrokerId: {BrokerId}] Broker not found.", request.BrokerId);
            return Result<ClientStateModel>.Failure(ClientStateErrors.BrokerNotFound);
        }

        var state = await clientProxy.ClientState(request.BrokerId, cancellationToken);

        if (state.IsFailure)
        {
            logger.LogError("[BrokerId: {BrokerId}] Failed to get client state.", request.BrokerId);
            return Result<ClientStateModel>.Failure(ClientStateErrors.FailedToGetStatus);
        }

        var response = new ClientStateModel
        {
            State = state.Data,
        };

        var latestSession = await repository.GetLatestSessionForBroker(request.BrokerId, request.UserId, cancellationToken);

        if (latestSession is not null && latestSession.Id != Guid.Empty)
            response.LatestSession = latestSession.Id;

        logger.LogInformation("[BrokerId: {BrokerId}] Client state retrieved successfully.", request.BrokerId);
        return Result<ClientStateModel>.Success(response);
    }
}
