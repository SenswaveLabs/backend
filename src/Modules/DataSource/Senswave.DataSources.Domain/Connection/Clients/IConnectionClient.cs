using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.ValueObjects;

namespace Senswave.DataSources.Domain.Connection.Clients;

public interface IConnectionClient
{
    Guid Id { get; }
    bool IsWorking { get; }
    DateTime StoppedWorkingUtc { get; }

    Task Start(BrokerInfo info, string username, string password, IList<Subscribtion> subscribtions);
    Task Stop();

    Task<bool> Publish(Guid subscribtionId, string message);
    Task Subscribe(Guid subscribtionId, string topic);
    Task Unsubscribe(Guid subscribtionId);
}
