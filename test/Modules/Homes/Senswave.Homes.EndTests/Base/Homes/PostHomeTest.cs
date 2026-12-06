using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Homes.EndTests.Base.Homes;

[Trait("Collection", "EndTest")]
public class PostHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        var request = RequestFactory.CreatePostHome()
            .Serialize();

        // Act
        var response = await client.PostAsync(Paths.HomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorking()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        var request = RequestFactory.CreatePostHome(
            name: Guid.NewGuid().ToString(),
            icon: "home-outline",
            latitude: 220,
            longitude: 190).Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.HomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IsValidationWorkingWithoutLocalization()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        var request = RequestFactory.CreatePostHome(
            name: "",
            icon: "home-outline").Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.HomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IgnoringPartialLocation()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var request = RequestFactory.CreatePostHome(
            name: Guid.NewGuid().ToString(),
            icon: "home-outline",
            latitude: 76).Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.HomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task UserCanCreateHome()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var request = RequestFactory.CreatePostHome(
            name: $"Home {Guid.NewGuid()}",
            icon: "home-outline");

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.HomesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task UserCanAddHomeWithLocalization()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var request = RequestFactory.CreatePostHome(
            name: Guid.NewGuid().ToString(),
            icon: "home-outline",
            latitude: 81,
            longitude: 78).Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.HomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task HomeNameAlreadyUsed()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var request = RequestFactory.CreatePostHome(
            name: Guid.NewGuid().ToString(),
            icon: "home-outline",
            latitude: 76,
            longitude: 51).Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var createdResponse = await client.PostAsync(Paths.HomesPath, request);
        var response = await client.PostAsync(Paths.HomesPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task UserCanCreateHomeWithDataSource()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var brokerId = await PostBroker();
        var request = CreateHomeRequest(brokerId);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.HomesPath, request.Serialize());
        var homeId = JsonSerializer.Deserialize<JsonObject>(await response.Content.ReadAsStringAsync())!["id"]!.ToString();
        var homeResponse = await client.GetAsync($"{Paths.HomesPath}/{homeId}");

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, homeResponse.StatusCode);

        var home = JsonSerializer.Deserialize<JsonObject>(await homeResponse.Content.ReadAsStringAsync());
        Assert.NotNull(home);
        Assert.Equal(brokerId.ToString(), home["dataSource"]!["id"]!.ToString());
    }

    [Fact]
    public async Task UserCanNotCreateHomeWithNotOwnedDataSource()
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        var brokerId = await PostBroker();
        var request = CreateHomeRequest(brokerId);

        // Act
        await AuthorizeClientAsAdmin(friend);
        var response = await friend.PostAsync(Paths.HomesPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotCreateHomeWithAlreadyUsedDataSource()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var brokerId = await PostBroker();

        // Act
        await AuthorizeClientAsUser(client);
        var createdResponse = await client.PostAsync(Paths.HomesPath, CreateHomeRequest(brokerId).Serialize());
        var response = await client.PostAsync(Paths.HomesPath, CreateHomeRequest(brokerId).Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private static JsonObject CreateHomeRequest(Guid dataSourceId)
    {
        var request = RequestFactory.CreatePostHome(
            name: Guid.NewGuid().ToString()[..29],
            icon: "home-outline");
        request["dataSourceId"] = dataSourceId;
        return request;
    }
}
