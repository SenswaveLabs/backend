using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Senswave.Users.Domain;
using Senswave.Users.Domain.Entity;
using System.Text;

namespace Senswave.Users.Api.Auth.ConfirmEmailV2;

public class ConfirmEmailV2Endpoint : IEndpoint, IAuthEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("auth/confirmEmail", ConfirmEmailV2)
            .MapToApiVersion(2)
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status302Found)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .WithTags(UsersModule.AuthorizationTag)
            .WithGroupName(UsersModule.GroupName);
    }

    private async Task<IResult> ConfirmEmailV2(
        IOptionsSnapshot<UsersOptions> options,
        ILogger<ConfirmEmailV2Endpoint> logger,
        UserManager<User> userManager,
        [FromQuery] string userId,
        [FromQuery] string code)
    {
        User? user;

        try
        {
            user = await userManager.FindByIdAsync(userId);

            if (user is null)
            {
                logger.LogWarning("[UserId: {UserId}] User not found.", userId);
                return TypedResults.Unauthorized();
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
        }
        catch (FormatException)
        {
            logger.LogError("[UserId: {UserId}] Failed to decode code when confirming email.", userId);
            return TypedResults.Unauthorized();
        }

        var result = await userManager.ConfirmEmailAsync(user, code);

        if (!result.Succeeded)
        {
            logger.LogError("[UserId: {UserId}] Failed to confirm email.", userId);
            return RedirectOrBadRequest(options.Value.ConfirmEmailV2.FailureRedirect);
        }

        logger.LogInformation("[UserId: {UserId}] Email confirmed.", userId);
        return RedirectOrOk(options.Value.ConfirmEmailV2.SuccessRedirect);
    }

    private static IResult RedirectOrOk(string redirectUrl) => string.IsNullOrWhiteSpace(redirectUrl)
        ? TypedResults.Ok()
        : TypedResults.Redirect(redirectUrl);

    private static IResult RedirectOrBadRequest(string redirectUrl) => string.IsNullOrWhiteSpace(redirectUrl)
        ? TypedResults.BadRequest()
        : TypedResults.Redirect(redirectUrl);
}
