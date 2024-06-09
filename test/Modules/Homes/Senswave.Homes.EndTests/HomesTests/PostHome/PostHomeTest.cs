using System.Net;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;
using Senswave.TestInfrastructure.TestFixtures.Models;

namespace Senswave.Homes.EndTests.HomesTests.PostHome;

[Collection("Base E2E Tests Collection")]
public class PostHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        var request = new PostHomeRequest()
            .Serialize();

        // Act
        var response = await client.PostAsync(_baseHomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        
        var request1 = new PostHomeRequest
        {
            Name = "Testowy Domek",
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Country = "Sri Lanka",
            City = "Sri Dźajawardanapura Kotte",
            Street = "St. Street",
            HouseNumber = "21",
            Latitude = 220, // Out of range
            Longitude = 190 // Out of range
        }.Serialize();
        
        var request2 = new PostHomeRequest
        {
            Name = "", // Empty name
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Country = "Sri Lanka",
            City = "Sri Dźajawardanapura Kotte",
            Street = "St. Street",
            HouseNumber = "21",
            Latitude = 220,
            Longitude = 190
        }.Serialize();
        
        // Act
        await AuthorizeClientAsUser(client);
        var response1 = await client.PostAsync(_baseHomesPath, request1);
        var response2 = await client.PostAsync(_baseHomesPath, request2);
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
    }
    
    [Fact]
    public async Task AuthenticatedUserAddHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PostHomeRequest
        {
            Name = "Testowy Domek",
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Country = "Sri Lanka",
            City = "Sri Dźajawardanapura Kotte",
            Street = "St. Street",
            HouseNumber = "21",
            Latitude = 76, 
            Longitude = 51 
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseHomesPath, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task HomeNameAlreadyUserd()
    {
        // Arrange
        var client = Factory.CreateClient();
        var request = new PostHomeRequest
        {
            Name = "Testowy Domek",
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Country = "Sri Lanka",
            City = "Sri Dźajawardanapura Kotte",
            Street = "St. Street",
            HouseNumber = "21",
            Latitude = 76, // Out of range
            Longitude = 51 // Out of range
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseHomesPath, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

}