using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Services;
using Senswave.Integration.DataSource.Events;

namespace Senswave.DataSources.Infrastructure.Brokers.Sessions.Services;

internal sealed class SessionEventsPublisher(IPublishMessageBus messageBus, TimeProvider timeProvider) : ISessionEventsPublisher
{
    public Task PublishCreated(Broker broker, Guid sessionId, CancellationToken cancellationToken) =>
        Publish(broker, [sessionId], DataSourceSessionChange.Created, cancellationToken);

    public Task PublishFinished(Broker broker, IEnumerable<Guid> sessionIds, CancellationToken cancellationToken) =>
        Publish(broker, sessionIds, DataSourceSessionChange.Finished, cancellationToken);

    private async Task Publish(
        Broker broker,
        IEnumerable<Guid> sessionIds,
        DataSourceSessionChange change,
        CancellationToken cancellationToken)
    {
        foreach (var sessionId in sessionIds)
        {
            await messageBus.Publish(new DataSourceSessionChangedEvent
            {
                OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
                DataSourceId = broker.Id,
                OwnerId = broker.OwnerId,
                SessionId = sessionId,
                Change = change,
            }, cancellationToken);
        }
    }
}
