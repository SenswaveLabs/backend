using Senswave.Abstractions.Resulting;

namespace Senswave.DataSources.BrokerConnection.Features.Cleanup;

public interface ICleanupService
{
    IResult RemoveUnusedClients(CancellationToken cancellationToken);
}
