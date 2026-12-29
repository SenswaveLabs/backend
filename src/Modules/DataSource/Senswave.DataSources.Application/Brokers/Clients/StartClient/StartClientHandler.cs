using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Extensions;
using Senswave.DataSources.Domain.Brokers.Clients.Proxy;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.DataSources.Domain.Brokers.Sessions.Services;
using Senswave.Integration.DataSource.BrokerConnection.Start;
using Senswave.Integration.DataTransfer.DataSourceState;

namespace Senswave.DataSources.Application.Brokers.Clients.StartClient;

internal sealed class StartClientHandler(
    TimeProvider timeProvider,
    IClientProxy clientProxy,
    ISessionQueryRepository queryRepository,
    ISessionCommandRepository sessionRepository,
    ISessionEventsPublisher sessionEvents,
    IPublishMessageBus messageBus,
    ILogger<StartClientHandler> logger) : ICommandHandler<StartClientCommand>
{
    public async Task<Result> Handle(StartClientCommand request, CancellationToken cancellationToken)
    {
        var broker = await queryRepository.GetBroker(request.UserId, request.BrokerId, cancellationToken);

        if (broker is null)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Broker not found.", request.UserId, request.BrokerId);
            return Result.Failure(StartClientErrors.BrokerNotFound);
        }

        var clientExists = await clientProxy.ClientExists(request.BrokerId, cancellationToken);

        if (clientExists.IsSuccess)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Client is already running.", request.UserId, request.BrokerId);
            return Result.Failure(StartClientErrors.ClientIsRunning);
        }

        var endOldSessions = await sessionRepository.FinishSessions(request.BrokerId, cancellationToken);

        if (!endOldSessions)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Failed to finish old sessions.", request.UserId, request.BrokerId);
            return Result.Failure(StartClientErrors.FailedToEndOldSessions);
        }

        await sessionEvents.PublishFinished(broker, endOldSessions.Data, cancellationToken);

        var newSession = new Session
        {
            BrokerId = request.BrokerId,

            Finished = false,
            Logs = [],
        };

        var createSessionResult = await sessionRepository.CreateSession(newSession, cancellationToken);

        if (!createSessionResult)
        {
            logger.LogError("[UserId: {UserId}] [BrokerId: {BrokerId}] Failed to create new session.", request.UserId, request.BrokerId);
            return Result.Failure(StartClientErrors.FailedToStartSession);
        }

        await sessionEvents.PublishCreated(broker, newSession.Id, cancellationToken);

        var result = await clientProxy.Start(broker, newSession.Id, request.Username, request.Password, cancellationToken);

        if (result.IsSuccess)
        {
            logger.LogInformation("[UserId: {UserId}] [BrokerId: {BrokerId}] Client started successfully.", request.UserId, request.BrokerId);
            return Result.Success();
        }

        var finishSessionResult = await sessionRepository.FinishSession(newSession, cancellationToken);

        if (finishSessionResult)
            await sessionEvents.PublishFinished(broker, [newSession.Id], cancellationToken);

        await messageBus.Publish(new DataSourceStateEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DataSourceId = broker.Id,
            OwnerId = broker.OwnerId,
            State = "NotStarted",
        }, cancellationToken);
        logger.LogError("[UserId: {UserId}] [BrokerId: {BrokerId}] Failed to start client.", request.UserId, request.BrokerId);

        return Result.Failure(StartClientErrors.FailedToStartSession);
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
