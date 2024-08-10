using MassTransit;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;
using Senswave.Integration.DataSource.BrokerConnection.Stop;

namespace Senswave.DataSources.Application.Brokers.Clients.StopClient;

internal class StopClientHandler(
    IRequestClient<ClientExistsRequest> clientExistsClient,
    IRequestClient<StopClientRequest> stopClientClient,
    ISessionRepository sessionRepository,
    IBrokerRepository brokerRepository)
    : ICommandHandler<StopClientCommand>
{
    public async Task<IResult> Handle(StopClientCommand request, CancellationToken cancellationToken)
    {
        var broker = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
            return Result.Failure([StartClientErrors.BrokerNotFound]);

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

