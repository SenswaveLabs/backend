namespace Senswave.DataSources.Domain.Brokers.Repositories;

public interface ISubscribtionRepository
{
    Task<bool> AddSubscribtion(Guid controlId, Guid brokerId, string topic);
    Task<bool> AddEventToSubscribtion(Guid controlId, string payload);
    Task<bool> RemoveSubscribtion(Guid controlId);
}
