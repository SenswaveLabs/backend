using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Devices;

[Trait("Collection", "EndTest")]
public class DisplayDevicesTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    public static List<object[]> CanDisplayPriviliges => HomePriviliges;

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await Arrange();

        // Act
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDevices()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await Arrange();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();
        var devices = JsonNode.Parse(responseContent)!["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(responseContent);
        Assert.Equal(4, devices.Count);
        Assert.All(devices, device =>
        {
            Assert.NotNull(device!["presence"]);
            Assert.NotNull(device["presence"]!["type"]);
        });
    }

    [Fact]
    public async Task DeviceWithMissingPresenceEntityReturnsDefaultPresence()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);

        using var setupScope = Factory.Server.Services.CreateScope();
        var setupContext = setupScope.ServiceProvider.GetRequiredService<DevicesContext>();
        var presence = await setupContext.Set<DevicePresence>().FirstOrDefaultAsync(x => x.DeviceId == deviceId);
        if (presence != null)
        {
            setupContext.Set<DevicePresence>().Remove(presence);
            await setupContext.SaveChangesAsync();
        }

        // Act
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();
        var devices = JsonNode.Parse(responseContent)!["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(devices);
        Assert.Equal("Default", devices[0]!["presence"]!["type"]!.GetValue<string>());
        Assert.Null(devices[0]!["presence"]!["value"]);
        Assert.Null(devices[0]!["presence"]!["lastSeenAtUtc"]);
    }

    [Fact]
    public async Task DeviceTileIsUpdatedOnGetRequest()
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var home = await PostHomeWithBroker();
        var userRoom = await PostRoom(home);
        var deviceId = await PostDevice(home);
        var operation = await PostBooleanOperation(deviceId);

        var request = RequestFactory.CreatePatchDevice(
            roomId: userRoom,
            name: Guid.NewGuid().ToString(),
            icon: "icon.png",
            operationId: operation,
            type: "Switch");

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var tileResponse = await client.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());

        var queriedOperation = await devicesContext.Operations
            .FirstAsync(x => x.Id == operation);

        var value = new OperationValue
        {
            Operation = queriedOperation,
            InternalValue = new()
            {
                ["value"] = true
            },
            ProcessedAtUtc = DateTime.UtcNow,
        };

        queriedOperation.Values.Add(value);
        await devicesContext.SaveChangesAsync();

        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();
        var devices = JsonNode.Parse(responseContent)!["items"]!.AsArray();

        var value2 = new OperationValue
        {
            Operation = queriedOperation,
            InternalValue = new()
            {
                ["value"] = false
            },
            ProcessedAtUtc = DateTime.UtcNow.AddSeconds(1),
        };

        queriedOperation.Values.Add(value2);
        await devicesContext.SaveChangesAsync();

        var response2 = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");
        var responseContent2 = await response2.Content.ReadAsStringAsync();
        var devices2 = JsonNode.Parse(responseContent2)!["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, tileResponse.StatusCode);

        Assert.Single(devices);
        Assert.True(devices[0]!["tile"]!["value"]!.AsValue()!.GetValue<bool>()!);

        Assert.Single(devices2);
        Assert.False(devices2[0]!["tile"]!["value"]!.AsValue()!.GetValue<bool>()!);
    }

    [Fact]
    public async Task DisplayTileReturnsOperationValue()
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operation = await PostNumberOperation(deviceId);
        await PatchDeviceWithDisplayTile(deviceId, operation);

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        var queriedOperation = await devicesContext.Operations
            .FirstAsync(x => x.Id == operation);

        var value = new OperationValue
        {
            Operation = queriedOperation,
            InternalValue = new()
            {
                ["value"] = 42.5
            },
            ProcessedAtUtc = DateTime.UtcNow,
        };

        queriedOperation.Values.Add(value);
        await devicesContext.SaveChangesAsync();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();
        var devices = JsonNode.Parse(responseContent)!["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(devices);
        Assert.Equal(42.5, devices[0]!["tile"]!["value"]!.AsValue().GetValue<double>());
    }

    [Fact]
    public async Task GetDevicesReturnNotFoundIfNoDevicesInHome()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHome();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PaginationWorks()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await Arrange();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}&page=1&size=3");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(responseContent);
        var devices = JsonNode.Parse(responseContent)!["items"]!.AsArray();
        Assert.Equal(3, devices.Count);
    }

    [Theory]
    [MemberData(nameof(CanDisplayPriviliges))]
    public async Task FriendsCanDisplayDevices(string privilege)
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await Arrange();
        await PrepareHomeSharingForAdmin(home, privilege);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();
        var devices = JsonNode.Parse(responseContent)!["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(responseContent);
        Assert.Equal(4, devices.Count);
    }

    [Fact]
    public async Task IntruderHasNoAccess()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await Arrange();

        // Act
        await AuthorizeClientAsIntruder(client);
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<Guid> Arrange()
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        await PostDevice(home);
        await PostDevice(home);
        await PostDevice(home);
        await PostDevice(home);

        return home;
    }
}
