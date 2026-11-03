using HtmlAgilityPack;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.Users.Domain.Entity;
using System.Net.Http.Json;

namespace Senswave.Users.EndTests.Base.Auth;

[Trait("Collection", "EndTest")]
public class RegisterV2Tests(BaseTestEnvironment environment) : BaseFeatureTest(environment)
{
    private const string MobileConfirmationUrl = "https://mobile.senswave.test/confirm-email";
    private const string WebConfirmationUrl = "https://web.senswave.test/confirm-email";

    [Theory]
    [InlineData("web", WebConfirmationUrl)]
    [InlineData("mobile", MobileConfirmationUrl)]
    [InlineData(null, MobileConfirmationUrl)]
    public async Task SendsPlatformSpecificConfirmationLinkAndConfirmsAccount(string? source, string expectedConfirmationUrl)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var client = CreateUnauthorizedClient(false);
        var email = $"{Guid.NewGuid()}@test.com";
        const string password = "Abecadło712576!!@#$%$";
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var emailBody = string.Empty;

        (Factory as BaseTestEnvironment)!.EmailServiceMock.Setup(x => x.SendEmailAsync(
                email,
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Returns((string _, string _, string body) =>
            {
                emailBody = body;
                return Task.CompletedTask;
            });

        await UpdateSetting("Modules:Users:Sender:ConfirmationUrlMobile", MobileConfirmationUrl);
        await UpdateSetting("Modules:Users:Sender:ConfirmationUrlWeb", WebConfirmationUrl);

        await Tests.RegisterClientV2(client, email, password, source);

        var document = new HtmlDocument();
        document.LoadHtml(emailBody);
        var linkNode = document.DocumentNode.SelectSingleNode("(//a)[3]");
        var confirmationLink = linkNode?.GetAttributeValue("href", string.Empty).Replace("&amp;", "&");
        var confirmationUri = new Uri(confirmationLink!);

        var confirmationResult = await client.GetAsync($"/{Paths.AuthPathV2}/confirmEmail{confirmationUri.Query}");
        var user = await userManager.FindByNameAsync(email);

        Assert.Equal(expectedConfirmationUrl, confirmationUri.GetLeftPart(UriPartial.Path));
        Assert.NotNull(user);
        Assert.True(user.EmailConfirmed);
        Assert.Equal(HttpStatusCode.Found, confirmationResult.StatusCode);
    }

    [Fact]
    public async Task RejectsUnknownSource()
    {
        var client = CreateUnauthorizedClient();
        var request = new
        {
            Email = $"{Guid.NewGuid()}@test.com",
            Password = "Abecadło712576!!@#$%$",
            Source = "desktop"
        };

        var response = await client.PostAsJsonAsync($"/{Paths.AuthPathV2}/register", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
