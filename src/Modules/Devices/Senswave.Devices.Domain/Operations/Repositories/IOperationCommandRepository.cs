using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IOperationCommandRepository
{
    Task<List<Operation>> GetOperationsByDataPoint(Guid dataPointId, CancellationToken cancellationToken);

    Task<Operation?> GetOperation(Guid operationId, CancellationToken cancellationToken);

    Task<List<Operation>> GetOperationsWithWidgets(IReadOnlyCollection<Guid> operationIds, CancellationToken cancellationToken);

    Task<Result> SaveValues(IReadOnlyCollection<OperationValue> values, CancellationToken cancellationToken);

    Task<Result> CreateOperation(Guid deviceId, Operation operation, CancellationToken cancellationToken);

    Task<Result> UpdateOperation(Operation operation, Guid? dataPointId, CancellationToken cancellationToken);

    Task<Result> DeleteOperation(Guid operationId, CancellationToken cancellationToken);

    Task<Device?> GetDevice(Guid deviceId, CancellationToken cancellationToken);

    Task<DataPoint?> GetDataPoint(Guid dataPointId, CancellationToken cancellationToken);
}
