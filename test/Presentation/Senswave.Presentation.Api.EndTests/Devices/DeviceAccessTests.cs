namespace Senswave.Presentation.Api.EndTests.Devices;

/// <summary>
/// What a guest with each device sharing type and a stranger can do with a device. The API answers
/// 404 to a stranger, the same as for a resource that does not exist, and 403 to a guest who lacks
/// the right. The guest only reads, acts and renames: a
/// resource that the guest created would belong to another account than the home.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class DeviceAccessTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    // The home is shared for display only, so the access comes from the device sharing. One device
    // home serves the three levels: each ShareDevice replaces the level before it. The rename is
    // allowed only at Manage, the last level, so no level sees a name that another level changed.
    [Fact]
    public async Task Guest_HasTheAccessOfTheDeviceSharing()
    {
        // Arrange
        var home = await CreateDeviceHome(startClient: true);
        var name = NewName("device");
        var newName = NewName("device");
        var deviceId = await CreateDevice(home, name);
        var topic = NewTopic("access");
        var operationId = await CreateBooleanOperation(deviceId, topic);
        var widgetId = await CreateWidget(operationId, "Switch");

        await ShareHome(home.HomeId, GuestSession, "Display");
        var level = new Level(deviceId, widgetId, topic, newName);

        // Act and Assert: Display reads, but neither acts nor renames
        await CheckLevel(level, "Display", HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, expectedName: name);

        // Act and Assert: Action reads and acts, but does not rename
        await CheckLevel(level, "Action", HttpStatusCode.NoContent, HttpStatusCode.Forbidden, expectedName: name);

        // Act and Assert: Manage reads, acts and renames
        await CheckLevel(level, "Manage", HttpStatusCode.NoContent, HttpStatusCode.NoContent, expectedName: newName);
    }

    [Fact]
    public async Task Intruder_CannotReachTheDevice()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);
        var usedDataPointId = (await ReadJson($"{Paths.OperationsPathV2}/{operationId}"))["dataPointId"]!.GetValue<Guid>();
        var freeDataPointId = await CreateSubscription(home.BrokerId, NewTopic("access"));
        var widgetId = await CreateWidget(operationId, "Switch");
        var dashboardId = await CreateDashboard(deviceId);

        var device = $"{Paths.DevicesPath}/{deviceId}";
        var operation = $"{Paths.OperationsPath}/{operationId}";
        var usedDataPoint = $"{Paths.DataPointsPath}/{usedDataPointId}";
        var freeDataPoint = $"{Paths.DataPointsPath}/{freeDataPointId}";
        var dataPoints = $"{Paths.DataPointsPath}?homeId={home.HomeId}";
        var widget = $"{Paths.WidgetsPath}/{widgetId}";
        var dashboard = $"{Paths.DashboardsPath}/{dashboardId}";
        string[] resources = [device, operation, usedDataPoint, freeDataPoint, dataPoints, widget, dashboard];

        var before = new Dictionary<string, string>();
        foreach (var path in resources)
            before[path] = (await ReadJson(path)).ToJsonString();

        // Act
        List<Answer> answers =
        [
            await Send($"GET {device}", HttpStatusCode.NotFound, Intruder.GetAsync(device)),
            await Send($"PATCH {device}", HttpStatusCode.NotFound, Intruder.PatchAsync(device, Rename("device"))),
            await Send($"DELETE {device}", HttpStatusCode.NotFound, Intruder.DeleteAsync(device)),

            await Send($"GET {operation}", HttpStatusCode.NotFound, Intruder.GetAsync(operation)),
            await Send($"PATCH {operation}", HttpStatusCode.NotFound, Intruder.PatchAsync(operation, Rename("operation"))),
            await Send($"DELETE {operation}", HttpStatusCode.NotFound, Intruder.DeleteAsync(operation)),

            await Send($"GET {usedDataPoint}", HttpStatusCode.NotFound, Intruder.GetAsync(usedDataPoint)),
            await Send($"GET {freeDataPoint}", HttpStatusCode.NotFound, Intruder.GetAsync(freeDataPoint)),
            await Send($"GET {dataPoints}", HttpStatusCode.NotFound, Intruder.GetAsync(dataPoints)),
            await Send($"POST {Paths.DataPointsPath}", HttpStatusCode.NotFound, Intruder.PostAsync(Paths.DataPointsPath, Json(new JsonObject
            {
                ["homeId"] = home.HomeId,
                ["topic"] = NewTopic("access"),
            }))),

            await Send($"GET {widget}", HttpStatusCode.NotFound, Intruder.GetAsync(widget)),
            await Send($"PATCH {widget}", HttpStatusCode.NotFound, Intruder.PatchAsync(widget, Rename("widget"))),
            await Send($"POST {widget}/action", HttpStatusCode.NotFound, Intruder.PostAsync($"{widget}/action", Json(new JsonObject { ["value"] = true }))),
            await Send($"DELETE {widget}", HttpStatusCode.NotFound, Intruder.DeleteAsync(widget)),

            await Send($"GET {dashboard}", HttpStatusCode.NotFound, Intruder.GetAsync(dashboard)),
            await Send($"PATCH {dashboard}", HttpStatusCode.NotFound, Intruder.PatchAsync(dashboard, Rename("dashboard"))),
            await Send($"DELETE {dashboard}", HttpStatusCode.NotFound, Intruder.DeleteAsync(dashboard)),
        ];

        // Assert: every call is refused, and the owner's data is unchanged
        var wrong = answers.Where(answer => answer.Status != answer.Expected).ToList();
        Assert.True(
            wrong.Count == 0,
            string.Join(System.Environment.NewLine, wrong.Select(answer =>
                $"{answer.Call}: expected {(int)answer.Expected} but got {(int)answer.Status}: {answer.Body}")));

        foreach (var path in resources)
            Assert.Equal(before[path], (await ReadJson(path)).ToJsonString());
    }

    // Gives the guest the sharing type, then the guest reads, sends a widget action and renames the
    // device. A device subscribed for this level only gets the message of an allowed action, so a
    // message of an earlier level cannot pass for it. Every failure names the level.
    private async Task CheckLevel(
        Level level,
        string sharingType,
        HttpStatusCode actionStatus,
        HttpStatusCode renameStatus,
        string expectedName)
    {
        var device = $"{Paths.DevicesPath}/{level.DeviceId}";
        await ShareDevice(level.DeviceId, GuestSession, sharingType);

        using var read = await Guest.GetAsync(device);
        await AssertLevelStatus(sharingType, "GET the device", HttpStatusCode.OK, read);

        await using (var mqttDevice = await MqttDevice.Connect(Settings.Mqtt))
        {
            await mqttDevice.Subscribe(level.Topic);

            using var action = await Guest.PostAsync(
                $"{Paths.WidgetsPath}/{level.WidgetId}/action",
                Json(new JsonObject { ["value"] = true }));
            await AssertLevelStatus(sharingType, "POST the widget action", actionStatus, action);

            if (actionStatus == HttpStatusCode.NoContent)
            {
                string payload;
                try
                {
                    payload = await mqttDevice.WaitForMessage(level.Topic, MessageTimeout);
                }
                catch (TimeoutException exception)
                {
                    throw new TimeoutException($"{sharingType}: {exception.Message}", exception);
                }

                Assert.True(payload == TruePayload, $"{sharingType}: the device got '{payload}' but expected '{TruePayload}'.");
            }
        }

        using var rename = await Guest.PatchAsync(device, Json(new JsonObject { ["name"] = level.NewName }));
        await AssertLevelStatus(sharingType, "PATCH the device name", renameStatus, rename);

        var actualName = (await ReadJson(device))["name"]?.GetValue<string>();
        Assert.True(
            actualName == expectedName,
            $"{sharingType}: the owner reads the name '{actualName}' but expected '{expectedName}'.");
    }

    private static async Task AssertLevelStatus(string sharingType, string call, HttpStatusCode expected, HttpResponseMessage response)
    {
        if (response.StatusCode == expected)
            return;

        var body = await response.Content.ReadAsStringAsync();
        Assert.Fail($"{sharingType}: {call} expected {(int)expected} but got {(int)response.StatusCode}: {body}");
    }

    private HttpContent Rename(string kind) => Json(new JsonObject { ["name"] = NewName(kind) });

    private static async Task<Answer> Send(string call, HttpStatusCode expected, Task<HttpResponseMessage> request)
    {
        using var response = await request;
        return new Answer(call, expected, response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    private sealed record Level(Guid DeviceId, Guid WidgetId, string Topic, string NewName);

    private sealed record Answer(string Call, HttpStatusCode Expected, HttpStatusCode Status, string Body);
}
