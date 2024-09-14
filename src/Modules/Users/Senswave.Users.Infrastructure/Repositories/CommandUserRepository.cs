using Microsoft.EntityFrameworkCore;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Infrastructure.Repositories;

internal sealed class CommandUserRepository(UsersContext context) : ICommandUserRepository
{
    public Task UpdateAndSaveUser(User user, CancellationToken cancellationToken)
    {
        context.Attach(user);
        context.Entry(user).State = EntityState.Modified;
        return context.SaveChangesAsync(cancellationToken);
    }
}
