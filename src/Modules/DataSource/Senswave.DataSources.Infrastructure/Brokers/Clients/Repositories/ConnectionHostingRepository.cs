using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Clients.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Clients.Repositories;

internal sealed class ConnectionHostingRepository() : IConnectionHostingRepository
{
    //public Task<List<ConnectionClientIdentifier>> GetBrokers(int page, int size, CancellationToken cancellationToken)
    //    => context.Brokers
    //    .Skip(page * size)
    //    .Take(size)
    //    .AsNoTracking()
    //    .OrderBy(x => x.BrokerInfo.Url)
    //    .Select(x => new ConnectionClientIdentifier() { ConnectionId = x.Id })
    //    .ToListAsync(cancellationToken);
}
