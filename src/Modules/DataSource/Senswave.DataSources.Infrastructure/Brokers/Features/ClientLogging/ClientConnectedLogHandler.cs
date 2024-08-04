using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Logging;

namespace Senswave.DataSources.Infrastructure.Brokers.Features.ClientLogging;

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
        Type = ClientEventType.Connected,

        Data = "{}",

        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };

    #endregion
}
