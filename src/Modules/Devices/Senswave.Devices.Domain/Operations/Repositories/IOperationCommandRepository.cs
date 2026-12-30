using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IOperationCommandRepository
{
    Task<List<Operation>> GetOperationsByDataPoint(Guid dataPointId, CancellationToken cancellationToken);

    Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken);

    Task<Result> SaveValues(IReadOnlyCollection<OperationValue> values, CancellationToken cancellationToken);

    Task<Result> CreateOperation(Guid deviceId, Operation operation, CancellationToken cancellationToken);

    /// <summary>
    /// Saves the operation. When <paramref name="dataPointId"/> is set, links the operation to that
    /// data point, creating the row when it does not exist yet. The previous data point is kept.
    /// </summary>
    Task<Result> UpdateOperation(Operation operation, Guid? dataPointId, CancellationToken cancellationToken);

    Task<Result> DeleteOperation(Guid operationId, CancellationToken cancellationToken);

    Task<Device?> GetDevice(Guid deviceId, CancellationToken cancellationToken);

    Task<DataPoint?> GetDataPoint(Guid dataPointId, CancellationToken cancellationToken);
}
