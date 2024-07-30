using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Repositories;

internal sealed class ConnectionRepository(DataSourceContext context) : IConnectionRepository
{
    public async Task<Connection?> GetConnection(Guid brokerId, Guid userId, CancellationToken cancellationToken)
    {
        //TODO: Optimize
        if (!await HasConnectionAccess(brokerId, userId, cancellationToken))
            return null;
        
        return await context.Connections.FirstOrDefaultAsync(x => x.BrokerId == brokerId,cancellationToken);
    }

    public Task<bool> HasConnectionAccess(Guid brokerId, Guid userId, CancellationToken cancellationToken)
        => context.Brokers.AnyAsync(c => c.Id == brokerId && c.OwnerId == userId, cancellationToken);
}
