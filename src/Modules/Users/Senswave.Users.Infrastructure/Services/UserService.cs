using Microsoft.AspNetCore.Identity;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Enums;
using Senswave.Users.Domain.Extensions;
using Senswave.Users.Domain.Interfaces;
using Senswave.Users.Domain.Repositories;
using Senswave.Users.Infrastructure.Errors;
using Senswave.Users.Infrastructure.Options;

namespace Senswave.Users.Infrastructure.Services;

internal sealed class UserService(
    IOptionsSnapshot<UserServiceOptions> options,
    IQueryUserRepository queryUserRepository,
    ILegalService legalService,
    UsersContext context,
    UserManager<User> userManager,
    TimeProvider timeProvider,
    ILogger<UserService> logger) : IUserService
{
    private readonly Dictionary<Guid, DateTime> _userConsentCache = [];

    public async Task<Result> UserHasLatestConsents(Guid userId, CancellationToken cancellationToken = default)
    {
        if (!options.Value.ForceConsentsInRquests)
        {
            logger.LogDebug("[UserId: {UserId}] User consent check bypassed as per configuration.", userId);
            return Result.Success();
        }

        if (_userConsentCache.TryGetValue(userId, out var cachedTime))
        {
            var cacheDuration = TimeSpan.FromSeconds(options.Value.ConsentCacheDurationInSeconds);

            if (timeProvider.GetUtcNow().UtcDateTime - cachedTime < cacheDuration)
            {
                logger.LogDebug("[UserId: {UserId}] User consent check served from cache.", userId);
                return Result.Success();
            }
        }

        var privacy = await legalService.GetPrivacyPolicy(cancellationToken);

        if (privacy.IsFailure)
            return Result.Failure(privacy.Errors);

        var terms = await legalService.GetTermsAndConditions(cancellationToken);

        if (terms.IsFailure)
            return Result.Failure(terms.Errors);

        var user = await queryUserRepository.GetUserWithConsentsAndLegal(userId, cancellationToken);

        if (user is null)
        {
            logger.LogWarning("[UserId: {UserId}] User not found when checking consents.", userId);
            return Result.Failure(Error.ServerError("UserNotFound", "User not found."));
        }

        var lastConsent = user.UserConsents
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefault();

        var hasConsented = lastConsent?.TermsAndConditionsId == terms.Data.Id && lastConsent?.PrivacyPolicyId == privacy.Data.Id;

        if (!hasConsented)
        {
            logger.LogWarning("[UserId: {UserId}] User does not have latest consents.", userId);
            return Result.Failure(Error.Failure("NoConsents", "Please consent to latest privacy policy and terms and conditions first."));
        }

        _userConsentCache[userId] = timeProvider.GetUtcNow().UtcDateTime;
        logger.LogDebug("[UserId: {UserId}] User has latest consents.", userId);

        return Result.Success();
    }

    public async Task<Result<User>> GetOrRegisterExternalUser(ExternalProvider provider, string email, bool emailVerified, string subject, CancellationToken cancellationToken = default)
    {
        var providerName = provider.FromExternalProvider();

        if (!emailVerified)
        {
            logger.LogWarning("[Subject: {Subject}] [Provider: {Provider}] Email of the external account is not verified.",
                subject, providerName);
            return Result<User>.Failure(ExternalUserServiceErrors.ExternalEmailNotVerified);
        }

        // The subject comes first: a person can change the email of the external account, but not its subject.
        var linkedUser = await userManager.FindByLoginAsync(providerName, subject);

        if (linkedUser is not null)
        {
            var emailMatches = linkedUser.NormalizedEmail == userManager.NormalizeEmail(email);

            return emailMatches
                ? await ConfirmEmailOwner(linkedUser)
                : Result<User>.Success(linkedUser);
        }

        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return await Register(provider, email, subject, cancellationToken);

        return await LinkExternalProvider(provider, user, subject, cancellationToken);
    }

    private async Task<Result<User>> Register(ExternalProvider provider, string email, string subject, CancellationToken cancellationToken)
    {
        var providerName = provider.FromExternalProvider();
        var userLoginInfo = new UserLoginInfo(providerName, subject, providerName);

        logger.LogDebug("[Provider: {Provider}] [Subject: {Subject}] Starting register of external user.",
            providerName, subject);

        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var user = new User
            {
                Email = email,
                UserName = email,
                EmailConfirmed = true,
            };

            var result = await userManager.CreateAsync(user);

            if (result.Errors.Any())
            {
                logger.LogError("[Subject: {Subject}] [Result: {Result}] Failed to create Google user.",
                    subject, result.ToString());
                await transaction.RollbackAsync(cancellationToken);
                return Result<User>.Failure(ExternalUserServiceErrors.FailedToCreateUser);
            }

            var userLoginInfoResult = await userManager.AddLoginAsync(user, userLoginInfo);

            if (userLoginInfoResult.Errors.Any())
            {
                logger.LogError("[Subject: {Subject}] [Result: {Result}] Failed to add login info to Google user.",
                    subject, result.ToString());
                await transaction.RollbackAsync(cancellationToken);
                return Result<User>.Failure(ExternalUserServiceErrors.FailedToAttachUserInfo);
            }

            await transaction.CommitAsync(cancellationToken);

            logger.LogInformation("[UserId: {UserId}] [Subject: {Subject}] External user registered successfully.",
                user.Id, subject);

            return Result<User>.Success(user);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Subject: {Subject}] An error occurred while registering external user.",
                subject);

            await transaction.RollbackAsync(cancellationToken);

            return Result<User>.Failure(ExternalUserServiceErrors.ExternalUserRegistrationFailed);
        }
    }

    private async Task<Result<User>> LinkExternalProvider(ExternalProvider provider, User user, string subject, CancellationToken cancellationToken)
    {
        var providerName = provider.FromExternalProvider();

        var logins = await userManager.GetLoginsAsync(user);

        if (logins.Any(x => x.LoginProvider == providerName))
        {
            logger.LogWarning("[UserId: {UserId}] [Subject: {Subject}] [Provider: {Provider}] User is linked to a different external account.",
                user.Id, subject, providerName);
            return Result<User>.Failure(ExternalUserServiceErrors.ExternalAccountMismatch);
        }

        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var confirmResult = await ConfirmEmailOwner(user);

            if (confirmResult.IsFailure)
            {
                await transaction.RollbackAsync(cancellationToken);
                return confirmResult;
            }

            var userLoginInfo = new UserLoginInfo(providerName, subject, providerName);

            var userLoginInfoResult = await userManager
                .AddLoginAsync(user, userLoginInfo);

            if (userLoginInfoResult.Errors.Any())
            {
                logger.LogError("[Subject: {Subject}] [Result: {Result}] Failed to add login info to existing user.",
                    subject, userLoginInfoResult.ToString());

                await transaction.RollbackAsync(cancellationToken);
                return Result<User>.Failure(ExternalUserServiceErrors.FailedToAttachUserInfo);
            }

            await transaction.CommitAsync(cancellationToken);

            logger.LogInformation("[UserId: {UserId}] [Subject: {Subject}] External user linked successfully.",
                user.Id, subject);

            return Result<User>.Success(user);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Subject: {Subject}] An error occurred while linking user.",
                subject);

            await transaction.RollbackAsync(cancellationToken);

            return Result<User>.Failure(ExternalUserServiceErrors.ExternalUserLinkingFailed);
        }
    }

    private async Task<Result<User>> ConfirmEmailOwner(User user)
    {
        if (user.EmailConfirmed)
            return Result<User>.Success(user);

        user.EmailConfirmed = true;

        // The password may come from a stranger who registered with this email, so it must not start to work.
        // Removing it also renews the security stamp, which cancels confirmation links sent before.
        var result = await userManager.RemovePasswordAsync(user);

        if (!result.Succeeded)
        {
            logger.LogError("[UserId: {UserId}] [Result: {Result}] Failed to remove password of unconfirmed user.",
                user.Id, result.ToString());
            return Result<User>.Failure(ExternalUserServiceErrors.ExternalUserLinkingFailed);
        }

        logger.LogInformation("[UserId: {UserId}] Email confirmed by external provider and unconfirmed password removed.",
            user.Id);

        return Result<User>.Success(user);
    }
}
