using HtmlAgilityPack;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.Users.Infrastructure.Options;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Users.Auth;

[Trait("Collection", "EndTest")]
public class PasswordResetTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string ResetUrl = "https://web.senswave.test/reset-password";
    private const string NewPassword = "BrandNewSecure123455!@#";
    private const int MobileAppCodeLimit = 512;

    [Fact]
    public async Task LinkFromEmailResetsPassword()
    {
        // Arrange
        SetResetUrl(ResetUrl);
        var (_, email, _) = await CreateClientWithRoleWithoutConsent();
        var client = CreateUnauthorizedClient();

        // Act
        var message = await RequestReset(client, email);
        var link = FindResetLink(message);
        var fragment = QueryHelpers.ParseQuery(link!.Fragment.TrimStart('#'));
        var resetResponse = await ResetPassword(client, fragment["email"]!, fragment["code"]!);
        var signInResponse = await SignIn(client, email, NewPassword);

        // Assert
        Assert.Equal(ResetUrl, link.GetLeftPart(UriPartial.Query));
        Assert.Equal(email, fragment["email"]);
        Assert.Equal(HttpStatusCode.OK, resetResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, signInResponse.StatusCode);
    }

    [Fact]
    public async Task CodeFromEmailIsLongAndFitsTheMobileApp()
    {
        // Arrange
        var (_, email, _) = await CreateClientWithRoleWithoutConsent();
        var client = CreateUnauthorizedClient();

        // Act
        var code = FindCode(await RequestReset(client, email));
        var resetResponse = await ResetPassword(client, email, code);

        // Assert
        Assert.InRange(code.Length, 100, MobileAppCodeLimit);
        Assert.Equal(HttpStatusCode.OK, resetResponse.StatusCode);
    }

    [Fact]
    public async Task EmailWithoutResetUrlHasOnlyCode()
    {
        // Arrange
        SetResetUrl(string.Empty);
        var (_, email, _) = await CreateClientWithRoleWithoutConsent();

        // Act
        var message = await RequestReset(CreateUnauthorizedClient(), email);

        // Assert
        Assert.Null(FindResetLink(message));
        Assert.NotEmpty(FindCode(message));
    }

    [Fact]
    public async Task CodeWorksOnlyOnce()
    {
        // Arrange
        var (_, email, _) = await CreateClientWithRoleWithoutConsent();
        var client = CreateUnauthorizedClient();
        var code = FindCode(await RequestReset(client, email));

        // Act
        var firstResponse = await ResetPassword(client, email, code);
        var secondResponse = await ResetPassword(client, email, code);

        // Assert
        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, secondResponse.StatusCode);
    }

    [Fact]
    public async Task ExpiredCodeIsRejected()
    {
        // Arrange
        var options = Factory.Services.GetRequiredService<IOptions<PasswordResetTokenOptions>>().Value;
        var lifespan = options.TokenLifespan;
        var (_, email, _) = await CreateClientWithRoleWithoutConsent();
        var client = CreateUnauthorizedClient();
        var code = FindCode(await RequestReset(client, email));

        // Act
        HttpResponseMessage response;

        try
        {
            options.TokenLifespan = TimeSpan.Zero;
            response = await ResetPassword(client, email, code);
        }
        finally
        {
            options.TokenLifespan = lifespan;
        }

        // Assert
        Assert.Equal(TimeSpan.FromMinutes(5), lifespan);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private void SetResetUrl(string url)
        => Factory.Services.GetRequiredService<IOptionsMonitor<EmailSenderOptions>>().CurrentValue.ResetUrl = url;

    private async Task<HtmlDocument> RequestReset(HttpClient client, string email)
    {
        var body = string.Empty;

        (Factory as BaseTestEnvironment)!.EmailServiceMock
            .Setup(x => x.SendEmailAsync(email, It.IsAny<string>(), It.IsAny<string>()))
            .Returns((string _, string _, string html) =>
            {
                body = html;
                return Task.CompletedTask;
            });

        var response = await client.PostAsync($"{Paths.AuthPath}/forgotPassword", new JsonObject { ["email"] = email }.Serialize());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var document = new HtmlDocument();
        document.LoadHtml(body);

        return document;
    }

    private static Uri? FindResetLink(HtmlDocument message)
    {
        var href = message.DocumentNode
            .SelectNodes("//a")
            .Select(x => HtmlEntity.DeEntitize(x.GetAttributeValue("href", string.Empty)))
            .FirstOrDefault(x => x.Contains("code="));

        return href is null ? null : new Uri(href);
    }

    private static string FindCode(HtmlDocument message)
        => HtmlEntity.DeEntitize(message.DocumentNode.SelectSingleNode("//code").InnerText).Trim();

    private static Task<HttpResponseMessage> ResetPassword(HttpClient client, string email, string code)
        => client.PostAsync($"{Paths.AuthPath}/resetPassword", new JsonObject
        {
            ["email"] = email,
            ["resetCode"] = code,
            ["newPassword"] = NewPassword
        }.Serialize());

    private static Task<HttpResponseMessage> SignIn(HttpClient client, string email, string password)
        => client.PostAsync($"{Paths.AuthPath}/login", new JsonObject
        {
            ["email"] = email,
            ["password"] = password
        }.Serialize());
}
