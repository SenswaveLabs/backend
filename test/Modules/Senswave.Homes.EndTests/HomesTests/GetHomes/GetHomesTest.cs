using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Senswave.TestInfrastructure;
using Xunit;

namespace Senswave.Homes.EndTests.HomesTests.GetHomes;

[Collection("Sequential")]
public class GetHomesTest(TestApiFactory factory): BaseEndToEndTest(factory)
{
    private const string _basePath = "api/homes";

    [Fact]
    public async Task ShouldBeSecuredEndPoint()
    {
        // Arrange
        var client = Factory.CreateClient();
    
        // Act
        var response = await client.GetAsync($"{_basePath}/homes");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        // Act
        var response = await client.GetAsync($"{_basePath}/homes");
        var responseContent = await response.Content.ReadAsStringAsync();
        var homes = JsonSerializer.Deserialize<IList<object>>(responseContent) ?? [];
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
        Assert.True(homes.Count > 0);
    }

    [Fact]
    public async Task FailedToGetNextPage()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        // Act
        var response = await client.GetAsync($"{_basePath}/connections?size=3000&page=2");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

} 
