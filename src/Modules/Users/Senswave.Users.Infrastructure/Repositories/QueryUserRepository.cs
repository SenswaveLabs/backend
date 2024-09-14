using Microsoft.EntityFrameworkCore;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Infrastructure.Repositories;

public class QueryUserRepository(UsersContext context) : IQueryUserRepository
{
    public Task<User?> GetUser(Guid id, CancellationToken cancellation) 
        => context.Users
        .AsNoTracking()
        .FirstOrDefaultAsync(u => u.Id == id, cancellation);
}
