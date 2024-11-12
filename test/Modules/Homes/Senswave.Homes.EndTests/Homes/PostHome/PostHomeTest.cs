using System.Net;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Homes.EndTests.Homes.PostHome;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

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
        var client = CreateClient();

        var request = new PostHomeRequest
        {
            Name = Guid.NewGuid().ToString(),
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Latitude = 220, 
            Longitude = 190
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseHomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorkingWithoutLocalization()
    {
        // Arrange
        var client = CreateClient();

        var request = new PostHomeRequest
        {
            Name = "",
            Description = "To jest testowy domek",
            Icon = "ikonka",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseHomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IgnoringPartialLocation()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostHomeRequest
        {
            Name = Guid.NewGuid().ToString(),
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Latitude = 76,
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseHomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task UserCanAddHomeWithoutLocalization()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostHomeRequest
        {
            Name = Guid.NewGuid().ToString(),
            Description = "To jest testowy domek",
            Icon = "ikonka",
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseHomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task UserCanAddHomeWithLocalization()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostHomeRequest
        {
            Name = Guid.NewGuid().ToString(),
            Description = "To jest testowy domek",
            Icon = "ikonka",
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
    public async Task HomeNameAlreadyUsed()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostHomeRequest
        {
            Name = Guid.NewGuid().ToString(),
            Description = "To jest testowy domek",
            Icon = "ikonka",
            Latitude = 76,
            Longitude = 51
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var createdResponse = await client.PostAsync(_baseHomesPath, request);
        var response = await client.PostAsync(_baseHomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

}