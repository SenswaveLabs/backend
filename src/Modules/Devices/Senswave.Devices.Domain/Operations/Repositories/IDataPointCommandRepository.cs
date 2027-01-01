using Senswave.Devices.Domain.Operations.Models;

namespace Senswave.Devices.Domain.Operations.Repositories;

public interface IDataPointCommandRepository
{
    Task<Result<List<UnlinkedOperation>>> Unlink(IReadOnlyCollection<Guid> dataPointIds, CancellationToken cancellationToken);
}
