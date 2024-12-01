using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Repositories;

internal sealed class BrokerQueryRepository(DataSourcesContext context) : IBrokerQueryRepository
{
    public Task<Broker?> GetBroker(Guid brokerId, CancellationToken cancellationToken) => context.Brokers
        .Where(x => x.Id == brokerId)
        .FirstOrDefaultAsync(cancellationToken);
}
