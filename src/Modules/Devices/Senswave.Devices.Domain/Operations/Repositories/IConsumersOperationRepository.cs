
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IConsumersOperationRepository
{
    Task SaveUpdatesOnOperations(List<Operation> operations, CancellationToken cancellationToken);

    Task<List<Operation>> GetOperationsBySubscribtionWithDevice(Guid subscribtionId, CancellationToken cancellationToken);
    Task<List<Operation>> GetOperationsByDevice(Guid userId, Guid deviceId, int pageNo, int size, CancellationToken cancellationToken);
    Task<Operation?> GetOperation(Guid userId, Guid operationId, CancellationToken cancellationToken);
}
