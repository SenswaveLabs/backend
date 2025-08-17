using Google.Apis.Auth;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Senswave.Users.Application.Auth;
using Senswave.Users.Application.Auth.Google;
using Senswave.Users.Domain.Entity;

internal sealed class GoogleAuthHandler(
    IOptionsSnapshot<AuthOptions> authOptions,
    ILogger<GoogleAuthHandler> logger,
    UserManager<User> userManager,
    SignInManager<User> singInManager)
    : ICommandHandler<GoogleAuthCommand>
{
    private readonly GoogleAuthOptions options = authOptions.Value.Google;

    public async Task<Result> Handle(GoogleAuthCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var tokenResponse = await RetrieveGoogleToken(request.Code, cancellationToken);

            if (string.IsNullOrWhiteSpace(tokenResponse.IdToken))
            {
                logger.LogWarning("Google token exchange failed. No IdToken returned.");
                return Result.Failure(GoogleAuthErrors.FailedToRetriveGoogleToken);
            }

            var payload = await GoogleJsonWebSignature.ValidateAsync(
                tokenResponse.IdToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = [options.ClientId]
                });

            var user = await userManager.FindByEmailAsync(payload.Email);

            if (user is null)
            {
                user = new User
                {
                    Email = payload.Email,
                    UserName = payload.Email,
                    EmailConfirmed = true,
                };

                var result = await userManager.CreateAsync(user);

                if (result.Errors.Any())
                {
                    logger.LogError("Failed to create google user. {Result}", result.ToString());
                    return Result.Failure(GoogleAuthErrors.FailedToCreateUser);
                }
            }

            singInManager.AuthenticationScheme = IdentityConstants.BearerScheme;
            await singInManager.SignInAsync(user, false);


            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during Google authentication");

            return Result.Failure(GoogleAuthErrors.FailedToAuthenticate);
        }
    }

    private async Task<TokenResponse> RetrieveGoogleToken(string code, CancellationToken cancellationToken)
    {
        var googleAuthOptions = new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = new ClientSecrets
            {
                ClientId = options.ClientId,
                ClientSecret = options.ClientSecret
            }
        };

        var flow = new GoogleAuthorizationCodeFlow(googleAuthOptions);

        var token = await flow.ExchangeCodeForTokenAsync(
            userId: "",
            code: code,
            redirectUri: "", // leave empty for mobile
            taskCancellationToken: cancellationToken);

        return token;
    }
}
