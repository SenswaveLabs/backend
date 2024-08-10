using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Logging;
using System.Text.Json.Nodes;

namespace Senswave.DataSources.Infrastructure.Brokers.Clients.Features.ClientLogging;

public class ClientDisconnectedLogHandler(
    ISessionRepository repository,
    ILogger<ClientDisconnectedLogHandler> logger)
    : IConsumer<DisconnectedLog>
{
    public async Task Consume(ConsumeContext<DisconnectedLog> context)
    {
        await repository.AddSessionLog(context.Message.SessionId, CreateLog(context.Message.Reason), context.CancellationToken);

        logger.LogDebug("[BrokerId: {brokerId}] [SessionId: {sessionId}] Client disconnection stored.", context.Message.BrokerId, context.Message.SessionId);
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

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };
    }

    #endregion
}
