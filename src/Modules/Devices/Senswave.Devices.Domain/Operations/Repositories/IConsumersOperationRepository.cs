
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IConsumersOperationRepository
{
    Task<List<Operation>> GetOperationsForSubscribtion(Guid subscribtionId, CancellationToken cancellationToken);
    Task SaveUpdatesOnOperations(List<Operation> operations, CancellationToken cancellationToken);
    Task<List<Operation>> GetOperationsToHome(Guid userId, Guid homeId, int pageNo, int size, CancellationToken cancellationToken);

    Task<Operation?> GetOperation(Guid userId, Guid operationId, CancellationToken cancellationToken);
}
