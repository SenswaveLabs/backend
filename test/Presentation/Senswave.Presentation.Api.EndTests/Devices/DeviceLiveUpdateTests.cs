namespace Senswave.Presentation.Api.EndTests.Devices;

/// <summary>
/// A value that a device publishes reaches the app as a live update. The hub limits only the
/// <c>Initialize</c> calls of a connection (5 in 30 seconds); this test makes one.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class DeviceLiveUpdateTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    private const string WidgetsActionUpdate = "widgetsActionUpdate";
    private static readonly TimeSpan UpdateTimeout = TimeSpan.FromSeconds(30);

    [Fact]
    public async Task PublishedValue_ArrivesAsALiveUpdate()
    {
        // Arrange: the hub sends a value to the widgets of the operation, and only for the devices
        // that the home had when the connection initialized
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var topic = NewTopic("live");
        var operationId = await CreateBooleanOperation(deviceId, topic);
        var widgetId = await CreateWidget(operationId, "Switch");
        await StartClientAndWaitForSubscriptions(home.BrokerId);

        await using var liveUpdates = await LiveUpdatesClient.Connect(Settings, Fixture.Owner);
        await liveUpdates.Initialize(home.HomeId);

        await using var device = await MqttDevice.Connect(Settings.Mqtt);

        // Act
        await device.Publish(topic, TruePayload);

        // Assert: the update names the device and its widget
        var update = await liveUpdates.WaitFor(
            WidgetsActionUpdate,
            data => IsId(data["deviceId"], deviceId),
            UpdateTimeout);

        Assert.Contains(update["items"]!.AsArray(), item => IsId(item, widgetId));
    }

    // An update of another shape does not match; it must not throw inside the wait.
    private static bool IsId(JsonNode? node, Guid expected) =>
        node is JsonValue value
        && value.TryGetValue<string>(out var text)
        && Guid.TryParse(text, out var id)
        && id == expected;
}
