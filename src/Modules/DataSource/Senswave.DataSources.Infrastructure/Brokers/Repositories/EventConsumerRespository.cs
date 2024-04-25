using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Repositories;

internal class EventConsumerRespository(DataSourceContext context) : IEventConsumerRepository
{
    public Task<Broker?> GetBrokerBySubscribtionId(Guid subscribtionId, CancellationToken cancellation = default) 
        => context.Brokers.Where(x => x.Subscribtions
        .Any(x => x.Id == subscribtionId))
        .FirstOrDefaultAsync(cancellation);
}
