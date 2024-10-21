using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Homes.EndTests.HomesTests.DeleteHomeSharing;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteHomeSharingTest(BaseTestEnvironment factory): BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = CreateClient();
        
        // Act 
        var response = await user.DeleteAsync($"{_baseHomesPath}/sharings/{Guid.NewGuid()}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanManageHomeSharings()
    {
        // Arrange
        var user = CreateClient();
        await AuthorizeClientAsUser(user);
        
        var home = await PostHome();
        await PrepareHomeSharing(home);
        
        // Act 
        var getResponse = await user.GetAsync($"{_baseHomesPath}/sharings/{home}");
        var jsonResponse =
            JsonSerializer.Deserialize<List<HomeSharingResponse>>(await getResponse.Content.ReadAsStringAsync());
        Assert.NotNull(jsonResponse);

        var homeSharingId = jsonResponse[0].SharingId;
        var response = await user.DeleteAsync($"{_baseHomesPath}/sharings/{homeSharingId}");
        var getResponseAssert = await user.GetAsync($"{_baseHomesPath}/sharings/{home}");
        var jsonResponseAssert =
            JsonSerializer.Deserialize<List<HomeSharingResponse>>(await getResponseAssert.Content.ReadAsStringAsync());
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponseAssert.StatusCode);
        Assert.NotNull(jsonResponseAssert);
        Assert.Empty(jsonResponseAssert);
    }
}