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
        await AssertStatus(HttpStatusCode.NoContent, patch);
        device = await ReadJson($"{Paths.DevicesPath}/{deviceId}");
        Assert.Equal(newName, device["name"]?.GetValue<string>());
        Assert.Equal(NewIcon, device["icon"]?.GetValue<string>());
        Assert.Equal(home.RoomId, device["roomId"]?.GetValue<Guid>());

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.DevicesPath}/{deviceId}");

        // Assert: the device is gone
        await AssertStatus(HttpStatusCode.NoContent, delete);
        using var read = await Owner.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        await AssertStatus(HttpStatusCode.NotFound, read);
    }

    [Fact]
    public async Task DeviceIcons_AreListed()
    {
        // Act
        using var response = await Owner.GetAsync($"{Paths.DevicesPath}/icons");

        // Assert
        await AssertStatus(HttpStatusCode.OK, response);
        var icons = (await Read<JsonArray>(response)).OfType<JsonObject>().ToList();
        Assert.Contains(icons, icon =>
            icon["key"]?.GetValue<string>() == DeviceIcon
            && icon["labelKey"]?.GetValue<string>() == $"icons.devices.{DeviceIcon}");
        Assert.Contains(icons, icon => icon["key"]?.GetValue<string>() == NewIcon);
    }

    private async Task<List<JsonObject>> ReadItems(string path) =>
        (await ReadJson(path))["items"]!.AsArray().OfType<JsonObject>().ToList();

    private async Task<JsonObject> ReadJson(string path)
    {
        using var response = await Owner.GetAsync(path);
        await AssertStatus(HttpStatusCode.OK, response);

        return await Read<JsonObject>(response);
    }
}
