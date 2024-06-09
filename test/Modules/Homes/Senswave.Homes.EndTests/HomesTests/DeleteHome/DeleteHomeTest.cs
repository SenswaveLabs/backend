using System.Net;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.Homes.EndTests.HomesTests.DeleteHome;

[Collection("Base E2E Tests Collection")]
public class DeleteHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var id = await PostHome();
        var path = $"{_baseHomesPath}/{id}";
        var response = await client.DeleteAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CanNotDeleteNotExistingHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        var randomGuid = Guid.NewGuid();

        // Act
        await AuthorizeClientAsUser(client);
        var path = $"{_baseHomesPath}/{randomGuid}";
        var response = await client.DeleteAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteExistingHome()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{_baseHomesPath}/{id}");
        var getResponse = await client.GetAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task UserCanNotDeleteAnotherUserHome()
    {
        // Arrange
        var admin = Factory.CreateClient();
        var client = Factory.CreateClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsAdmin(admin);
        await AuthorizeClientAsUser(client);
        var adminResponse = await admin.DeleteAsync($"{_baseHomesPath}/{id}");
        var clientResponse = await client.DeleteAsync($"{_baseHomesPath}/{id}");
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, clientResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, adminResponse.StatusCode);
        
    }
}