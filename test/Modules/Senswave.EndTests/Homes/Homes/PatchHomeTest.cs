using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Homes.Homes;

[Trait("Collection", "EndTest")]
public class PatchHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var request = RequestFactory.CreatePatchHome().Serialize();

        // Act
        var id = await PostHome();
        var path = $"{Paths.HomesPath}/{id}";
        var response = await client.PatchAsync(path, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserMayUpdateHisHome()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var request = RequestFactory.CreatePatchHome(name: Guid.NewGuid().ToString()).Serialize();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.HomesPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task UpdateSkipsDuplicateName()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var name = Guid.NewGuid().ToString();
        var request = RequestFactory.CreatePatchHome(name: name).Serialize();
        var duplicateRequest = RequestFactory.CreatePatchHome(name: name).Serialize();

        var home = await PostHome();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.HomesPath}/{home}", request);
        var duplicateResponse = await client.PatchAsync($"{Paths.HomesPath}/{home}", duplicateRequest);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task UserMayUpdateLocalization()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        double longitude = 1;
        double latitude = 1;
        var request = RequestFactory.CreatePatchHome(
            name: Guid.NewGuid().ToString(),
            longitude: longitude,
            latitude: latitude).Serialize();

        var serviceProvider = Factory.Server.Services.GetRequiredService<IServiceProvider>();
        using var scope = serviceProvider.CreateScope();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.HomesPath}/{id}", request);

        var homeWithLocation = await scope.ServiceProvider
            .GetRequiredService<HomesContext>()
            .Homes
            .Include(x => x.Location)
            .FirstOrDefaultAsync(x => x.Id == id);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(longitude, homeWithLocation!.Location!.Longitude);
        Assert.Equal(latitude, homeWithLocation.Location!.Latitude);
    }

    [Fact]
    public async Task PatchUpdatesDataSourceAndDistinguishesMissingFieldFromNull()
    {
        var client = CreateUnauthorizedClient();
        var homeId = await PostHome();
        var firstDataSourceId = await PostBroker();
        var secondDataSourceId = await PostBroker();
        await AuthorizeClientAsUser(client);

        var assignRequest = RequestFactory.CreatePatchHome();
        assignRequest["dataSourceId"] = firstDataSourceId;
        var assignResponse = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", assignRequest.Serialize());
        Assert.Equal(HttpStatusCode.NoContent, assignResponse.StatusCode);

        var assignedHomeResponse = await client.GetAsync($"{Paths.HomesPath}/{homeId}");
        var assignedHome = JsonSerializer.Deserialize<JsonObject>(await assignedHomeResponse.Content.ReadAsStringAsync());
        Assert.Equal(firstDataSourceId.ToString(), assignedHome?["dataSource"]?["id"]?.ToString());

        var unchangedRequest = RequestFactory.CreatePatchHome();
        unchangedRequest["dataSourceId"] = firstDataSourceId;
        var unchangedResponse = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", unchangedRequest.Serialize());
        Assert.Equal(HttpStatusCode.NoContent, unchangedResponse.StatusCode);

        var replaceRequest = RequestFactory.CreatePatchHome();
        replaceRequest["dataSourceId"] = secondDataSourceId;
        var replaceResponse = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", replaceRequest.Serialize());
        Assert.Equal(HttpStatusCode.NoContent, replaceResponse.StatusCode);

        var metadataResponse = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", RequestFactory.CreatePatchHome().Serialize());
        Assert.Equal(HttpStatusCode.NoContent, metadataResponse.StatusCode);

        var homeResponse = await client.GetAsync($"{Paths.HomesPath}/{homeId}");
        var home = JsonSerializer.Deserialize<JsonObject>(await homeResponse.Content.ReadAsStringAsync());
        Assert.Equal(secondDataSourceId.ToString(), home?["dataSource"]?["id"]?.ToString());

        var removeRequest = RequestFactory.CreatePatchHome();
        removeRequest["dataSourceId"] = null;
        var removeResponse = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", removeRequest.Serialize());
        Assert.Equal(HttpStatusCode.NoContent, removeResponse.StatusCode);

        var removedHomeResponse = await client.GetAsync($"{Paths.HomesPath}/{homeId}");
        var removedHome = JsonSerializer.Deserialize<JsonObject>(await removedHomeResponse.Content.ReadAsStringAsync());
        Assert.Null(removedHome?["dataSource"]);
    }

    [Fact]
    public async Task PatchAssignsDataSourceToHomeWithDevicesAndNoDataSource()
    {
        // Arrange
        var client = await AuthorizedUser();
        var homeId = await PostHomeWithBroker();
        await PostDevice(homeId);
        await RemoveDataSourceDirectly(homeId);
        var brokerId = await PostBroker();
        var request = RequestFactory.CreatePatchHome();
        request["dataSourceId"] = brokerId;

        // Act
        var response = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var home = JsonNode.Parse(await client.GetStringAsync($"{Paths.HomesPath}/{homeId}"))!;
        Assert.Equal(brokerId, home["dataSource"]!["id"]!.GetValue<Guid>());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PatchReplacesOrRemovesDataSourceOfHomeWithDevices(bool replace)
    {
        // Arrange
        var client = await AuthorizedUser();
        var homeId = await PostHomeWithBroker();
        var operationId = await PostBooleanOperation(await PostDevice(homeId));
        Guid? newDataSourceId = replace ? await PostBroker() : null;
        var request = RequestFactory.CreatePatchHome();
        request["dataSourceId"] = newDataSourceId;

        // Act
        var response = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var home = JsonNode.Parse(await client.GetStringAsync($"{Paths.HomesPath}/{homeId}"))!;
        Assert.Equal(newDataSourceId, home["dataSource"]?["id"]?.GetValue<Guid>());

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        Assert.Null((await context.Operations.SingleAsync(x => x.Id == operationId)).DataPointId);
    }

    [Fact]
    public async Task OperationsStayLinkedWhenTheNewDataSourceIsRefused()
    {
        // Arrange
        var client = await AuthorizedUser();
        var homeId = await PostHomeWithBroker();
        var operationId = await PostBooleanOperation(await PostDevice(homeId));
        var usedDataSourceId = await PostBroker();
        await PutBrokerForHome(usedDataSourceId, await PostHome());
        var request = RequestFactory.CreatePatchHome();
        request["dataSourceId"] = usedDataSourceId;

        // Act
        var response = await client.PatchAsync($"{Paths.HomesPath}/{homeId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        Assert.NotNull((await context.Operations.SingleAsync(x => x.Id == operationId)).DataPointId);
    }

    [Fact]
    public async Task PatchingNotExistingHomeFails()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var request = RequestFactory.CreatePatchHome(name: Guid.NewGuid().ToString()).Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.HomesPath}/{Guid.NewGuid()}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RenamingToAnotherOwnedHomeNameFails()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var firstHome = await PostHome();
        var secondHome = await PostHome();

        await AuthorizeClientAsUser(client);
        var firstHomeResponse = await client.GetAsync($"{Paths.HomesPath}/{firstHome}");
        var firstName = JsonSerializer.Deserialize<JsonObject>(await firstHomeResponse.Content.ReadAsStringAsync())!["name"]!.ToString();
        var request = RequestFactory.CreatePatchHome(name: firstName).Serialize();

        // Act
        var response = await client.PatchAsync($"{Paths.HomesPath}/{secondHome}", request);
        var secondHomeResponse = await client.GetAsync($"{Paths.HomesPath}/{secondHome}");
        var secondHomeDto = JsonSerializer.Deserialize<JsonObject>(await secondHomeResponse.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEqual(firstName, secondHomeDto!["name"]!.ToString());
    }

    [Fact]
    public async Task UserMayUpdateIcon()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHome();
        var request = RequestFactory.CreatePatchHome(icon: "business-outline").Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.HomesPath}/{home}", request);
        var homeResponse = await client.GetAsync($"{Paths.HomesPath}/{home}");
        var homeDto = JsonSerializer.Deserialize<JsonObject>(await homeResponse.Content.ReadAsStringAsync());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("business-outline", homeDto!["icon"]!.ToString());
    }

    [Fact]
    public async Task UserMayUpdateOneCoordinate()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHome();
        var before = await GetLocation(home);
        var request = new JsonObject { ["longitude"] = 56.78 }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PatchAsync($"{Paths.HomesPath}/{home}", request);
        var after = await GetLocation(home);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(before);
        Assert.NotNull(after);
        Assert.Equal(56.78, after.Longitude);
        Assert.Equal(before.Latitude, after.Latitude);
    }

    [Fact]
    public async Task PatchAddsLocationToHomeWithoutLocation()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        var home = await PostHomeWithoutLocation(client);
        var request = new JsonObject { ["latitude"] = 12.34, ["longitude"] = 56.78 }.Serialize();

        // Act
        var response = await client.PatchAsync($"{Paths.HomesPath}/{home}", request);
        var location = await GetLocation(home);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(location);
        Assert.Equal(12.34, location.Latitude);
        Assert.Equal(56.78, location.Longitude);
    }

    [Fact]
    public async Task PatchWithOneCoordinateDoesNotAddLocation()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);
        var home = await PostHomeWithoutLocation(client);
        var request = new JsonObject { ["longitude"] = 56.78 }.Serialize();

        // Act
        var response = await client.PatchAsync($"{Paths.HomesPath}/{home}", request);
        var location = await GetLocation(home);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(location);
    }

    private static async Task<Guid> PostHomeWithoutLocation(HttpClient client)
    {
        var request = new JsonObject
        {
            ["name"] = Guid.NewGuid().ToString()[..29],
            ["icon"] = "home-outline"
        }.Serialize();

        var response = await client.PostAsync(Paths.HomesPath, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse(JsonSerializer.Deserialize<JsonObject>(await response.Content.ReadAsStringAsync())!["id"]!.ToString());
    }

    private async Task<Senswave.Homes.Domain.Homes.ValueObjects.Location?> GetLocation(Guid homeId)
    {
        using var scope = Factory.Server.Services.CreateScope();
        return await scope.ServiceProvider
            .GetRequiredService<HomesContext>()
            .Homes
            .AsNoTracking()
            .Where(x => x.Id == homeId)
            .Select(x => x.Location)
            .FirstOrDefaultAsync();
    }

    [Fact]
    public async Task UserCanNotUpdateNotHisHome()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var fraud = CreateUnauthorizedClient();
        var request = RequestFactory.CreatePatchHome(name: Guid.NewGuid().ToString()).Serialize();

        // Act
        var id = await PostHome();

        await AuthorizeClientAsUser(client);
        await AuthorizeClientAsAdmin(fraud);

        var response = await fraud.PatchAsync($"{Paths.HomesPath}/{id}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorking()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var fraud = CreateUnauthorizedClient();
        var wrongNameRequest = RequestFactory.CreatePatchHome(name: new string('a', 120)).Serialize();
        var wrongLongitudeRequest = RequestFactory.CreatePatchHome(longitude: -181).Serialize();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(fraud);
        await AuthorizeClientAsAdmin(client);
        var response1 = await fraud.PatchAsync($"{Paths.HomesPath}/{id}", wrongNameRequest);
        var response2 = await fraud.PatchAsync($"{Paths.HomesPath}/{id}", wrongLongitudeRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
    }

    [Fact]
    public async Task FriendWithGetPrivilegeCanNotPatchHome()
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        var home = await PostHome();

        await AuthorizeClientAsAdmin(friend);
        await PrepareHomeSharingForAdmin(home, DisplayPrivilege);

        var request = RequestFactory.CreatePatchHome(name: Guid.NewGuid().ToString()).Serialize();

        // Act
        var response = await friend.PatchAsync($"{Paths.HomesPath}/{home}", request);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task FriendWithManagePrivilegeCanPatchHome()
    {
        await PrivilegeTestBody(ManagePrivilege);
    }

    private async Task PrivilegeTestBody(string privilege)
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        var home = await PostHome();

        await AuthorizeClientAsAdmin(friend);
        await PrepareHomeSharingForAdmin(home, privilege);

        var request = RequestFactory.CreatePatchHome(name: Guid.NewGuid().ToString()).Serialize();

        // Act
        var response = await friend.PatchAsync($"{Paths.HomesPath}/{home}", request);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
