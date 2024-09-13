using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IOperationCommandRepository
{
    Task CreateAndSaveOperation(Operation operation, CancellationToken cancellationToken);

    Task UpdateAndSaveOperation(Operation operation, CancellationToken cancellationToken);

    Task UpdateAndSaveOperation(Operation operation, OperationValue operationValue, CancellationToken cancellationToken);

    Task RemoveOperation(Operation operation, CancellationToken cancellationToken);
}