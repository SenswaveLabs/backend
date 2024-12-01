using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Clients.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Logging;
using Senswave.Integration.DataTransfer.DataSourceState;

namespace Senswave.DataSources.Infrastructure.Brokers.Clients.Features.ClientLogging;

public class ClientConnectedLogHandler(
    IPublishMessageBus bus,
    ISessionRepository repository,
    ILogger<ClientConnectedLogHandler> logger)
    : IConsumer<ConnectedLog>
{
    public async Task Consume(ConsumeContext<ConnectedLog> context)
    {
        await repository.AddSessionLog(context.Message.SessionId, CreateLog(), context.CancellationToken);

        logger.LogDebug("[BrokerId: {brokerId}] [SessionId: {sessionId}] Client connection stored.", context.Message.BrokerId, context.Message.SessionId);

        var internalEvent = new DataSourceStateEvent
        {
            State = ClientState.Working.ToString()
        };

        await bus.Publish(internalEvent, context.CancellationToken);
    }

    #region Privates

    private static Log CreateLog() => new()
    {
        Type = SessionEventType.Connected,

        Data = "{}",

        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };

    #endregion
}
