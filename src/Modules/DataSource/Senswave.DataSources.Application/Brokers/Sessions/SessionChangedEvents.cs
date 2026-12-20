using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.Integration.DataSource.Events;

namespace Senswave.DataSources.Application.Brokers.Sessions;

/// <summary>
/// Publishes <see cref="DataSourceSessionChangedEvent"/> for sessions that are already saved.
/// Call it only after the session repository has returned success.
/// </summary>
internal static class SessionChangedEvents
{
    public static async Task PublishSessionsChanged(
        this IPublishMessageBus messageBus,
        Broker broker,
        IEnumerable<Guid> sessionIds,
        DataSourceSessionChange change,
        CancellationToken cancellationToken)
    {
        foreach (var sessionId in sessionIds)
        {
            await messageBus.Publish(new DataSourceSessionChangedEvent
            {
                DataSourceId = broker.Id,
                OwnerId = broker.OwnerId,
                SessionId = sessionId,
                Change = change,
            }, cancellationToken);
        }
    }

    public static Task PublishSessionChanged(
        this IPublishMessageBus messageBus,
        Broker broker,
        Guid sessionId,
        DataSourceSessionChange change,
        CancellationToken cancellationToken) =>
        messageBus.PublishSessionsChanged(broker, [sessionId], change, cancellationToken);
}
