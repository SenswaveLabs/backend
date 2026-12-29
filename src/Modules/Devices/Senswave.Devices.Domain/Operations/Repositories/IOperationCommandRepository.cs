using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IOperationCommandRepository
{
    Task<List<Operation>> GetOperationsByReference(Guid subscribtionReferenceId, CancellationToken cancellationToken);

    Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken);

    Task<Result> SaveValues(IReadOnlyCollection<OperationValue> values, CancellationToken cancellationToken);

    Task<Result> CreateOperation(Guid deviceId, Operation operation, CancellationToken cancellationToken);

    /// <summary>
    /// Saves the operation. When <paramref name="subscriptionId"/> is set, links the operation to the
    /// data reference of that subscription, creating the reference when it does not exist yet.
    /// The previous data reference is kept.
    /// </summary>
    Task<Result> UpdateOperation(Operation operation, Guid? subscriptionId, CancellationToken cancellationToken);

    Task<Result> DeleteOperation(Guid operationId, CancellationToken cancellationToken);

    Task<Device?> GetDevice(Guid deviceId, CancellationToken cancellationToken);

    Task<DataSourceDataReference?> GetDataSourceDataReference(Guid subscriptionId, CancellationToken cancellationToken);
}
