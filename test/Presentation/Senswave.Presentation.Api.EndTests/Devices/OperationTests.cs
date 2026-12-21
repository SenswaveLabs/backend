namespace Senswave.Presentation.Api.EndTests.Devices;

[Trait("Collection", "EnvironmentTests")]
public class OperationTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    // One device home serves the lifecycle and the types, because a device home costs many calls
    // against the rate limit.
    [Fact]
    public async Task Operation_LifecycleAndTypes()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var topic = NewTopic("operation");
        var newName = NewName("operation");

        // Act: create
        var operationId = await CreateBooleanOperation(deviceId, topic);

        // Assert: the operation reads back with its topic, and the device lists it
        var operation = await ReadOperation(operationId);
        Assert.Equal("Boolean", operation["type"]?.GetValue<string>());
        Assert.Equal(topic, operation["topic"]?.GetValue<string>());
        Assert.StartsWith(Settings.RunPrefix, operation["name"]?.GetValue<string>(), StringComparison.Ordinal);
        Assert.True(operation["configuration"]?["isJson"]?.GetValue<bool>());

        using var display = await Owner.GetAsync($"{Paths.OperationsPath}/display?deviceId={deviceId}&page=1&size=10");
        await AssertStatus(HttpStatusCode.OK, display);
        var listed = await Read<JsonObject>(display);
        Assert.Equal(1, listed["totalCount"]?.GetValue<int>());
        Assert.Contains(listed["items"]!.AsArray().OfType<JsonObject>(), item =>
            item["id"]?.GetValue<Guid>() == operationId && item["type"]?.GetValue<string>() == "Boolean");

        // Act: rename
        using var patch = await Owner.PatchAsync(
            $"{Paths.OperationsPath}/{operationId}",
            Json(new JsonObject { ["name"] = newName }));

        // Assert: only the name changes
        await AssertStatus(HttpStatusCode.NoContent, patch);
        var renamed = await ReadOperation(operationId);
        Assert.Equal(newName, renamed["name"]?.GetValue<string>());
        Assert.Equal(topic, renamed["topic"]?.GetValue<string>());
        Assert.True(JsonNode.DeepEquals(operation["configuration"], renamed["configuration"]));

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.OperationsPath}/{operationId}");

        // Assert: the operation is gone
        await AssertStatus(HttpStatusCode.NoContent, delete);
        using var read = await Owner.GetAsync($"{Paths.OperationsPath}/{operationId}");
        await AssertStatus(HttpStatusCode.NotFound, read);

        // Act: the device takes an operation of each type, each with its smallest valid
        // configuration
        var configurations = new Dictionary<string, JsonObject>
        {
            ["Text"] = [],
            ["Number"] = [],
            ["Integer"] = [],
            ["Boolean"] = [],
            ["HexColor"] = [],
            ["Options"] = new JsonObject
            {
                ["options"] = new JsonArray(
                    new JsonObject { ["name"] = "On", ["value"] = "on" },
                    new JsonObject { ["name"] = "Off", ["value"] = "off" }),
            },
        };

        var created = new Dictionary<string, Guid>();
        foreach (var (type, configuration) in configurations)
            created[type] = await CreateOperation(deviceId, type, configuration);

        // Assert
        foreach (var (type, typedOperationId) in created)
            Assert.Equal(type, (await ReadOperation(typedOperationId))["type"]?.GetValue<string>());
    }

    private Task<JsonObject> ReadOperation(Guid operationId) => ReadJson($"{Paths.OperationsPath}/{operationId}");
}
