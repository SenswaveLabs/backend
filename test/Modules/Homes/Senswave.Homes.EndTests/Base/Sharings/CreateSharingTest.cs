using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Homes.Domain;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Homes;
using Senswave.Users.Infrastructure;
using System.Net;
using System.Text.Json;

namespace Senswave.Homes.EndTests.Base.Sharings;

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
    public async Task PasswordIsHashed()
    {
        // Arrange
        var user = await CreateUser();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();

        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: "Display").Serialize();

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation);
        var data = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<InviteFriendResponse>(data)!;

        var invitationEntity = await context.HomeInvitations
            .Where(x => x.Id == jsonResponse.InvitationId)
            .FirstAsync();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(jsonResponse);
        Assert.NotNull(jsonResponse.Password);
        Assert.NotEqual(jsonResponse.Password, invitationEntity.Password);
    }

    [Fact]
    public async Task InvitationIsOverriden()
    {
        // Arrange
        var user = await CreateUser();
        var home = await PostHome();

        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: DisplayPrivilege);

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());
        var data = await response.Content.ReadAsStringAsync();
        var firstResponse = JsonSerializer.Deserialize<InviteFriendResponse>(data);

        var duplicateResponse = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());
        var data2 = await duplicateResponse.Content.ReadAsStringAsync();
        var secondResponse = JsonSerializer.Deserialize<InviteFriendResponse>(data2)!;

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Created, duplicateResponse.StatusCode);
        Assert.NotNull(firstResponse);
        Assert.NotNull(secondResponse);
        Assert.NotEqual(firstResponse.InvitationId, secondResponse.InvitationId);
    }

    [Fact]
    public async Task OneInvitationAvailableInDatabase()
    {
        // Arrange
        var user = await CreateUser();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var homesContext = scope.ServiceProvider.GetRequiredService<HomesContext>();

        var userContext = scope.ServiceProvider.GetRequiredService<UsersContext>();

        var friendEmail = "admin@gmail.com";
        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: friendEmail,
            sharingType: DisplayPrivilege);

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());
        var resopnse2 = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());
        var resopnse3 = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        var friendId = await userContext.Users
            .Where(x => x.Email == friendEmail)
            .Select(x => x.Id)
            .FirstOrDefaultAsync();

        var invitations = await homesContext.HomeInvitations
            .Where(x => x.HomeId == home)
            .Where(x => x.FriendId == friendId)
            .ToListAsync();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Created, resopnse2.StatusCode);
        Assert.Equal(HttpStatusCode.Created, resopnse3.StatusCode);
        Assert.Single(invitations);
    }

    [Fact]
    public async Task ConcurrentInvitationsSucceedWhenOwnerHasExpiredInvitations()
    {
        // Arrange
        var (owner, _, _) = await CreateClientWithConsent();
        var homes = new List<Guid>();

        for (var i = 0; i < 5; i++)
        {
            var home = await owner.PostHome();
            await owner.PostHomeInvitation(home, "admin@gmail.com");
            homes.Add(home);
        }

        var expiration = Services.GetRequiredService<IOptions<HomeModuleOptions>>().Value.Sharings.InvitationExpiresInSeconds;
        await Task.Delay(TimeSpan.FromSeconds(expiration + 1));

        // Act
        var responses = await Task.WhenAll(homes.Select(home => owner.PostAsync(
            $"{Paths.HomesPath}/sharings",
            RequestFactory.CreateFriendInvitation(home, "admin@gmail.com", DisplayPrivilege).Serialize())));

        // Assert
        Assert.All(responses, response => Assert.Equal(HttpStatusCode.Created, response.StatusCode));
    }

    [Fact]
    public async Task CaseInsensitiveEmail()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var home = await PostHome();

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

        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: "Display").Serialize();

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CannotInviteExistingMember()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        await PrepareHomeSharingForAdmin(home);

        var invitation = RequestFactory.CreateFriendInvitation(
            homeId: home,
            friendEmail: "admin@gmail.com",
            sharingType: "Display").Serialize();

        // Act
        var response = await user.PostAsync($"{Paths.HomesPath}/sharings", invitation);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
