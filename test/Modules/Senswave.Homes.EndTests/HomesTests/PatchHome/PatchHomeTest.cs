using System.Net;
using Senswave.Homes.Api.Homes.Features.PatchHome;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;

namespace Senswave.Homes.EndTests.HomesTests.PatchHome;

[Collection("Sequential")]
public class PatchHomeTest(TestApiFactory factory): BaseHomeTests(factory)
{
    private const string _basePath = "api/homes/home";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var id = await PostHome();
        var client = Factory.CreateClient();
        
        // No matter what I send it should return Unauthorized
        var request = new PatchHomeRequest().Serialize();
        
        // Act
        var path = $"{_basePath}/{id}";
        var response = await client.PatchAsync(path, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserMayUpdateHisHome()
    {
        // Arrange
        var id = await PostHome();
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);

        var changedName = "Patch Home";
        // No matter what I send it should return Unauthorized
        var request = new PatchHomeRequest()
        {
            Name = changedName
        }.Serialize();
        
        // Act
        var path = $"{_basePath}/{id}";
        var response = await client.PatchAsync(path, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotUpdateNotHisHome()
    {
        // Arrange
        var id = await PostHome();
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        
        var fraud = Factory.CreateClient();
        await AuthorizeClientAsUser(fraud);
        
        // No matter what I send it should return Unauthorized
        var request = new PatchHomeRequest()
        {
            Name = "Patch Home"
        }.Serialize();
        
        // Act
        var path = $"{_basePath}/{id}";
        var response = await fraud.PatchAsync(path, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task ValidationWorking()
    {
        // Arrange
        var id = await PostHome();
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        
        var fraud = Factory.CreateClient();
        await AuthorizeClientAsUser(fraud);
        
        // No matter what I send it should return Unauthorized
        var wrongNameRequest = new PatchHomeRequest()
        {
            Name = "Patch Home Patch Home Patch Home Patch Home Patch Home Patch Home Patch Home"
        }.Serialize();

        var wrongLongitudeRequest = new PatchHomeRequest()
        {
            Longitude = -181
        }.Serialize();
        
        
        // Act
        var path = $"{_basePath}/{id}";
        var response1 = await fraud.PatchAsync(path, wrongNameRequest);
        var response2 = await fraud.PatchAsync(path, wrongLongitudeRequest);
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
    }
}