using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IOperationCommandRepository
{
    Task<List<Operation>> GetOperationsByReference(Guid subscribtionReferenceId, CancellationToken cancellationToken);
    Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken);
    Task<bool> UpdateOperations(List<Operation> operations, CancellationToken cancellationToken);
    Task<bool> UpdateOperationWithValue(Operation operation, string value, CancellationToken cancellationToken);

    Task CreateAndSaveOperation(Operation operation, CancellationToken cancellationToken);

    Task UpdateAndSaveOperation(Operation operation, CancellationToken cancellationToken);

    Task UpdateAndSaveOperation(Operation operation, OperationValue operationValue, CancellationToken cancellationToken);

    Task RemoveOperation(Operation operation, CancellationToken cancellationToken);
}