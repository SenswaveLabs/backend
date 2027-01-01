namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IDataPointQueryRepository
{
    Task<Guid?> GetDeviceId(Guid dataPointId, CancellationToken cancellationToken);
}
