using Senswave.DataSources.Domain.Brokers.ValueObjects;

namespace Senswave.DataSources.Domain.Brokers.Models;

public interface IBrokerConnection
{
    bool IsWorking { get; }

    Task Start(BrokerInfo info, BrokerCredentials credentials);
    Task Stop();

    Task<bool> Publish(Guid subscribtionId, string message);
    Task Subscribe(Guid subscribtionId, string topic);
    Task Unsubscribe(Guid subscribtionId);
}
