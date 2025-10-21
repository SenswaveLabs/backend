using Microsoft.AspNetCore.Identity;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Enums;
using Senswave.Users.Domain.Extensions;
using Senswave.Users.Domain.Interfaces;
using Senswave.Users.Infrastructure.Errors;

namespace Senswave.Users.Infrastructure.Services;

internal sealed class ExternalUserService(
    UsersContext context,
    UserManager<User> userManager,
    ILogger<ExternalUserService> logger) : IExternalUserService
{
    public async Task<Result<User>> Register(ExternalProvider provider, string email, string subject, CancellationToken cancellationToken = default)
    {
        var providerName = provider.FromExternalProvider();
        var userLoginInfo = new UserLoginInfo(providerName, subject, providerName);

        logger.LogDebug("[Provider: {provider}] [Subject: {subject}] Starting register of external user.", 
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
                logger.LogError("[Subject: {subject}]Failed to create google user. {result}", 
                    subject, result.ToString());
                await transaction.RollbackAsync(cancellationToken);
                return Result<User>.Failure(ExternalUserServiceErrors.FailedToCreateUser);
            }

            var userLoginInfoResult = await userManager.AddLoginAsync(user, userLoginInfo);

            if (result.Errors.Any())
            {
                logger.LogError("[Subject: {subject}]Failed to add login info to google user. {result}", 
                    subject, result.ToString());
                await transaction.RollbackAsync(cancellationToken);
                return Result<User>.Failure(ExternalUserServiceErrors.FailedToAttachUserInfo);
            }

            await transaction.CommitAsync(cancellationToken);

            logger.LogInformation("[UserId: {UserId}] [Subject: {subject}] External user registered successfully.", 
                user.Id, subject);

            return Result<User>.Success(user);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Subject: {subject}]An error occurred while registering external user.", 
                subject);

            await transaction.RollbackAsync(cancellationToken);

            return Result<User>.Failure(ExternalUserServiceErrors.ExternalUserRegistrationFailed);
        }
    }
}
