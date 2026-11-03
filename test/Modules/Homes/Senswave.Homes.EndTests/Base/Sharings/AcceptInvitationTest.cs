using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Homes.Domain;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;

namespace Senswave.Homes.EndTests.Base.Sharings;

[Trait("Collection", "EndTest")]
public class AcceptInvitationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var passwordResponse = await InviteFriend(home, "admin@gmail.com", "Display");

        var invitation = RequestFactory.CreateAcceptInvitation(passwordResponse.Password);

        // Act
        var response = await user.PutAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CanAcceptInvitation()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var passwordResponse = await InviteFriend(home, "admin@gmail.com", "Display");

        var invitation = RequestFactory.CreateAcceptInvitation(passwordResponse.Password);

        // Act
        await AuthorizeClientAsAdmin(user);
        var response = await user.PutAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorks()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        await InviteFriend(home, "admin@gmail.com", "Display");

        var invitation = RequestFactory.CreateAcceptInvitation(null);

        // Act
        await AuthorizeClientAsAdmin(user);
        var response = await user.PutAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IntruderCannotAcceptInvitation()
    {
        // Arrange
        var user = await CreateIntruder();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var passwordResponse = await InviteFriend(home, "admin@gmail.com", "Display");
        var invitation = RequestFactory.CreateAcceptInvitation(passwordResponse.Password);

        // Act
        var response = await user.PutAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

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
        var home = (await createHomeResponse.Deserialize<Senswave.TestInfrastructure.TestSetup.Models.Common.IdResponse>()).Id;

        using var scope = Factory.Server.Services.CreateScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<HomeModuleOptions>>();

        var inviteRequest = RequestFactory.CreateFriendInvitation(home, "admin@gmail.com", "Display").Serialize();
        var inviteResponse = await owner.PostAsync($"{Paths.HomesPath}/sharings", inviteRequest);
        Assert.Equal(HttpStatusCode.Created, inviteResponse.StatusCode);
        var passwordResponse = await inviteResponse.Deserialize<Senswave.TestInfrastructure.TestSetup.Models.Homes.InviteFriendResponse>();

        var invitation = RequestFactory.CreateAcceptInvitation(passwordResponse.Password);

        // Act
        await Task.Delay(TimeSpan.FromSeconds(options.Value.Sharings.InvitationExpiresInSeconds + 1));
        var response = await user.PutAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
