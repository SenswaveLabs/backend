namespace Senswave.Presentation.Api.EndTests.Devices;

/// <summary>
/// What a guest with each device sharing type and a stranger can do with a device. The API answers
/// 404 when an account lacks the right, and 400 to a stranger who deletes a widget, as the
/// end-to-end tests of the Devices module assert. The guest only reads, acts and renames: a
/// resource that the guest created would belong to another account than the home.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class DeviceAccessTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    private const string TruePayload = "{\"value\":true}";
    private static readonly TimeSpan MessageTimeout = TimeSpan.FromSeconds(30);

    // The home is shared for display only, so the access comes from the device sharing.
    [Theory]
    [InlineData("Display", HttpStatusCode.NotFound, HttpStatusCode.NotFound)]
    [InlineData("Action", HttpStatusCode.NoContent, HttpStatusCode.NotFound)]
    [InlineData("Manage", HttpStatusCode.NoContent, HttpStatusCode.NoContent)]
    public async Task Guest_HasTheAccessOfTheDeviceSharing(string sharingType, HttpStatusCode actionStatus, HttpStatusCode patchStatus)
    {
        // Arrange
        var home = await CreateDeviceHome(startClient: true);
        var name = NewName("device");
        var newName = NewName("device");
        var deviceId = await CreateDevice(home, name);
        var topic = NewTopic("access");
        var operationId = await CreateBooleanOperation(deviceId, topic);
        var widgetId = await CreateWidget(operationId, "Switch");

        await ShareHome(home.HomeId, Fixture.Guest, "Display");
        await ShareDevice(deviceId, Fixture.Guest, sharingType);

        await using var device = await MqttDevice.Connect(Settings.Mqtt);
        await device.Subscribe(topic);

        // Act
        using var read = await Guest.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        using var action = await Guest.PostAsync(
            $"{Paths.WidgetsPath}/{widgetId}/action",
            Json(new JsonObject { ["value"] = true }));
        using var patch = await Guest.PatchAsync(
            $"{Paths.DevicesPath}/{deviceId}",
            Json(new JsonObject { ["name"] = newName }));

        // Assert
        await AssertStatus(HttpStatusCode.OK, read);
        await AssertStatus(actionStatus, action);
        await AssertStatus(patchStatus, patch);

        if (actionStatus == HttpStatusCode.NoContent)
            Assert.Equal(TruePayload, await device.WaitForMessage(topic, MessageTimeout));

        var expectedName = patchStatus == HttpStatusCode.NoContent ? newName : name;
        Assert.Equal(expectedName, (await ReadAsOwner($"{Paths.DevicesPath}/{deviceId}"))["name"]?.GetValue<string>());
    }

    [Fact]
    public async Task Intruder_CannotReachTheDevice()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);
        var widgetId = await CreateWidget(operationId, "Switch");
        var dashboardId = await CreateDashboard(deviceId);

        var device = $"{Paths.DevicesPath}/{deviceId}";
        var operation = $"{Paths.OperationsPath}/{operationId}";
        var widget = $"{Paths.WidgetsPath}/{widgetId}";
        var dashboard = $"{Paths.DashboardsPath}/{dashboardId}";
        string[] resources = [device, operation, widget, dashboard];

        var before = new Dictionary<string, string>();
        foreach (var path in resources)
            before[path] = (await ReadAsOwner(path)).ToJsonString();

        // Act
        List<Answer> answers =
        [
            await Send($"GET {device}", HttpStatusCode.NotFound, Intruder.GetAsync(device)),
            await Send($"PATCH {device}", HttpStatusCode.NotFound, Intruder.PatchAsync(device, Rename("device"))),
            await Send($"DELETE {device}", HttpStatusCode.NotFound, Intruder.DeleteAsync(device)),

            await Send($"GET {operation}", HttpStatusCode.NotFound, Intruder.GetAsync(operation)),
            await Send($"PATCH {operation}", HttpStatusCode.NotFound, Intruder.PatchAsync(operation, Rename("operation"))),
            await Send($"DELETE {operation}", HttpStatusCode.NotFound, Intruder.DeleteAsync(operation)),

            await Send($"GET {widget}", HttpStatusCode.NotFound, Intruder.GetAsync(widget)),
            await Send($"PATCH {widget}", HttpStatusCode.NotFound, Intruder.PatchAsync(widget, Rename("widget"))),
            await Send($"POST {widget}/action", HttpStatusCode.NotFound, Intruder.PostAsync($"{widget}/action", Json(new JsonObject { ["value"] = true }))),
            // The widget delete answers 400 without access.
            await Send($"DELETE {widget}", HttpStatusCode.BadRequest, Intruder.DeleteAsync(widget)),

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
            Assert.Equal(before[path], (await ReadAsOwner(path)).ToJsonString());
    }

    private HttpContent Rename(string kind) => Json(new JsonObject { ["name"] = NewName(kind) });

    private static async Task<Answer> Send(string call, HttpStatusCode expected, Task<HttpResponseMessage> request)
    {
        using var response = await request;
        return new Answer(call, expected, response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    private sealed record Answer(string Call, HttpStatusCode Expected, HttpStatusCode Status, string Body);

    private async Task<JsonObject> ReadAsOwner(string path)
    {
        using var response = await Owner.GetAsync(path);
        await AssertStatus(HttpStatusCode.OK, response);

        return await Read<JsonObject>(response);
    }
}
