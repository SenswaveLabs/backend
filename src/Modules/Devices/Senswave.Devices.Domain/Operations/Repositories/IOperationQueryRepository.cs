using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IOperationQueryRepository
{
    Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken);

    Task<Result<OperationValue>> GetLastValue(Guid operationId, CancellationToken cancellationToken);

    Task<List<OperationValue>> GetLastValues(IReadOnlyCollection<Guid> operationIds, CancellationToken cancellationToken);

    Task<List<OperationValue>> GetValues(Guid operationId, int page, int size, CancellationToken cancellationToken);

    Task<int> CountValues(Guid operationId, CancellationToken cancellationToken);

    Task<List<Operation>> GetOperations(Guid deviceId, int page, int size, CancellationToken cancellationToken);

    Task<List<Operation>> GetOperationsByIds(ISet<Guid> operationIds, CancellationToken cancellationToken);

    Task<bool> AreOperationsInHome(Guid homeId, IReadOnlyCollection<Guid> operationIds, CancellationToken cancellationToken);

    Task<bool> OperationHasWidget(Guid operationId, CancellationToken cancellationToken);

    Task<Guid> GetDeviceIdByOperationId(Guid operationId, CancellationToken cancellationToken);

    Task<int> CountOperationsByDevice(Guid deviceId, CancellationToken cancellationToken);
}
