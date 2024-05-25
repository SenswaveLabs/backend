using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Domain.Repositories;

public interface IQueryUserRepository
{
    Task<User?> GetUser(Guid id, CancellationToken cancellation);
}
