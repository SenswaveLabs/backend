using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Senswave.Users.Domain;
using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Senswave.Users.Api.Auth.RegisterV2;

public class RegisterV2Endpoint : IEndpoint, IPublicEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/register", Register)
            .MapToApiVersion(2)
            .Produces(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .WithTags(UsersModule.AuthorizationTag)
            .WithGroupName(UsersModule.GroupName);
    }

    private static async Task<IResult> Register(
        UserManager<User> userManager,
        IEmailSender<User> emailSender,
        IHttpContextAccessor httpContextAccessor,
        [FromBody] RegisterV2Request request)
    {
        if (!TryResolveSource(request.Source, out var source))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["InvalidSource"] = ["Source must be either 'web' or 'mobile'."]
            });
        }

        var email = request.Email;
        if (string.IsNullOrWhiteSpace(email) || !new EmailAddressAttribute().IsValid(email))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["InvalidEmail"] = ["A valid email address is required."]
            });
        }

        var httpContext = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("Registration requires an HTTP context.");
        httpContext.Items[RegistrationContext.SourceItemKey] = source;

        var user = new User
        {
            UserName = email,
            Email = email
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors
                .GroupBy(error => error.Code)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray());

            return TypedResults.ValidationProblem(errors);
        }

        var code = await userManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

        var confirmationLink = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/api/v2/auth/confirmEmail?userId={user.Id}&code={code}";
        await emailSender.SendConfirmationLinkAsync(user, email, confirmationLink);

        return TypedResults.Ok();
    }

    private static bool TryResolveSource(string? source, out RegistrationSource registrationSource)
    {
        if (string.IsNullOrEmpty(source) || string.Equals(source, "mobile", StringComparison.OrdinalIgnoreCase))
        {
            registrationSource = RegistrationSource.Mobile;
            return true;
        }

        if (string.Equals(source, "web", StringComparison.OrdinalIgnoreCase))
        {
            registrationSource = RegistrationSource.Web;
            return true;
        }

        registrationSource = default;
        return false;
    }
}
