using System.Net;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.BaseTest;

namespace Senswave.Homes.EndTests.HomesTests.GetHome;

[Collection("Sequential")]
public class GetHomeTest(TestApiFactory factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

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
        var client = Factory.CreateClient();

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
        var client = Factory.CreateClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{_baseHomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}