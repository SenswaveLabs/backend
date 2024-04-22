using System.Net;

using System.Threading.Tasks;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;
using Senswave.Users.Domain.Entity;
using Xunit;


namespace Senswave.Homes.EndTests.HomesTests.PostHome;

[Collection("Sequential")]
public class PostHomeTest(TestApiFactory factory) : BaseEndToEndTest(factory)
{
    private const string _basePath = "api/homes/home";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        var request = new PostHomeRequest()
            .Serialize();

        // Act
        var response = await client.PostAsync(_basePath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorking()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        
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
        var response1 = await client.PostAsync(_basePath, request1);
        var response2 = await client.PostAsync(_basePath, request2);
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
    }
    
    [Fact]
    public async Task AuthenticatedUserAddHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        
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
        var response = await client.PostAsync(_basePath, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task HomeNameAlreadyUserd()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        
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
        var response = await client.PostAsync(_basePath, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

}