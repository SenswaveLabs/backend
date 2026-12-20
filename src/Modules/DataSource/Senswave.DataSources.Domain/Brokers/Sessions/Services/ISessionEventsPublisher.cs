using Senswave.DataSources.Domain.Brokers.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Sessions.Services;

/// <summary>
/// Announces changes to the sessions of a broker. Call it only after the session repository has
/// saved the change and returned success.
/// </summary>
public interface ISessionEventsPublisher
{
    Task PublishCreated(Broker broker, Guid sessionId, CancellationToken cancellationToken);

    Task PublishFinished(Broker broker, IEnumerable<Guid> sessionIds, CancellationToken cancellationToken);
}
