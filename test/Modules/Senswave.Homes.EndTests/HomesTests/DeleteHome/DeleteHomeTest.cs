using System;
using System.Net;
using System.Threading.Tasks;
using Senswave.TestInfrastructure;
using Xunit;

namespace Senswave.Homes.EndTests.HomesTests.DeleteHome;

[Collection("Sequential")]
public class DeleteHomeTest(TestApiFactory factory): BaseHomeTests(factory)
{
    private static string _basePath = "api/homes/home";
    
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var id = await PostHome();
        var client = Factory.CreateClient();
        
        // Act
        var path = $"{_basePath}/{id}";
        var response = await client.DeleteAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CanNotDeleteNotExistingHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var randomGuid = Guid.NewGuid();
        
        // Act
        var path = $"{_basePath}/{randomGuid}";
        var response = await client.DeleteAsync(path);
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteExistingHome()
    {
        // Arrange
        var client = Factory.CreateClient();
        await AuthorizeClientAsAdmin(client);
        var id = await PostHome();

        // Act
        var response = await client.DeleteAsync($"{_basePath}/{id}");
        var getResponse = await client.GetAsync($"{_basePath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task UserCanNotDeleteAnotherUserHome()
    {
        // Arrange
        var admin = Factory.CreateClient();
        await AuthorizeClientAsAdmin(admin);

        var client = Factory.CreateClient();
        await AuthorizeClientAsUser(client);

        var id = await PostHome();
        
        // Act
        var clientResponse = await client.DeleteAsync($"{_basePath}/{id}");
        var adminResponse = await admin.DeleteAsync($"{_basePath}/{id}");
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, adminResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, clientResponse.StatusCode);
        
    }
}