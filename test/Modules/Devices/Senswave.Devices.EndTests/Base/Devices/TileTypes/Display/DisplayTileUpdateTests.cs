using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Devices.TileTypes.Display;

[Trait("Collection", "EndTest")]
public class DisplayTileUpdateTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task CanAssignDisplayTile()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostNumberOperation(deviceId);

        var request = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId.ToString(),
            type: "Display").Serialize();

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request);
        var device = await devicesContext.Devices
            .Include(x => x.Tile)
            .FirstAsync(x => x.Id == deviceId);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(DeviceTileType.Display, device.Tile.Type);
        Assert.Equal(operationId, device.Tile.DisplayableOperationId);
    }

    [Fact]
    public async Task CanChangeOperationForDisplayTile()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId1 = await PostNumberOperation(deviceId);
        var operationId2 = await PostIntegerOperation(deviceId);

        var request1 = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId1.ToString(),
            type: "Display").Serialize();

        var request2 = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId2.ToString(),
            type: "Display").Serialize();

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
        Assert.Equal(DeviceTileType.Display, device.Tile.Type);
        Assert.Equal(operationId2, device.Tile.DisplayableOperationId);
    }

    [Fact]
    public async Task CanOverrideDisplayTileWithDefault()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostNumberOperation(deviceId);

        var assignRequest = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId.ToString(),
            type: "Display").Serialize();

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
        Assert.Null(device.Tile.DisplayableOperationId);
    }

    [Fact]
    public async Task BooleanOperationRejectedForDisplayTile()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);

        var request = RequestFactory.CreateAssignOperationToDevice(
            operationId: operationId.ToString(),
            type: "Display").Serialize();

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CanOverrideDisplayTileUnit()
    {
        // TODO
    }
}
