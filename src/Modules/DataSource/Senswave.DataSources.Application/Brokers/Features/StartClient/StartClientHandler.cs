using MassTransit;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Extensions;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;
using Senswave.Integration.DataSource.BrokerConnection.Start;

namespace Senswave.DataSources.Application.Brokers.Features.StartClient;


//TODO; Check what happens in we fail to start session (not existing broker)
internal sealed class StartClientHandler(
    IRequestClient<ClientExistsRequest> clientExistsClient,
    IRequestClient<StartClientRequest> startClientClient,
    IBrokerRepository brokerRepository,
    ISessionRepository sessionRepository)
    : ICommandHandler<StartClientCommand>
{
    public async Task<IResult> Handle(StartClientCommand request, CancellationToken cancellationToken)
    {
        var broker = await brokerRepository.GetBrokerWithSubscribtions(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
            return Result.Failure([StartClientErrors.BrokerNotFound]);

        var clientExists = await clientExistsClient.GetResponse<ClientExistsResponse>(new ClientExistsRequest() { BrokerId = broker.Id}, cancellationToken);

        if (clientExists.Message.ClientExists)
            return Result.Failure([StartClientErrors.ClientIsRunning]);

        foreach(var session in broker.Connection.Sessions)
        {
           session.Finished = true;
        }

        var newSession = new Session
        {
            Connection = broker.Connection,

            Finished = false,
            Logs = [],

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var rowsChanged = await sessionRepository.CreateSessionAndSave(newSession, cancellationToken);

        if (rowsChanged == 0)
            return Result.Failure([StartClientErrors.FailedToStartSession]);

        var result = await startClientClient.GetResponse<StartClientResponse>(StartClient(broker, newSession.Id, request.Username, request.Password), cancellationToken);

        if (result.Message.IsSuccess)
            return Result.Success();

        newSession.Finished = true;
        newSession.Connection.Status = Domain.Brokers.Enums.ConnectionStatus.FailedToStart;

        await sessionRepository.SessionFailedToStart(newSession, cancellationToken);

        return Result.Failure([StartClientErrors.FailedToStartSession, result.Message.Error]);
    }

    #region Messages

    public static StartClientRequest StartClient(Broker broker, Guid sessionId, string username, string password) => new()
    {
        BrokerId = broker.Id,
        SessionId = sessionId,

        Server = broker.BrokerInfo.Url,
        ClientName = broker.BrokerInfo.ClientName,
        Port = broker.BrokerInfo.Port,
        Protocol = broker.BrokerInfo.ProtocolVersion.FromProtocol(),
        UseTls = broker.BrokerInfo.UseTls,

        Subscribtions = broker.Subscribtions.Select(x => x.Topic).ToList(),

        Username = username,
        Password = password
    };

    #endregion
}
