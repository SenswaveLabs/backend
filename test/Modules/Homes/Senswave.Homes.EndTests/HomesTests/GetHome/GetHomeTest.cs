using System.Net;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Homes.EndTests.HomesTests.GetHome;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var id = await PostHome();
        var response = await client.GetAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserMayGetHisHome()
    {        
        // Arrange
        var client = CreateClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanNotGetAnotherUserHome()
    {        
        // Arrange
        var client = CreateClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}