
namespace Senswave.DataSources.Domain.Connection.Repositories;

public interface IConnectionRepository
{
    Task<bool> UserHasAccessToConnection(Guid brokerId, Guid userId, CancellationToken cancellationToken);
}
