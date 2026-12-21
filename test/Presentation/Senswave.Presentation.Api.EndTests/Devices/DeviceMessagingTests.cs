namespace Senswave.Presentation.Api.EndTests.Devices;

/// <summary>
/// Messages between a device and the API through the real MQTT broker, in both directions, and the
/// live update that a message of a device causes. The boolean operation of the helpers sends and
/// reads <c>{"value":true}</c>. The hub of live updates limits only the <c>Initialize</c> calls of
/// a connection (5 in 30 seconds); the tests make one.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class DeviceMessagingTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    private const string WidgetsActionUpdate = "widgetsActionUpdate";

    // One message of the device is shown by the API and sent to the app as a live update.
    [Fact]
    public async Task DevicePublishes_ValueIsShownAndArrivesAsALiveUpdate()
    {
        // Arrange: the topic exists before the client starts, so the worker subscribes on connect.
        // The hub sends a value to the widgets of the operation, and only for the devices that the
        // home had when the connection initialized.
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var topic = NewTopic("device");
        var operationId = await CreateBooleanOperation(deviceId, topic);
        var widgetId = await CreateWidget(operationId, "Switch");
        await SetSwitchTile(deviceId, operationId);
        await StartClientAndWaitForSubscriptions(home.BrokerId);

        var before = await ReadJson($"{Paths.DevicesPath}/{deviceId}/display");
        Assert.Equal("Switch", before["tile"]?["type"]?.GetValue<string>());
        Assert.Null(before["tile"]?["value"]);

        await using var liveUpdates = await LiveUpdatesClient.Connect(Settings, Fixture.Owner);
        await liveUpdates.Initialize(home.HomeId);

        await using var device = await MqttDevice.Connect(Settings.Mqtt);

        // Act
        await device.Publish(topic, TruePayload);

        // Assert: the live update names the device and its widget
        var update = await liveUpdates.WaitFor(
            WidgetsActionUpdate,
            data => IsId(data["deviceId"], deviceId),
            MessageTimeout);

        Assert.Contains(update["items"]!.AsArray(), item => IsId(item, widgetId));

        // Assert: the tile of the device shows the value
        await Poll.Until(
            async () => (await ReadJson($"{Paths.DevicesPath}/{deviceId}/display"))["tile"]?["value"] is JsonValue value
                && value.GetValueKind() == JsonValueKind.True,
            MessageTimeout,
            $"the tile of device {deviceId} to show true");
    }

    // The device has the default presence, so the API does not ask for a presence value first. The
    // tile action goes first: the operation keeps the values of user actions by default, so after a
    // widget action the tile would already show true.
    [Fact]
    public async Task TileAndWidgetActions_ReachTheDevice()
    {
        // Arrange
        var home = await CreateDeviceHome(startClient: true);
        var deviceId = await CreateDevice(home);
        var topic = NewTopic("action");
        var operationId = await CreateBooleanOperation(deviceId, topic);
        var widgetId = await CreateWidget(operationId, "Switch");
        await SetSwitchTile(deviceId, operationId);

        await using var device = await MqttDevice.Connect(Settings.Mqtt);
        await device.Subscribe(topic);

        // Act: the tile action
        using var tileAction = await Owner.PostAsync(
            $"{Paths.DevicesPath}/{deviceId}/tile/action",
            Json(new JsonObject { ["value"] = true }));

        // Assert: the answer is the device display with the value, and the device gets it
        await AssertStatus(HttpStatusCode.OK, tileAction);
        var display = await Read<JsonObject>(tileAction);
        Assert.Equal(deviceId, display["id"]?.GetValue<Guid>());
        Assert.Equal("Switch", display["tile"]?["type"]?.GetValue<string>());
        Assert.True(display["tile"]?["value"]?.GetValue<bool>());

        Assert.Equal(TruePayload, await device.WaitForMessage(topic, MessageTimeout));

        // Act: the widget action
        using var widgetAction = await Owner.PostAsync(
            $"{Paths.WidgetsPath}/{widgetId}/action",
            Json(new JsonObject { ["value"] = true }));

        // Assert: the device gets a second message
        await AssertStatus(HttpStatusCode.NoContent, widgetAction);
        Assert.Equal(TruePayload, await device.WaitForMessage(topic, MessageTimeout));
    }

    // An update of another shape does not match; it must not throw inside the wait.
    private static bool IsId(JsonNode? node, Guid expected) =>
        node is JsonValue value
        && value.TryGetValue<string>(out var text)
        && Guid.TryParse(text, out var id)
        && id == expected;
}
