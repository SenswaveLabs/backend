using MassTransit;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;
using Senswave.Integration.DataSource.BrokerConnection.Stop;

namespace Senswave.DataSources.Application.Brokers.Features.StopClient;

internal class StopClientHandler(  
    IRequestClient<ClientExistsRequest> clientExistsClient,
    IRequestClient<StopClientRequest> stopClientClient,
    ISessionRepository sessionRepository,
    IConnectionRepository connectionRepository)
    : ICommandHandler<StopClientCommand>
{
    public async Task<IResult> Handle(StopClientCommand request, CancellationToken cancellationToken)
    {
        var connectionAccess = await connectionRepository.HasConnectionAccess(request.BrokerId, request.UserId, cancellationToken);

        if (!connectionAccess)
            return Result.Failure([StartClientErrors.ConnectionNotFound]);

        var clientExists = await clientExistsClient.GetResponse<ClientExistsResponse>(ClientExists(request.BrokerId), cancellationToken);

        if (!clientExists.Message.ClientExists)
            return Result.Failure([StartClientErrors.ClientIsNotRunning]);

        var response = await stopClientClient.GetResponse<StopClientResponse>(StopClient(request.BrokerId), cancellationToken);

        if (response.Message.IsFailure)
            return Result.Failure([response.Message.Error]);

        await sessionRepository.FinishSession(response.Message.SessionId, cancellationToken);

        return Result.Success();
    }

    #region Messages

    public static ClientExistsRequest ClientExists(Guid brokerId) => new()
    {
        BrokerId = brokerId,
    };

    public static StopClientRequest StopClient(Guid brokerId) => new()
    {
        BrokerId = brokerId
    };

    #endregion
}

