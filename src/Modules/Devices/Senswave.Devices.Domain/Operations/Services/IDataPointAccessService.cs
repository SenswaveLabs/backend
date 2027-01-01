namespace Senswave.Devices.Domain.Operations.Services;

public interface IDataPointAccessService
{
    Task<Result> CanDisplay(Guid userId, Guid dataPointId, Guid dataSourceId, CancellationToken cancellationToken);
}
