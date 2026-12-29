using Microsoft.AspNetCore.Identity;
using Senswave.Users.Application.Auth.Google.Services;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Enums;
using Senswave.Users.Domain.Interfaces;


namespace Senswave.Users.Application.Auth.Google.Login;


internal sealed class GoogleAuthHandler(
    SignInManager<User> singInManager,
    IUserService userService,
    IGoogleService googleService,
    ILogger<GoogleAuthHandler> logger) : ICommandHandler<GoogleAuthCommand>
{
    public async Task<Result> Handle(GoogleAuthCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var externalUserResult = await googleService.RetriveExternalUserInfo(request.Code, cancellationToken);

            if (externalUserResult.IsFailure)
            {
                logger.LogWarning("Failed to retrieve Google external user info.");
                return Result.Failure(externalUserResult.Errors);
            }

            var userResult = await userService.GetOrRegisterExternalUser(
                ExternalProvider.Google,
                externalUserResult.Data.Email,
                externalUserResult.Data.EmailVerified,
                externalUserResult.Data.Subject,
                cancellationToken);

            if (userResult.IsFailure)
            {
                logger.LogWarning("[Subject: {Subject}] Failed to match Google account with user.",
                    externalUserResult.Data.Subject);
                return Result.Failure(userResult.Errors);
            }

            var user = userResult.Data;

            singInManager.AuthenticationScheme = IdentityConstants.BearerScheme;
            await singInManager.SignInAsync(user, false);

            logger.LogInformation("[UserId: {UserId}] User logged in successfully.", user.Id);

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during Google authentication.");

            return Result.Failure(GoogleAuthErrors.FailedToAuthenticate);
        }
    }
}
