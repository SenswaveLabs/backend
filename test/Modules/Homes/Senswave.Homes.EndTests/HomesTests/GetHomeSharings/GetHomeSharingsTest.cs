using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Homes.EndTests.HomesTests.GetHomeSharings;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetHomeSharingsTest(BaseTestEnvironment factory): BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateClient();
        var home = await PostHome();
        await PrepareHomeSharing(home);
        
        // Act
        var response = await user.GetAsync($"{_baseHomesPath}/sharings/{home}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetSharingForHome()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);
        
        var home = await PostHome();
        await PrepareHomeSharing(home);
        
        // Act
        var response = await user.GetAsync($"{_baseHomesPath}/sharings/{home}");
        var jsonResponse =
            JsonSerializer.Deserialize<List<HomeSharingResponse>>(await response.Content.ReadAsStringAsync());
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(jsonResponse);
        Assert.Single(jsonResponse);

    }

    
}