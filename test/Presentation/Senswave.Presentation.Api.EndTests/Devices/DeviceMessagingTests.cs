namespace Senswave.Presentation.Api.EndTests.Devices;

/// <summary>
/// Messages between a device and the API through the real MQTT broker, in both directions. The
/// boolean operation of the helpers sends and reads <c>{"value":true}</c>.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class DeviceMessagingTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    private const string TruePayload = "{\"value\":true}";
    private static readonly TimeSpan MessageTimeout = TimeSpan.FromSeconds(30);

    [Fact]
    public async Task DevicePublishes_ValueIsShownByTheApi()
    {
        // Arrange: the topic exists before the client starts, so the worker subscribes on connect
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var topic = NewTopic("device");
        var operationId = await CreateBooleanOperation(deviceId, topic);
        await SetSwitchTile(deviceId, operationId);
        await StartClientAndWaitForSubscriptions(home.BrokerId);

        var before = await ReadJson($"{Paths.DevicesPath}/{deviceId}/display");
        Assert.Equal("Switch", before["tile"]?["type"]?.GetValue<string>());
        Assert.Null(before["tile"]?["value"]);

        await using var device = await MqttDevice.Connect(Settings.Mqtt);

        // Act
        await device.Publish(topic, TruePayload);

        // Assert: the tile of the device shows the value
        await Poll.Until(
            async () => (await ReadJson($"{Paths.DevicesPath}/{deviceId}/display"))["tile"]?["value"] is JsonValue value
                && value.GetValueKind() == JsonValueKind.True,
            MessageTimeout,
            $"the tile of device {deviceId} to show true");
    }

    [Fact]
    public async Task WidgetAction_ReachesTheDevice()
    {
        // Arrange
        var home = await CreateDeviceHome(startClient: true);
        var deviceId = await CreateDevice(home);
        var topic = NewTopic("widget");
        var operationId = await CreateBooleanOperation(deviceId, topic);
        var widgetId = await CreateWidget(operationId, "Switch");

        await using var device = await MqttDevice.Connect(Settings.Mqtt);
        await device.Subscribe(topic);

        // Act
        using var response = await Owner.PostAsync(
            $"{Paths.WidgetsPath}/{widgetId}/action",
            Json(new JsonObject { ["value"] = true }));

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, response);
        Assert.Equal(TruePayload, await device.WaitForMessage(topic, MessageTimeout));
    }

    // The device has the default presence, so the API does not ask for a presence value first.
    [Fact]
    public async Task TileAction_ReachesTheDevice()
    {
        // Arrange
        var home = await CreateDeviceHome(startClient: true);
        var deviceId = await CreateDevice(home);
        var topic = NewTopic("tile");
        var operationId = await CreateBooleanOperation(deviceId, topic);
        await SetSwitchTile(deviceId, operationId);

        await using var device = await MqttDevice.Connect(Settings.Mqtt);
        await device.Subscribe(topic);

        // Act
        using var response = await Owner.PostAsync(
            $"{Paths.DevicesPath}/{deviceId}/tile/action",
            Json(new JsonObject { ["value"] = true }));

        // Assert: the answer is the device display with the value; the operation keeps the values
        // of user actions by default
        await AssertStatus(HttpStatusCode.OK, response);
        var display = await Read<JsonObject>(response);
        Assert.Equal(deviceId, display["id"]?.GetValue<Guid>());
        Assert.Equal("Switch", display["tile"]?["type"]?.GetValue<string>());
        Assert.True(display["tile"]?["value"]?.GetValue<bool>());

        Assert.Equal(TruePayload, await device.WaitForMessage(topic, MessageTimeout));
    }

    // The state needs no running client: a disabled widget refuses an action before anything is sent.
    [Fact]
    public async Task WidgetState_IsStored()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);
        var widgetId = await CreateWidget(operationId, "Switch");

        // Act: disable
        using var disable = await PutState(widgetId, enabled: false);

        // Assert: the widget reads back disabled and refuses an action
        await AssertStatus(HttpStatusCode.NoContent, disable);
        Assert.False((await ReadJson($"{Paths.WidgetsPath}/{widgetId}"))["enabled"]?.GetValue<bool>());

        using var action = await Owner.PostAsync(
            $"{Paths.WidgetsPath}/{widgetId}/action",
            Json(new JsonObject { ["value"] = true }));
        await AssertStatus(HttpStatusCode.BadRequest, action);

        // Act: enable
        using var enable = await PutState(widgetId, enabled: true);

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, enable);
        Assert.True((await ReadJson($"{Paths.WidgetsPath}/{widgetId}"))["enabled"]?.GetValue<bool>());
    }

    private Task<HttpResponseMessage> PutState(Guid widgetId, bool enabled) =>
        Owner.PutAsync($"{Paths.WidgetsPath}/{widgetId}/state", Json(new JsonObject { ["enabled"] = enabled }));

    private async Task<JsonObject> ReadJson(string path)
    {
        using var response = await Owner.GetAsync(path);
        await AssertStatus(HttpStatusCode.OK, response);

        return await Read<JsonObject>(response);
    }
}
