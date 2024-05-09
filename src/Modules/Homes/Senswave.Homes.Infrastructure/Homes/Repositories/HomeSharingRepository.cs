using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Homes.Repositories;

namespace Senswave.Homes.Infrastructure.Homes.Repositories;

internal class HomeSharingRepository(HomeContext context) : IHomeSharingRepository
{
    public Task<bool> UserCanReadHome(Guid userId, Guid homeId) 
        => context.Homes
        .Where(x => x.Id == homeId)
        .Where(x => x.OwnerId == userId)
        .AsNoTracking()
        .AnyAsync();
}
