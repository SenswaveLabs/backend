using Microsoft.EntityFrameworkCore;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Repositories;

internal class BrokerRepository(DataSourceContext context) : IBrokerRepository
{
    public Task<int> AddBrokerAndSave(Broker broker, CancellationToken cancellationToken)
    {
        context.Brokers.Add(broker);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<int> UpdateBrokerAndSave(Broker broker, CancellationToken cancellationToken)
    {
        context.Attach(broker);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> BrokerExistsForUser(Guid userId, string url, int port, CancellationToken cancellationToken)
        => context.Brokers
        .AnyAsync(x => x.BrokerInfo.Url == url && x.BrokerInfo.Port == port && x.OwnerId == userId, cancellationToken);

    public Task<bool> BrokerNameUsedByUser(string name, Guid userId, CancellationToken cancellationToken)
        => context.Brokers
        .AnyAsync(x => x.Name == name && x.OwnerId == userId, cancellationToken);

    public Task<Broker?> GetBroker(Guid brokerId, Guid userId, CancellationToken cancellationToken)
        => context.Brokers
        .Where(b => b.Id == brokerId)
        .Where(b => b.OwnerId == userId)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Broker?> GetBrokerWithSubscribtions(Guid brokerId, CancellationToken cancellationToken)
        => context.Brokers
        .Where(b => b.Id == brokerId)
        .Include(x => x.Subscribtions)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Broker?> GetBrokerWithSubscribtions(Guid brokerId, Guid userId, CancellationToken cancellationToken)
        => context.Brokers
        .Where(b => b.Id == brokerId)
        .Where(b => b.OwnerId == userId)
        .Include(b => b.Subscribtions)
        .Include(x => x.Connection)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Broker>> GetBrokers(Guid userId, int skip, int size, CancellationToken cancellationToken)
        => context.Brokers
        .Where(b => b.OwnerId == userId)
        .Skip(skip)
        .Take(size)
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    public Task<int> RemoveBroker(Broker broker, CancellationToken cancellationToken)
    {
        context.Remove(broker);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => context
        .SaveChangesAsync(cancellationToken);

    public Task<bool> IsClientNameUsedForBroker(string clientName, string url, int port, CancellationToken cancellationToken)
        => context.Brokers
            .AnyAsync(x => x.BrokerInfo.ClientName == clientName && x.BrokerInfo.Url == url && x.BrokerInfo.Port == port, cancellationToken);
}