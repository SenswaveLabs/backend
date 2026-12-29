using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Application.Users.CreateConsents;

internal sealed class CreateConsentsHandler(
    ICommandUserRepository commandUserRepository,
    IQueryLegalRepository queryLegalRepository,
    ILogger<CreateConsentsHandler> logger) : ICommandHandler<CreateConsentsCommand>
{
    public async Task<Result> Handle(CreateConsentsCommand request, CancellationToken cancellationToken)
    {
        var user = await commandUserRepository.GetUserWithConsents(request.UserId, cancellationToken);

        if (user is null)
        {
            logger.LogCritical("[UserId: {UserId}] User not found.", request.UserId);
            return Result.Failure(CreateConsentsErrors.UserNotFound);
        }

        var terms = await queryLegalRepository.GetLatestTermsAndConditions(cancellationToken);

        var privacy = await queryLegalRepository.GetLatestPrivacyPolicy(cancellationToken);

        var lastConsent = user.UserConsents
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefault();

        if (lastConsent is not null &&
            lastConsent.TermsAndConditionsId == terms.Id &&
            lastConsent.PrivacyPolicyId == privacy.Id)
        {
            logger.LogInformation("[UserId: {UserId}] User has already accepted the conditions.", request.UserId);
            return Result.Success();
        }

        var consent = new UserConsents
        {
            UserId = user.Id,
            TermsAndConditionsId = terms.Id,
            PrivacyPolicyId = privacy.Id,
        };

        var update = await commandUserRepository.CreateUserConsents(consent, cancellationToken);

        if (update.IsFailure)
        {
            logger.LogError("[UserId: {UserId}] Failed to update user consents.", request.UserId);
            return Result.Failure(CreateConsentsErrors.FailedToAcceptConditions);
        }

        logger.LogInformation("[UserId: {UserId}] Consents given to user.", request.UserId);
        return Result.Success();
    }
}
