using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Homes.EndTests.Base.ShareHomes;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostInvitationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateClient();
        var home = await PostHome();

        // Act
        var response = await user.PostAsync($"{ Paths.HomesPath}/sharings", null);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CanPostInvitation()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var invitation = new InviteFriendRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = "Display",
            HomeId = home
        }.Serialize();

        // Act
        var response = await user.PostAsync($"{ Paths.HomesPath}/sharings", invitation);
        var data = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<InviteFriendResponse>(data);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(jsonResponse);
        Assert.NotNull(jsonResponse.Password);
        Assert.NotEmpty(jsonResponse.Password);
    }

    [Fact]
    public async Task CannotPostDuplicateInvitation()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var invitation = new InviteFriendRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = _displayPrivilege,
            HomeId = home
        };

        // Act
        var response = await user.PostAsync($"{ Paths.HomesPath}/sharings", invitation.Serialize());
        var data = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<InviteFriendResponse>(data);

        invitation.SharingType = _managePrivilege;
        var duplicateResponse = await user.PostAsync($"{ Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(jsonResponse);
        Assert.NotNull(jsonResponse.Password);
        Assert.NotEmpty(jsonResponse.Password);

        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task CaseInsensitiveEmail()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var invitation = new InviteFriendRequest
        {
            FriendEmail = "Admin@gmail.com",
            SharingType = "Display",
            HomeId = home
        }.Serialize();

        // Act
        var response = await user.PostAsync($"{ Paths.HomesPath}/sharings", invitation);
        var data = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<InviteFriendResponse>(data);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(jsonResponse);
        Assert.NotNull(jsonResponse.Password);
        Assert.NotEmpty(jsonResponse.Password);
    }

    [Fact]
    public async Task ValidationWorks()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var invitation = new InviteFriendRequest
        {
            FriendEmail = "admin@gmail.com",
            SharingType = "",
            HomeId = home
        }.Serialize();

        // Act
        var response = await user.PostAsync($"{ Paths.HomesPath}/sharings", invitation);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}