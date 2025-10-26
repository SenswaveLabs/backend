using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Enums;

namespace Senswave.Users.Domain.Interfaces;

public interface IExternalUserService
{
    Task<Result<User>> Register(ExternalProvider provider, string email, string subject, CancellationToken cancellationToken = default);
}
