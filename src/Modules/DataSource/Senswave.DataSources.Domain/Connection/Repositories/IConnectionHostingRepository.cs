using Senswave.DataSources.Domain.Connection.Models;

namespace Senswave.DataSources.Domain.Connection.Repositories;

public interface IConnectionHostingRepository
{
    Task<List<ConnectionClientIdentifier>> GetBrokers(int page, int size, CancellationToken cancellationToken);
}
