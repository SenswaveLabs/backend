using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Homes;

namespace Senswave.Homes.EndTests.Base.Sharings;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class CreateSharingTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateUnauthorizedClient();

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", null);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CanPostInvitation()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: "Display").Serialize();

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation);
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
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var displayInvitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: _displayPrivilege);

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", displayInvitation.Serialize());
        var data = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<InviteFriendResponse>(data);

        var manageInvitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: _managePrivilege);
        var duplicateResponse = await user.PostAsync($"{Paths.HomesPath}/sharings", manageInvitation.Serialize());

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
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "Admin@gmail.com",
            sharingType: "Display").Serialize();

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation);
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
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: "").Serialize();

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IntruderCannotCreateInvitation()
    {
        // Arrange
        var user = await CreateIntruder();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: "Display").Serialize();

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(HomePriviliges))]
    public async Task FriendCannotCreateInvitation(string privilege)
    {
        // Arrange
        var user = await CreateAdmin();
        var home = await PostHome();
        await PrepareHomeSharingForAdmin(home, privilege);

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: "Display").Serialize();

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}