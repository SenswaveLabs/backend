namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IDataPointCommandRepository
{
    Task<Result> CreateDataPoint(Guid dataPointId, CancellationToken cancellationToken);
}
