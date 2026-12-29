using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Enums;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;
using Senswave.DataSources.Infrastructure.Diagnostics;
using Senswave.Integration.DataSource.BrokerConnection.Logging;
using System.Text.Json.Nodes;

namespace Senswave.DataSources.Infrastructure.Brokers.Clients.Features.ClientLogging;

public class MessageIgnoredLogHandler(
    ISessionCommandRepository repository,
    DataSourcesMetrics metrics,
    ILogger<MessageIgnoredLogHandler> logger) : IConsumer<MessageIgnoredLog>
{
    public async Task Consume(ConsumeContext<MessageIgnoredLog> context)
    {
        metrics.RecordMessageRateLimited();

        var result = await repository.CreateSessionLog(context.Message.SessionId, CreateLog(context.Message.Topic), context.CancellationToken);

        if (result)
        {
            logger.LogInformation("[BrokerId: {BrokerId}] [SessionId: {SessionId}] Stored information about ignoring received message.",
                context.Message.BrokerId,
                context.Message.SessionId);
        }
        else
        {
            logger.LogError("[BrokerId: {BrokerId}] [SessionId: {SessionId}] Failed to store information about ignoring received message.",
                context.Message.BrokerId,
                context.Message.SessionId);
        }
    }

    #region Privates

    private static Log CreateLog(string topic)
    {
        var jsonObject = new JsonObject()
        {
            ["Topic"] = topic
        };

        return new()
        {
            Type = SessionEventType.MessageIgnored,

            Data = jsonObject.ToJsonString(),
        };
    }

    #endregion
}
