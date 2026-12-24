using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.Users.Application.Auth.Google;
using Senswave.Users.Domain.Entity;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Users.Auth;

[Trait("Collection", "EndTest")]
public class GoogleAccountMatchingTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string Password = "SuperSecure123455!@#^%&";

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task UnverifiedEmailDoesNotCreateUser(int version)
    {
        // Arrange
        var email = NewEmail();
        var subject = NewSubject();

        // Act
        var response = await SignInWithGoogle(version, email, subject, emailVerified: false);

        // Assert
        await AssertError(response, "ExternalEmailNotVerified");
        Assert.Null(await FindUser(email));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task UnverifiedEmailIsNotLinkedToExistingUser(int version)
    {
        // Arrange
        var (_, email, _) = await CreateClientWithRoleWithoutConsent();

        // Act
        var response = await SignInWithGoogle(version, email, NewSubject(), emailVerified: false);

        // Assert
        await AssertError(response, "ExternalEmailNotVerified");
        Assert.Empty(await GetSubjects(email));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task UnverifiedEmailIsRejectedForLinkedUser(int version)
    {
        // Arrange
        var email = NewEmail();
        var subject = NewSubject();
        await RegisterWithGoogle(version, email, subject);

        // Act
        var response = await SignInWithGoogle(version, email, subject, emailVerified: false);

        // Assert
        await AssertError(response, "ExternalEmailNotVerified");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task DifferentGoogleAccountWithSameEmailIsRejected(int version)
    {
        // Arrange
        var email = NewEmail();
        var subject = NewSubject();
        await RegisterWithGoogle(version, email, subject);

        // Act
        var response = await SignInWithGoogle(version, email, NewSubject());

        // Assert
        await AssertError(response, "ExternalAccountMismatch");
        Assert.Equal([subject], await GetSubjects(email));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task ChangedGoogleEmailSignsInToLinkedUser(int version)
    {
        // Arrange
        var email = NewEmail();
        var changedEmail = NewEmail();
        var subject = NewSubject();
        await RegisterWithGoogle(version, email, subject);

        // Act
        var response = await SignInWithGoogle(version, changedEmail, subject);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(email, await GetSignedInEmail(response));
        Assert.Null(await FindUser(changedEmail));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task ChangedGoogleEmailOfAnotherUserSignsInToLinkedUser(int version)
    {
        // Arrange
        var (_, otherEmail, _) = await CreateClientWithRoleWithoutConsent();
        var email = NewEmail();
        var subject = NewSubject();
        await RegisterWithGoogle(version, email, subject);

        // Act
        var response = await SignInWithGoogle(version, otherEmail, subject);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(email, await GetSignedInEmail(response));
        Assert.Empty(await GetSubjects(otherEmail));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task PasswordOfUnconfirmedUserStopsWorkingAfterLinking(int version)
    {
        // Arrange
        var email = NewEmail();
        await RegisterWithPassword(email);
        var (userId, confirmationCode) = await CreateConfirmationCode(email);

        // Act
        var googleResponse = await SignInWithGoogle(version, email, NewSubject());
        await CreateUnauthorizedClient().GetAsync($"{Paths.AuthPathV2}/confirmEmail?userId={userId}&code={confirmationCode}");
        var passwordResponse = await SignInWithPassword(email, Password);

        // Assert
        Assert.Equal(HttpStatusCode.OK, googleResponse.StatusCode);
        Assert.Equal(email, await GetSignedInEmail(googleResponse));
        Assert.Equal(HttpStatusCode.Unauthorized, passwordResponse.StatusCode);
        Assert.True((await FindUser(email))!.EmailConfirmed);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task PasswordOfUnconfirmedUserStopsWorkingWhenAlreadyLinked(int version)
    {
        // Arrange
        var email = NewEmail();
        var subject = NewSubject();
        await RegisterWithPassword(email);
        await AddGoogleLogin(email, subject);
        var (userId, confirmationCode) = await CreateConfirmationCode(email);

        // Act
        var googleResponse = await SignInWithGoogle(version, email, subject);
        await CreateUnauthorizedClient().GetAsync($"{Paths.AuthPathV2}/confirmEmail?userId={userId}&code={confirmationCode}");
        var passwordResponse = await SignInWithPassword(email, Password);

        // Assert
        Assert.Equal(HttpStatusCode.OK, googleResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, passwordResponse.StatusCode);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task DifferentGoogleEmailDoesNotConfirmLinkedUser(int version)
    {
        // Arrange
        var email = NewEmail();
        var subject = NewSubject();
        await RegisterWithPassword(email);
        await AddGoogleLogin(email, subject);

        // Act
        var response = await SignInWithGoogle(version, NewEmail(), subject);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False((await FindUser(email))!.EmailConfirmed);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task PasswordOfConfirmedUserWorksAfterLinking(int version)
    {
        // Arrange
        var (_, email, password) = await CreateClientWithRoleWithoutConsent();

        // Act
        var googleResponse = await SignInWithGoogle(version, email, NewSubject());
        var passwordResponse = await SignInWithPassword(email, password);

        // Assert
        Assert.Equal(HttpStatusCode.OK, googleResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, passwordResponse.StatusCode);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task UserCanSetNewPasswordAfterLinking(int version)
    {
        // Arrange
        var email = NewEmail();
        var newPassword = $"New{Password}";
        await RegisterWithPassword(email);
        await SignInWithGoogle(version, email, NewSubject());
        var resetCode = await CreateResetCode(email);
        var request = new JsonObject
        {
            ["email"] = email,
            ["resetCode"] = resetCode,
            ["newPassword"] = newPassword
        }.Serialize();

        // Act
        var resetResponse = await CreateUnauthorizedClient().PostAsync($"{Paths.AuthPath}/resetPassword", request);
        var passwordResponse = await SignInWithPassword(email, newPassword);

        // Assert
        Assert.Equal(HttpStatusCode.OK, resetResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, passwordResponse.StatusCode);
    }

    private static string NewEmail() => $"{Guid.NewGuid()}@gmail.com";

    private static string NewSubject() => Guid.NewGuid().ToString();

    private async Task RegisterWithPassword(string email)
    {
        var request = new JsonObject
        {
            ["email"] = email,
            ["password"] = Password
        }.Serialize();

        var response = await CreateUnauthorizedClient().PostAsync($"{Paths.AuthPathV2}/register", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private Task<HttpResponseMessage> SignInWithPassword(string email, string password)
    {
        var request = new JsonObject
        {
            ["email"] = email,
            ["password"] = password
        }.Serialize();

        return CreateUnauthorizedClient().PostAsync($"{Paths.AuthPath}/login", request);
    }

    private async Task AddGoogleLogin(string email, string subject)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var user = await userManager.FindByEmailAsync(email);
        var result = await userManager.AddLoginAsync(user!, new UserLoginInfo("Google", subject, "Google"));

        Assert.True(result.Succeeded);
    }

    private async Task<(string UserId, string Code)> CreateConfirmationCode(string email)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var user = await userManager.FindByEmailAsync(email);
        var code = await userManager.GenerateEmailConfirmationTokenAsync(user!);

        return (user!.Id.ToString(), WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code)));
    }

    private async Task<string> CreateResetCode(string email)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var user = await userManager.FindByEmailAsync(email);
        var code = await userManager.GeneratePasswordResetTokenAsync(user!);

        return WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
    }

    private async Task RegisterWithGoogle(int version, string email, string subject)
    {
        var response = await SignInWithGoogle(version, email, subject);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<HttpResponseMessage> SignInWithGoogle(int version, string email, string subject, bool emailVerified = true)
    {
        var credential = Guid.NewGuid().ToString();
        var googleUser = Result<ExternalUserDataModel>.Success(
            new ExternalUserDataModel
            {
                Email = email,
                EmailVerified = emailVerified,
                Subject = subject
            });

        var googleService = (Factory as BaseTestEnvironment)!.GoogleServiceMock;

        if (version == 1)
        {
            googleService
                .Setup(x => x.RetriveExternalUserInfo(credential, It.IsAny<CancellationToken>()))
                .ReturnsAsync(googleUser);
        }
        else
        {
            googleService
                .Setup(x => x.RetriveExternalUserInfoFromJwt(credential, It.IsAny<CancellationToken>()))
                .ReturnsAsync(googleUser);
        }

        var path = version == 1 ? Paths.AuthPath : Paths.AuthPathV2;
        var request = new JsonObject
        {
            [version == 1 ? "Code" : "Token"] = credential
        }.Serialize();

        return await CreateUnauthorizedClient().PostAsync($"{path}/login/google", request);
    }

    private async Task<string> GetSignedInEmail(HttpResponseMessage signInResponse)
    {
        var tokens = JsonNode.Parse(await signInResponse.Content.ReadAsStringAsync())!;
        var client = CreateUnauthorizedClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens["accessToken"]!.GetValue<string>());

        var user = JsonNode.Parse(await client.GetStringAsync(Paths.UsersPath))!;

        return user["email"]!.GetValue<string>();
    }

    private async Task<User?> FindUser(string email)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        return await userManager.FindByEmailAsync(email);
    }

    private async Task<List<string>> GetSubjects(string email)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);

        var logins = await userManager.GetLoginsAsync(user);

        return [.. logins.Select(x => x.ProviderKey)];
    }

    private static async Task AssertError(HttpResponseMessage response, string code)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var codes = body["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>());

        Assert.Contains(code, codes);
    }
}
