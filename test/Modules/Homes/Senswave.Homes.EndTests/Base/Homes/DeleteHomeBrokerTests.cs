using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Senswave.Homes.EndTests.Base.Homes;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteHomeBrokerTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var homeId = await PostHome();
        var response = await client.DeleteAsync($"{ Paths.HomesPath}/{homeId}/datasource");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteBrokerFromHome()
    {
        // Arrange
        var client = CreateClient();
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{ Paths.HomesPath}/{homeId}/datasource");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task BrokerDeleteUpdatesHome()
    {
        // Arrange
        var client = CreateClient();
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);

        var serviceProvider = Factory.Server.Services.GetService<IServiceProvider>()!;
        using var scope = serviceProvider.CreateScope();
        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{ Paths.HomesPath}/{homeId}/datasource");

        var home = await scope.ServiceProvider
            .GetService<HomesContext>()!
            .Homes
            .FirstAsync(h => h.Id == homeId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(home.DataSourceId);
    }

    [Fact]
    public async Task FriendCannotDeleteBrokerFromHome()
    {
        // Arrange
        var client = CreateClient();
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);

        // Act
        await PrepareHomeSharingForAdmin(homeId, "Manage");
        await AuthorizeClientAsAdmin(client);

        var response = await client.DeleteAsync($"{ Paths.HomesPath}/{homeId}/datasource");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
