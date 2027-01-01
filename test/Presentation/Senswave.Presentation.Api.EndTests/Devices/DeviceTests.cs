namespace Senswave.Presentation.Api.EndTests.Devices;

[Trait("Collection", "EnvironmentTests")]
public class DeviceTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    private const string NewIcon = "fan-outline";

    [Fact]
    public async Task Device_Lifecycle()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var name = NewName("device");
        var newName = NewName("device");

        // Act: create
        var deviceId = await CreateDevice(home, name);

        // Assert: both versions read it
        var device = await ReadJson($"{Paths.DevicesPath}/{deviceId}");
        Assert.Equal(name, device["name"]?.GetValue<string>());
        Assert.Equal(DeviceIcon, device["icon"]?.GetValue<string>());
        Assert.Equal(home.RoomId, device["roomId"]?.GetValue<Guid>());

        var deviceV2 = await ReadJson($"{Paths.DevicesPathV2}/{deviceId}");
        Assert.Equal(name, deviceV2["name"]?.GetValue<string>());
        Assert.Equal(home.HomeId, deviceV2["home"]?["id"]?.GetValue<Guid>());
        Assert.Equal(home.RoomId, deviceV2["room"]?["id"]?.GetValue<Guid>());
        Assert.Equal("Default", deviceV2["tile"]?["type"]?.GetValue<string>());
        Assert.Equal("Default", deviceV2["presence"]?["type"]?.GetValue<string>());

        // Assert: the list and both versions of the display list show it; they need the home
        var listed = await ReadItems($"{Paths.DevicesPath}?homeId={home.HomeId}&page=1&size=10");
        Assert.Contains(listed, item => item["id"]?.GetValue<Guid>() == deviceId && item["name"]?.GetValue<string>() == name);

        var displayed = await ReadItems($"{Paths.DevicesPath}/display?homeId={home.HomeId}&page=1&size=10");
        Assert.Contains(displayed, item => item["id"]?.GetValue<Guid>() == deviceId);

        var displayedV2 = await ReadItems($"{Paths.DevicesPathV2}/display?homeId={home.HomeId}&roomId={home.RoomId}&page=1&size=10");
        Assert.Contains(displayedV2, item => item["id"]?.GetValue<Guid>() == deviceId);

        var display = await ReadJson($"{Paths.DevicesPath}/{deviceId}/display");
        Assert.Equal(name, display["name"]?.GetValue<string>());

        // Act: rename and change the icon
        using var patch = await Owner.PatchAsync(
            $"{Paths.DevicesPath}/{deviceId}",
            Json(new JsonObject { ["name"] = newName, ["icon"] = NewIcon }));

        // Assert: the room stays, because the request does not name one
        await Assert.Status(HttpStatusCode.NoContent, patch);
        device = await ReadJson($"{Paths.DevicesPath}/{deviceId}");
        Assert.Equal(newName, device["name"]?.GetValue<string>());
        Assert.Equal(NewIcon, device["icon"]?.GetValue<string>());
        Assert.Equal(home.RoomId, device["roomId"]?.GetValue<Guid>());

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.DevicesPath}/{deviceId}");

        // Assert: the device is gone
        await Assert.Status(HttpStatusCode.NoContent, delete);
        using var read = await Owner.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        await Assert.Status(HttpStatusCode.NotFound, read);
    }

    [Fact]
    public async Task Device_InHomeWithoutDataSource()
    {
        // Arrange
        var homeId = await CreateHome();
        var roomId = await CreateRoom(homeId);

        // Act: create a device and a dashboard
        var deviceId = await CreateDevice(new DeviceHome(homeId, roomId, BrokerId: Guid.Empty));
        await CreateDashboard(deviceId);

        // Act: create an operation
        using var operation = await Owner.PostAsync(Paths.OperationsPath, Json(new JsonObject
        {
            ["deviceId"] = deviceId,
            ["name"] = NewName("operation"),
            ["type"] = "Boolean",
            ["configuration"] = BooleanConfiguration(),
            ["topic"] = NewTopic("operation"),
        }));

        // Assert: only the operation needs a data source
        var error = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.NotFound, operation);
        Assert.Equal("BrokerNotFound", error["errors"]?[0]?["code"]?.GetValue<string>());
    }

    [Fact]
    public async Task Device_DeleteWithItsContent()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);
        var widgetId = await CreateWidget(operationId, "Switch");
        var dashboardId = await CreateDashboard(deviceId);

        // Act
        using var delete = await Owner.DeleteAsync($"{Paths.DevicesPath}/{deviceId}");

        // Assert: the device and everything that it owns are gone
        await Assert.Status(HttpStatusCode.NoContent, delete);

        foreach (var path in new[]
        {
            $"{Paths.DevicesPath}/{deviceId}",
            $"{Paths.OperationsPath}/{operationId}",
            $"{Paths.WidgetsPath}/{widgetId}",
            $"{Paths.DashboardsPath}/{dashboardId}",
        })
        {
            using var read = await Owner.GetAsync(path);
            await Assert.Status(HttpStatusCode.NotFound, read);
        }
    }

    [Fact]
    public async Task DeviceIcons_AreListed()
    {
        // Act
        using var response = await Owner.GetAsync($"{Paths.DevicesPath}/icons");

        // Assert
        var icons = (await Assert.StatusAndBody<JsonArray>(HttpStatusCode.OK, response)).OfType<JsonObject>().ToList();
        Assert.Contains(icons, icon =>
            icon["key"]?.GetValue<string>() == DeviceIcon
            && icon["labelKey"]?.GetValue<string>() == $"icons.devices.{DeviceIcon}");
        Assert.Contains(icons, icon => icon["key"]?.GetValue<string>() == NewIcon);
    }
}
