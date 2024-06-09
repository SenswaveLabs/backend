using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using System.Net;

namespace Senswave.Homes.EndTests.HomesTests.PatchHome;

[Collection("Base E2E Tests Collection")]
public class PatchHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchHomeRequest()
            .Serialize();

        // Act
        var id = await PostHome();
        var path = $"{_baseHomesPath}/{id}";
        var response = await client.PatchAsync(path, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserMayUpdateHisHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PatchHomeRequest()
        {
            Name = "Patch Home"
        }.Serialize();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{_baseHomesPath}/{id}", request);
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotUpdateNotHisHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        var fraud = Factory.CreateClient();
        var request = new PatchHomeRequest()
        {
            Name = "Patch Home"
        }.Serialize();

        // Act
        var id = await PostHome();

        await AuthorizeClientAsUser(client);
        await AuthorizeClientAsAdmin(fraud);

        var response = await fraud.PatchAsync($"{_baseHomesPath}/{id}", request);
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task ValidationWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        var fraud = Factory.CreateClient();
        var wrongNameRequest = new PatchHomeRequest()
        {
            Name = "Patch Home Patch Home Patch Home Patch Home Patch Home Patch Home Patch Home"
        }.Serialize();
        var wrongLongitudeRequest = new PatchHomeRequest()
        {
            Longitude = -181
        }.Serialize();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(fraud);
        await AuthorizeClientAsAdmin(client);
        var response1 = await fraud.PatchAsync($"{_baseHomesPath}/{id}", wrongNameRequest);
        var response2 = await fraud.PatchAsync($"{_baseHomesPath}/{id}", wrongLongitudeRequest);
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
    }
}