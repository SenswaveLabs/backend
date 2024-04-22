using System.Net;
using System.Text.Json;
using Senswave.TestInfrastructure;
using Senswave.Homes.EndTests.HomesTests.PostHome;
using Senswave.TestInfrastructure.Extensions;


namespace Senswave.Homes.EndTests.HomesTests.GetHome;

[Collection("Sequential")]
public class GetHomeTest(TestApiFactory factory): BaseEndToEndTest(factory)
{

    private const string _basePostPath = "api/homes/home";
    private const string _basePath = "api/homes/home";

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
    
    private async Task<string> PostHome(bool forAdmin=true)
    {
        // Arrange
        var client = Factory.CreateClient();
        if (forAdmin)
            await AuthorizeClientAsAdmin(client);
        else
            await AuthorizeClientAsUser(client);
        
        var name = Guid.NewGuid().ToString().Substring(0, 27);;
        
        var request = new PostHomeRequest
        {
            Name = name,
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
        var response = await client.PostAsync(_basePostPath, request);
        var responseContent = await response.Content.ReadAsStringAsync();
        var postResponse = JsonSerializer.Deserialize<PostHomeResponse>(responseContent);
        
        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(postResponse);
        Assert.NotNull(postResponse!.Id);
        
        return postResponse!.Id;
    }
    
}