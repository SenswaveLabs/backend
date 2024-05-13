using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IOperationQueryRepository
{
    Task<Operation?> GetOperation(Guid userId, Guid operationId, CancellationToken cancellationToken);
    Task<List<Operation>> GetOperationsToHome(Guid userId, Guid homeId, int pageNo, int size, CancellationToken cancellationToken);
}