using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.EndTests.Homes.Sharings;

[Trait("Collection", "EndTest")]
public class AcceptInvitationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        var home = await PostHome();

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

        var passwordResponse = await InviteFriend(home, "admin@gmail.com", "Display");
        var invitation = RequestFactory.CreateAcceptInvitation(passwordResponse.Password);

        // Act
        var response = await user.PutAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
