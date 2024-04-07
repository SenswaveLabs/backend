namespace Senswave.DataFlow.Domain.Repositories.Subscribtions;

internal interface ISubscribtionRepository
{
    Task<bool> AddSubscribtion(Guid controlId, Guid brokerId);
    Task<bool> AddEventToSubscribtion(Guid controlId, string payload);
    Task<bool> RemoveSubscribtion(Guid controlId);
}
