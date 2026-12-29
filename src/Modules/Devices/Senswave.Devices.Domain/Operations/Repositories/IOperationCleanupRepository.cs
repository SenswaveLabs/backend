namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IOperationCleanupRepository
{
    Task<List<Guid>> GetOperationIds(CancellationToken cancellationToken);

    Task<int> RemoveValuesOverLimit(Guid operationId, int maxValues, CancellationToken cancellationToken);

    /// <summary>
    /// Removes the values older than <paramref name="olderThanUtc"/>, but always keeps the newest <paramref name="minValues"/>.
    /// </summary>
    Task<int> RemoveOldValues(Guid operationId, DateTime olderThanUtc, int minValues, CancellationToken cancellationToken);
}
