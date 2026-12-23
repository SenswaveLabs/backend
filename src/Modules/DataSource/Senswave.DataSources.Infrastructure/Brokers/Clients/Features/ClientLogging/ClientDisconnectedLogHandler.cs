using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.DataSources.Infrastructure.Diagnostics;
using Senswave.Integration.DataSource.BrokerConnection.Logging;
using Senswave.Integration.DataTransfer.DataSourceState;
using System.Text.Json.Nodes;

namespace Senswave.DataSources.Infrastructure.Brokers.Clients.Features.ClientLogging;

public class ClientDisconnectedLogHandler(
    TimeProvider timeProvider,
    IPublishMessageBus bus,
    ISessionCommandRepository repository,
    IBrokerQueryRepository brokerQueryRepository,
    DataSourcesMetrics metrics,
    ILogger<ClientDisconnectedLogHandler> logger) : IConsumer<DisconnectedLog>
{
    public async Task Consume(ConsumeContext<DisconnectedLog> context)
    {
        metrics.RecordDisconnection(context.Message.Reason);

        var result = await repository.CreateSessionLog(context.Message.SessionId, CreateLog(context.Message.Reason), context.CancellationToken);

        if (result.IsSuccess)
        {
            logger.LogInformation("[BrokerId: {brokerId}] [SessionId: {sessionId}] Client disconnection stored.", context.Message.BrokerId, context.Message.SessionId);
        }
        else
        {
            logger.LogError("[BrokerId: {brokerId}] [SessionId: {sessionId}] Failed to store client disconnection log.",
                context.Message.BrokerId,
                context.Message.SessionId);
        }

        var broker = await brokerQueryRepository.GetBroker(context.Message.BrokerId, context.CancellationToken);
        var internalEvent = new DataSourceStateEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DataSourceId = context.Message.BrokerId,
            OwnerId = broker?.OwnerId ?? Guid.Empty,
            State = ClientState.Stopped.ToString()
        };

        await bus.Publish(internalEvent, context.CancellationToken);
    }

    #region Privates

    private static Log CreateLog(string reason)
    {
        var jsonObject = new JsonObject()
        {
            ["Reason"] = reason
        };

        return new()
        {
            Type = SessionEventType.Disconnected,

            Data = jsonObject.ToJsonString(),
        };
    }

    #endregion
}
