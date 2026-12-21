namespace Senswave.Presentation.Api.EndTests.Devices;

[Trait("Collection", "EnvironmentTests")]
public class WidgetTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Widget_Lifecycle()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);
        var newName = NewName("widget");

        // Act: create
        var widgetId = await CreateWidget(operationId, "Switch");

        // Assert: the widget reads back with its device and operation
        var widget = await ReadJson($"{Paths.WidgetsPath}/{widgetId}");
        Assert.Equal(deviceId, widget["deviceId"]?.GetValue<Guid>());
        Assert.Equal(operationId, widget["operationId"]?.GetValue<Guid>());
        Assert.Equal("Switch", widget["type"]?.GetValue<string>());
        Assert.StartsWith(Settings.RunPrefix, widget["name"]?.GetValue<string>(), StringComparison.Ordinal);
        Assert.True(widget["enabled"]?.GetValue<bool>());

        // Assert: version 1 lists it under its operation, version 2 in a flat page
        var groups = await ReadItems($"{Paths.WidgetsPath}/display?deviceId={deviceId}");
        var group = Assert.Single(groups);
        Assert.Equal(operationId, group["operation"]?["id"]?.GetValue<Guid>());
        Assert.Equal("Boolean", group["operation"]?["type"]?.GetValue<string>());
        Assert.Contains(group["widgets"]!.AsArray().OfType<JsonObject>(), item =>
            item["id"]?.GetValue<Guid>() == widgetId && item["type"]?.GetValue<string>() == "Switch");

        var page = await ReadJson($"{Paths.WidgetsPathV2}/display?deviceId={deviceId}&page=1&pageSize=10");
        Assert.Equal(1, page["totalCount"]?.GetValue<int>());
        var listed = Assert.Single(page["items"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(widgetId, listed["id"]?.GetValue<Guid>());
        Assert.Equal(operationId, listed["operationId"]?.GetValue<Guid>());
        Assert.Equal("Boolean", listed["operationType"]?.GetValue<string>());

        // Act: rename and disable
        using var patch = await Owner.PatchAsync(
            $"{Paths.WidgetsPath}/{widgetId}",
            Json(new JsonObject { ["name"] = newName, ["enabled"] = false }));

        // Assert: the type and the operation stay
        await AssertStatus(HttpStatusCode.NoContent, patch);
        var changed = await ReadJson($"{Paths.WidgetsPath}/{widgetId}");
        Assert.Equal(newName, changed["name"]?.GetValue<string>());
        Assert.False(changed["enabled"]?.GetValue<bool>());
        Assert.Equal("Switch", changed["type"]?.GetValue<string>());
        Assert.Equal(operationId, changed["operationId"]?.GetValue<Guid>());

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.WidgetsPath}/{widgetId}");

        // Assert: the widget is gone
        await AssertStatus(HttpStatusCode.NoContent, delete);
        using var read = await Owner.GetAsync($"{Paths.WidgetsPath}/{widgetId}");
        await AssertStatus(HttpStatusCode.NotFound, read);
    }

    // A number operation with a range allows a slider, but not a switch, which needs a boolean.
    [Fact]
    public async Task WidgetTypes_AreListedForAnOperation()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateNumberOperation(deviceId);

        // Act
        var types = await ReadJson($"{Paths.WidgetsPath}/types?operationId={operationId}");

        // Assert
        Assert.Equal(operationId, types["operationId"]?.GetValue<Guid>());

        var available = types["available"]!.AsArray().OfType<JsonObject>()
            .Select(item => item["type"]?.GetValue<string>())
            .ToList();
        Assert.Contains("Slider", available);
        Assert.Contains("Display", available);

        var unavailable = types["unavailable"]!.AsArray().OfType<JsonObject>().ToList();
        var switchType = Assert.Single(unavailable, item => item["type"]?.GetValue<string>() == "Switch");
        Assert.Contains(switchType["unavailabilityReasons"]!.AsArray().OfType<JsonObject>(), reason =>
            reason["code"]?.GetValue<string>() == "OperationTypeNotSupported");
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
