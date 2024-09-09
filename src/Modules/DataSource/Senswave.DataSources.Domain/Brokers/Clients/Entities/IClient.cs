using Senswave.Abstractions.Resulting;

namespace Senswave.DataSources.Domain.Brokers.Clients.Entities;

public interface IClient : IDisposable
{
    Guid BrokerId { get; }
    Guid SessionId { get; }

    bool IsConnected { get; }

    bool Remove { get; }
    DateTime DisconnectedAtUtc { get; }

    Task<IResult> Start(string username, string password, CancellationToken cancellation = default);
    Task<IResult> Stop(CancellationToken cancellation = default);
    Task<IResult> Restart(CancellationToken cancellation = default);

    Task<IResult> Unsubscribe(string topic, CancellationToken cancellation = default);
    Task<IResult> Subscribe(string topic, CancellationToken cancellation = default);
    Task<IResult> Publish(string topic, string payload, CancellationToken cancellation = default);
}
