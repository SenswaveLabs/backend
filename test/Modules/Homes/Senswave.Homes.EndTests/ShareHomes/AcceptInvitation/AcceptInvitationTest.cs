using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestEnvironments.Common;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;

namespace Senswave.Homes.EndTests.ShareHomes.AcceptInvitation;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class AcceptInvitationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateClient();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var passwordResponse = await InviteFriend(home, "admin@gmail.com", "Display");

        var invitation = new AcceptInvitationRequest
        {
            Password = passwordResponse.Password,
        };

        // Act
        var response = await user.PutAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CanAcceptInvitation()
    {
        // Arrange
        var user = CreateClient();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        var passwordResponse = await InviteFriend(home, "admin@gmail.com", "Display");

        var invitation = new AcceptInvitationRequest
        {
            Password = passwordResponse.Password,
        };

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
        var user = CreateClient();
        var home = await PostHome();

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HomesContext>();
        context.RemoveRange(context.HomeSharings.ToList());

        await InviteFriend(home, "admin@gmail.com", "Display");

        var invitation = new AcceptInvitationRequest
        {
            Password = null,
        };

        // Act
        await AuthorizeClientAsAdmin(user);
        var response = await user.PutAsync($"{Paths.HomesPath}/sharings", invitation.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
