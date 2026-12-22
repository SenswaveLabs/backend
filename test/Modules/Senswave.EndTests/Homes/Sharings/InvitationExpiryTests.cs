using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Homes.Domain;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.EndTests.Homes.Sharings;

/// <summary>
/// Tests that move the clock of their host. The clock stays moved for every test of the class, and
/// all hosts share one database, so these tests have their own class and use only owners they
/// create: an invitation of a shared user would look expired to this host.
/// </summary>
[Trait("Collection", "EndTest")]
public class InvitationExpiryTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task InvitationExpires()
    {
        // Arrange
        var (owner, _, _) = await CreateClientWithConsent();
        var user = await CreateAdmin();

        var createHomeRequest = RequestFactory.CreatePostHome(
            name: Guid.NewGuid().ToString()[..29],
            icon: "home-outline",
            latitude: 51,
            longitude: 76).Serialize();
        var createHomeResponse = await owner.PostAsync(Paths.HomesPath, createHomeRequest);
        Assert.Equal(HttpStatusCode.Created, createHomeResponse.StatusCode);
        var home = (await createHomeResponse.Deserialize<TestInfrastructure.TestSetup.Models.Common.IdResponse>()).Id;

        using var scope = Factory.Server.Services.CreateScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<HomeModuleOptions>>();

        var inviteRequest = RequestFactory.CreateFriendInvitation(home, "admin@gmail.com", "Display").Serialize();
        var inviteResponse = await owner.PostAsync($"{Paths.HomesPath}/sharings", inviteRequest);
        Assert.Equal(HttpStatusCode.Created, inviteResponse.StatusCode);
        var passwordResponse = await inviteResponse.Deserialize<TestInfrastructure.TestSetup.Models.Homes.InviteFriendResponse>();

        var invitation = RequestFactory.CreateAcceptInvitation(passwordResponse.Password);

        // Act
        Time.Advance(TimeSpan.FromSeconds(options.Value.Sharings.InvitationExpiresInSeconds) + TimeSpan.FromSeconds(1));
        var response = await user.PutAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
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
        Time.Advance(TimeSpan.FromSeconds(expiration + 1));

        // Act
        var responses = await Task.WhenAll(homes.Select(home => owner.PostAsync(
            $"{Paths.HomesPath}/sharings",
            RequestFactory.CreateFriendInvitation(home, "admin@gmail.com", DisplayPrivilege).Serialize())));

        // Assert
        Assert.All(responses, response => Assert.Equal(HttpStatusCode.Created, response.StatusCode));
    }
}
