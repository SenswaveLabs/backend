using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Domain.Repositories;

public interface ICommandUserRepository
{
    Task UpdateAndSaveUser(User user, CancellationToken cancellationToken);
}
