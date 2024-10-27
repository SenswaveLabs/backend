using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Extensions;
using Senswave.Devices.Domain.Devices.Types.Switch;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.EndTests.DevicesTests.GetDevice;
using Senswave.Devices.EndTests.DevicesTests.Shared;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.DevicesTests.GetDevices;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetDevicesTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PostDevice(home);
        var response = await client.GetAsync($"{_baseDevicesPath}?homeId={home}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDevices()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PostDevice(home);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDevicesPath}?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(responseContent);
        var items = JsonSerializer.Deserialize<DeviceListDto>(responseContent) ?? new();
        Assert.True(items.Items.Any());
    }

    [Fact]
    public async Task FailsToGetSecondPage()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PostDevice(home);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDevicesPath}?homeId={home}&size=3000&page=2");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetDeviceWithSwitchTileWithOperaionValues()
    {
        // Arrange
        var admin = CreateClient();

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home);
        var deviceId = await PostDevice(home, room);
        var operationId = await PostBooleanOperation(deviceId);
        await AssingSwitchTile(deviceId, operationId);
        await AuthorizeClientAsUser(admin);

        var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var device = await context.Devices.Include(x => x.Tile)
            .ThenInclude(x => x.Operation)
            .ThenInclude(x => x!.OperationValues)
            .FirstOrDefaultAsync(x => x.Id == deviceId);

        var operation = device!.Tile.Operation!;

        operation.OperationValues.Add(new OperationValue
        {
            Value = "false",
            ProcessedAtUtc = DateTime.UtcNow,
        });

        operation.OperationValues.Add(new OperationValue
        {
            Value = "true",
            ProcessedAtUtc = DateTime.UtcNow + TimeSpan.FromSeconds(5),
        });

        context.Update(operation);
        await context.SaveChangesAsync();

        var response = await admin.GetAsync($"{_baseDevicesPath}?homeId={home}&size=5&page=1");
        var data = await response.Content.ReadAsStringAsync();
        var deviceResponse = JsonSerializer.Deserialize<DeviceListDto>(data)!;
        var resultDevice = deviceResponse.Items.First();

        var tileData = JsonSerializer.Deserialize<SwitchTileData>(resultDevice.Data)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(deviceId, resultDevice.Id);
        Assert.Equal(room, resultDevice.RoomId);
        Assert.Equal(DeviceTileType.Switch, resultDevice.Type.ToDeviceTileType());
        Assert.Equal(SwitchTileState.On, tileData.State.ToSwitchTileState());
    }

    [Fact]
    public async Task UserCanGetDeviceWithSwitchTileWithoutOperation()
    {
        // Arrange
        var admin = CreateClient();

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home);
        var deviceId = await PostDevice(home, room);
        var operationId = await PostBooleanOperation(deviceId);
        await AssingSwitchTile(deviceId, operationId);
        await AuthorizeClientAsUser(admin);

        // Act
        var response = await admin.GetAsync($"{_baseDevicesPath}?homeId={home}&size=5&page=1");
        var data = await response.Content.ReadAsStringAsync();
        var deviceResponse = JsonSerializer.Deserialize<DeviceListDto>(data)!;
        var resultDevice = deviceResponse.Items.First();

        var tileData = JsonSerializer.Deserialize<SwitchTileData>(resultDevice.Data)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(deviceId, resultDevice.Id);
        Assert.Equal(room, resultDevice.RoomId);
        Assert.Equal(DeviceTileType.Switch, resultDevice.Type.ToDeviceTileType());
        Assert.Equal(SwitchTileState.Unknown, tileData.State.ToSwitchTileState());
    }
}
