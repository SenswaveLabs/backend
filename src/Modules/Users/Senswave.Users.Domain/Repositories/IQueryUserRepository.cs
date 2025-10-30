using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Domain.Repositories;

public interface IQueryUserRepository
{
    Task<User?> GetUserWithConsentsAndPolicies(Guid id, CancellationToken cancellation);

    Task<User?> GetUserByEmail(string email, CancellationToken cancellationToken);

    Task<IList<User>> GetUsersByIds(IList<Guid> ids, CancellationToken cancellationToken);

    Task<PrivacyPolicy> GetLatestPrivacyPolicy(CancellationToken cancellationToken);

    Task<TermsAndConditions> GetLatestTermsAndConditions(CancellationToken cancellationToken);
}
