using System.Net;
using Senswave.TestInfrastructure;

namespace Senswave.Homes.EndTests.HomesTests.GetHome;

[Collection("Sequential")]
public class GetHomeTest(TestApiFactory factory): BaseHomeTests(factory)
{
    
    private const string _basePath = "api/homes/homes";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var id = await PostHome();
        var client = Factory.CreateClient();
        
        // Act
        var path = $"{_basePath}/{id}";
        var response = await client.GetAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserMayGetHisHome()
    {
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await PostHome();

        // Act
        var response = await client.GetAsync($"{_basePath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    
    [Fact]
    public async Task UserCanNotGetAnotherUserHome()
    {
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await PostHome(false);

        // Act
        var path = $"{_basePath}/{id}";
        
        var response = await client.GetAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}