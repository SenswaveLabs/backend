using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Logging;

namespace Senswave.DataSources.Infrastructure.Brokers.Clients.Features.ClientLogging;

public class ClientConnectedLogHandler(
    ISessionRepository repository,
    ILogger<ClientConnectedLogHandler> logger)
    : IConsumer<ConnectedLog>
{
    public async Task Consume(ConsumeContext<ConnectedLog> context)
    {
        await repository.AddSessionLog(context.Message.SessionId, CreateLog(), context.CancellationToken);

        logger.LogDebug("[BrokerId: {brokerId}] [SessionId: {sessionId}] Client connection stored.", context.Message.BrokerId, context.Message.SessionId);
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
