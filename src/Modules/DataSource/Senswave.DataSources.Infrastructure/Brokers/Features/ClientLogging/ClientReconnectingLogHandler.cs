using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Logging;
using System.Text.Json.Nodes;

namespace Senswave.DataSources.Infrastructure.Brokers.Features.ClientLogging;

internal class ClientReconnectingLogHandler(
    ISessionRepository repository,
    ILogger<ClientReconnectingLogHandler> logger)
    : IConsumer<ReconnectingLog>
{
    public async Task Consume(ConsumeContext<ReconnectingLog> context)
    {
        await repository.AddSessionLog(context.Message.SessionId, CreateLog(context.Message.Reason), context.CancellationToken);

        logger.LogDebug("[BrokerId: {brokerId}] [SessionId: {sessionId}] Client reconnecting stored.", context.Message.BrokerId, context.Message.SessionId);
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
            Type = ClientEventType.Reconnecting,

            Data = jsonObject.ToJsonString(),

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };
    }

    #endregion
}