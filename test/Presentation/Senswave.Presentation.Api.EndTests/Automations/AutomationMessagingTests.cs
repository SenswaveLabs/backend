namespace Senswave.Presentation.Api.EndTests.Automations;

/// <summary>
/// A message of a device runs an automation through the real MQTT broker, and the result arrives on
/// the topic of the target operation. An automation runs at most once in a test, because the API
/// lets an automation run once in 30 seconds.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class AutomationMessagingTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task AMessageRunsTheEnabledAutomationAndNotTheDisabledOne()
    {
        // Arrange: the operations exist before the client starts, so the worker subscribes on connect
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var sourceTopic = NewTopic("source");
        var targetTopic = NewTopic("target");
        var otherTargetTopic = NewTopic("other");
        var sourceId = await CreateBooleanOperation(deviceId, sourceTopic);
        var targetId = await CreateBooleanOperation(deviceId, targetTopic);
        var otherTargetId = await CreateBooleanOperation(deviceId, otherTargetTopic);
        await StartClientAndWaitForSubscriptions(home.BrokerId);

        var enabledId = await CreateAutomation(
            home.HomeId,
            [sourceId],
            [BooleanCondition(sourceId, true)],
            [OperationResult(targetId, true)]);
        var disabledId = await CreateAutomation(
            home.HomeId,
            [sourceId],
            [],
            [OperationResult(otherTargetId, true)]);
        await SetAutomationState(disabledId, false);

        await using var device = await MqttDevice.Connect(Settings.Mqtt);
        await device.Subscribe(targetTopic);
        await device.Subscribe(otherTargetTopic);

        // Act: the device sends the value once
        await device.Publish(sourceTopic, TruePayload);

        // Assert: the enabled automation sends its result. The server handles all automations of one
        // message before it sends any result, so when this message arrives the disabled automation
        // has been handled too, and the state below tells that it did not run.
        var message = await device.WaitForMessage(targetTopic, MessageTimeout);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(TruePayload), JsonNode.Parse(message)), $"The target got '{message}'.");

        var enabled = await ReadAutomation(enabledId);
        Assert.NotNull(enabled["lastTriggeredAtUtc"]);
        Assert.Equal(1, enabled["runLimits"]?["runsToday"]?.GetValue<int>());
        Assert.NotNull(enabled["runLimits"]?["cooldownEndsAtUtc"]);

        var disabled = await ReadAutomation(disabledId);
        Assert.Null(disabled["lastTriggeredAtUtc"]);
        Assert.Equal(0, disabled["runLimits"]?["runsToday"]?.GetValue<int>());

        var display = await ReadJson($"{Paths.AutomationPath}/display?homeId={home.HomeId}");
        Assert.Equal(1, display["homeRunLimits"]?["runsToday"]?.GetValue<int>());
    }
}
