using Senswave.Abstractions.Resulting;
using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Domain.Repositories;

public interface ICommandUserRepository
{
    Task<Result> UpdateAndSaveUser(User user, CancellationToken cancellationToken);

    Task<User?> GetUser(Guid userId, CancellationToken cancellation);
}
