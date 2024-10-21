using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.ValueObjects;

namespace Senswave.Homes.Infrastructure.Homes.Repositories;

internal class HomesRepository(HomesContext context) : IHomeRepository
{
    public Task CreateAndSaveHome(Home home, CancellationToken cancellationToken)
    {
        context.Homes.Add(home);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task RemoveHomeAndSave(Home home, CancellationToken cancellationToken)
    {
        context.Homes.Remove(home);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAndSaveHome(Home home, CancellationToken cancellationToken)
    {
        context.Attach(home);
        context.Entry(home).State = EntityState.Modified;
        if (home.Location != null)
            context.Entry(home.Location).State = EntityState.Modified;
        
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<Home?> GetHome(Guid userId, Guid homeId, CancellationToken cancellationToken) => context.Homes
        .Include(h => h.Location)
        .Include(h => h.Rooms)
        .Where(h => h.Id == homeId)
        .Where(h => h.OwnerId == userId)
        .AsNoTracking()
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Home?> GetHome(Guid homeId, CancellationToken cancellationToken)
     => context.Homes
         .Where(h => h.Id == homeId)
         .FirstOrDefaultAsync(cancellationToken);
    
    public Task<Home?> GetTrackedHome(Guid userId, Guid homeId, CancellationToken cancellationToken) => context.Homes
        .Include(h => h.Location)
        .Where(h => h.Id == homeId)
        .Where(h => h.OwnerId == userId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<List<Home>> GetHomes(Guid userId, int skip, int size, CancellationToken cancellationToken)  => context.Homes
        .Where(home => home.OwnerId == userId)
        .OrderBy(home => home.Name)
        .Skip(skip)
        .Take(size)
        .Include(home => home.Location)
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    public Task<bool> HomeExists(Guid userId, string name, CancellationToken cancellationToken) => context.Homes
            .Where(home => home.OwnerId == userId)
            .AnyAsync(home => home.Name == name, cancellationToken);

    public Task<bool> IsOwner(Guid homeId, Guid userId, CancellationToken cancellationToken) 
        => context.Homes
        .Where(home => home.Id == homeId)
        .Where(home => home.OwnerId == userId)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<int> GetHomesUsingBroker(Guid brokerId, CancellationToken cancellationToken) 
        => context.Homes
            .Where(home => home.DefaultBrokerId == brokerId)
            .CountAsync(cancellationToken);
}