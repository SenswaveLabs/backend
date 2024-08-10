using Senswave.DataSources.Domain.Brokers.Brokers.Entities;

namespace Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

public interface IBrokerRepository
{
    Task<int> AddBrokerAndSave(Broker broker, CancellationToken cancellationToken);
    Task<bool> BrokerExistsForUser(Guid userId, string url, int port, CancellationToken cancellationToken);
    Task<Broker?> GetBroker(Guid brokerId, Guid userId, CancellationToken cancellationToken);
    Task<Broker?> GetBrokerWithSubscribtions(Guid brokerId, Guid userId, CancellationToken cancellationToken);
    Task<Broker?> GetBrokerWithSubscribtions(Guid brokerId, CancellationToken cancellationToken);
    Task<List<Broker>> GetBrokers(Guid userId, int skip, int size, CancellationToken cancellationToken);
    Task<bool> BrokerNameUsedByUser(string name, Guid userId, CancellationToken cancellationToken);
    Task<int> RemoveBroker(Broker broker, CancellationToken cancellationToken);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    Task<int> UpdateBrokerAndSave(Broker broker, CancellationToken cancellationToken);
    Task<bool> IsClientNameUsedForBroker(string clientName, string url, int port, CancellationToken cancellationToken);
}
