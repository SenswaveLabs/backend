using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IOperationCommandRepository
{
    Task<List<Operation>> GetOperationsByReference(Guid subscribtionReferenceId, CancellationToken cancellationToken);

    Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken);

    Task<bool> UpdateOperationsWithValue(List<Operation> operations, CancellationToken cancellationToken);

    Task<bool> UpdateOperationWithValue(Operation operation, OperationValue value, CancellationToken cancellationToken);

    Task<Result> CreateOperation(Guid deviceId, Operation operation, CancellationToken cancellationToken);

    Task<Result> DeleteOperation(Guid operationId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the operation with its widgets, removes the widgets from the dashboards and stops the tile and
    /// the presence from using the operation, in one transaction. The data reference is kept.
    /// </summary>
    Task<Result<DeletedOperationModel>> DeleteOperationWithDependents(Guid operationId, CancellationToken cancellationToken);

    /// <summary>
    /// Unlinks the operations that use the given subscriptions and deletes their data references.
    /// Returns the unlinked operations.
    /// </summary>
    Task<List<Operation>> UnlinkSubscriptions(IReadOnlyCollection<Guid> subscriptionIds, CancellationToken cancellationToken);

    Task<Device?> GetDevice(Guid deviceId, CancellationToken cancellationToken);

    Task<DataSourceDataReference?> GetDataSourceDataReference(Guid subscriptionId, CancellationToken cancellationToken);
}
