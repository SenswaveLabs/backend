using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.Homes.EndTests.HomesTests.GetHomes;

[Collection("Base E2E Tests Collection")]
public class GetHomesTest(BaseTestEnvironment factory): BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndPoint()
    {
        // Arrange
        var client = Factory.CreateClient();
    
        // Act
        var response = await client.GetAsync($"{_baseHomesPath}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetHome()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseHomesPath}");
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var homes = JsonSerializer.Deserialize<IList<object>>(responseContent) ?? [];

        Assert.NotNull(response.Content);
        Assert.True(homes.Count > 0);
    }

    [Fact]
    public async Task FailedToGetNextPage()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseHomesPath}?size=3000&page=2");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

} 
