using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Connection.Repositories;

namespace Senswave.DataSources.Infrastructure.Connection.Repositories;

internal sealed class ConnectionRepository(DataSourceContext context) : IConnectionRepository
{
    public Task<bool> UserHasAccessToConnection(Guid brokerId, Guid userId, CancellationToken cancellationToken) 
        => context.Brokers
        .AnyAsync(c => c.Id == brokerId && c.OwnerId == userId, cancellationToken);
}
