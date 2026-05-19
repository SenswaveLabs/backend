using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Devices.TileTypes.Switch;

[Trait("Collection", "EndTest")]
public class UpdateDeviceTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ValidatesDeviceTile()
    {
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var userHome = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, userHome);
        var userRoom = await PostRoom(userHome);
        var deviceId = await PostDevice(userHome);
        var operation = await PostBooleanOperation(deviceId);

        var request = RequestFactory.CreatePatchDevice(
            roomId: default,
            name: "",
            icon: "",
            type: "Switches",
            operationId: operation);

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());
        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(DeviceTileType.Default, device.Tile.Type);
    }


    [Fact]
    public async Task CanAssignSwitchTile()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        var request = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId.ToString(),
            type: "Switch").Serialize();

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request);
        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(DeviceTileType.Switch, device.Tile.Type);
        Assert.Equal(operationId, device.Tile.SwitchOperationId);
    }

    [Fact]
    public async Task CanChangeOperationForSwitchTile()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId1 = await PostBooleanOperation(deviceId);
        var operationId2 = await PostBooleanOperation(deviceId);

        var request1 = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId1.ToString(),
            type: "Switch").Serialize();

        var request2 = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId2.ToString(),
            type: "Switch").Serialize();

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response1 = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request1);
        var response2 = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request2);
        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response1.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, response2.StatusCode);
        Assert.Equal(DeviceTileType.Switch, device.Tile.Type);
        Assert.Equal(operationId2, device.Tile.SwitchOperationId);
    }

    [Fact]
    public async Task CanOverrideSwitchTileWithDefault()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        var assignRequest = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId.ToString(),
            type: "Switch").Serialize();

        var revokeRequest = RequestFactory.CreateAssignOperationToDevice(
            operationId: Guid.Empty.ToString(),
            type: "Default").Serialize();

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var assignResponse = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", assignRequest);
        var revokeResponse = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", revokeRequest);
        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, assignResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, revokeResponse.StatusCode);
        Assert.Equal(DeviceTileType.Default, device.Tile.Type);
        Assert.Null(device.Tile.SwitchOperationId);
    }

    [Fact]
    public async Task NonBooleanOperationRejectedForSwitchTile()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostNumberOperation(deviceId);

        var request = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId.ToString(),
            type: "Switch").Serialize();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
