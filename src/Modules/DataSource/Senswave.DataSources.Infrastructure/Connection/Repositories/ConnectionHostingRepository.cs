using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Connection.Models;
using Senswave.DataSources.Domain.Connection.Repositories;

namespace Senswave.DataSources.Infrastructure.Connection.Repositories;

internal sealed class ConnectionHostingRepository(DataSourceContext context) : IConnectionHostingRepository
{
    public Task<List<ConnectionClientIdentifier>> GetBrokers(int page, int size, CancellationToken cancellationToken) 
        => context.Brokers
        .Skip(page * size)
        .Take(size)
        .AsNoTracking()
        .OrderBy(x => x.BrokerInfo.Url)
        .Select(x => new ConnectionClientIdentifier() { ConnectionId = x.Id})
        .ToListAsync(cancellationToken);
}
