using Senswave.Abstractions.Resulting;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Enums;

namespace Senswave.Users.Domain.Interfaces;

public interface IUserService
{
    Task<Result> UserHasLatestConsents(Guid userId, CancellationToken cancellationToken = default);

    Task<Result<User>> GetOrRegisterExternalUser(ExternalProvider provider, string email, bool emailVerified, string subject, CancellationToken cancellationToken = default);
}
