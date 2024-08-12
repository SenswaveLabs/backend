using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Extensions;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Start;

namespace Senswave.DataSources.Application.Brokers.Clients.StartClient;

internal sealed class StartClientHandler(
    IClientProxy clientProxy,
    IBrokerRepository brokerRepository,
    ISessionRepository sessionRepository)
    : ICommandHandler<StartClientCommand>
{
    public async Task<IResult> Handle(StartClientCommand request, CancellationToken cancellationToken)
    {
        var broker = await brokerRepository.GetBrokerWithSubscribtions(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
            return Result.Failure([StartClientErrors.BrokerNotFound]);

        var clientExists = await clientProxy.ClientExists(request.BrokerId, cancellationToken);

        if (clientExists.IsSuccess)
            return Result.Failure([StartClientErrors.ClientIsRunning]);

        foreach (var session in broker.Sessions)
        {
            session.Finished = true;
        }

        var newSession = new Session
        {
            Broker = broker,

            Finished = false,
            Logs = [],

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var rowsChanged = await sessionRepository.CreateSessionAndSave(newSession, cancellationToken);

        if (rowsChanged == 0)
            return Result.Failure([StartClientErrors.FailedToStartSession]);

        var result = await clientProxy.Start(broker, newSession.Id, request.Username, request.Password, cancellationToken);

        if (result.IsSuccess)
            return Result.Success();

        await sessionRepository.SessionFailedToStart(newSession, cancellationToken);

        return Result.Failure([StartClientErrors.FailedToStartSession]);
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
