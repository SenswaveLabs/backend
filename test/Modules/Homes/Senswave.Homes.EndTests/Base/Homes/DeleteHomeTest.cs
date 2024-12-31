using System.Net;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Homes.EndTests.Base.Homes;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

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
        var client = CreateClient();
        var randomGuid = Guid.NewGuid();

        // Act
        await AuthorizeClientAsUser(client);
        var path = $"{_baseHomesPath}/{randomGuid}";
        var response = await client.DeleteAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteExistingHome()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{_baseHomesPath}/{id}");
        var getResponse = await client.GetAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, getResponse.StatusCode);
    }

    [Fact]
    public async Task UserCanNotDeleteAnotherUserHome()
    {
        // Arrange
        var admin = CreateClient();
        var client = CreateClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsAdmin(admin);
        await AuthorizeClientAsUser(client);
        var adminResponse = await admin.DeleteAsync($"{_baseHomesPath}/{id}");
        var clientResponse = await client.DeleteAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, clientResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, adminResponse.StatusCode);

    }
}