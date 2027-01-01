namespace Senswave.Presentation.Api.EndTests.Homes;

[Trait("Collection", "EnvironmentTests")]
public class HomeTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task Home_Lifecycle()
    {
        // Arrange
        var name = NewName("home");
        var newName = NewName("home");

        // Act: create
        var homeId = await CreateHome(name: name);

        // Assert: the home and both lists show it
        Assert.Equal(name, await ReadName(homeId));
        Assert.Contains(homeId, await ListedHomeIds(Paths.HomesPath));
        Assert.Contains(homeId, await ListedHomeIds(Paths.HomesPathV2));

        // Act: rename
        using var patch = await Owner.PatchAsync($"{Paths.HomesPath}/{homeId}", Json(new JsonObject { ["name"] = newName }));

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, patch);
        Assert.Equal(newName, await ReadName(homeId));

        // Act: the current home is computed from the homes of the account; it stores nothing
        using var current = await Owner.GetAsync($"{Paths.HomesPath}/current");

        // Assert
        await Assert.Status(HttpStatusCode.OK, current);

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.HomesPath}/{homeId}");

        // Assert: the API answers 404 for a deleted home
        await Assert.Status(HttpStatusCode.NoContent, delete);
        using var read = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        await Assert.Status(HttpStatusCode.NotFound, read);
    }

    [Fact]
    public async Task Home_DeleteWithADeviceAndAnAutomation()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);
        var automationId = await CreateAutomation(
            home.HomeId, [operationId], [BooleanCondition(operationId, true)], [OperationResult(operationId, false)]);

        // Act
        using var delete = await Owner.DeleteAsync($"{Paths.HomesPath}/{home.HomeId}");

        // Assert: the home and everything in it are gone
        await Assert.Status(HttpStatusCode.NoContent, delete);

        foreach (var path in new[]
        {
            $"{Paths.HomesPath}/{home.HomeId}",
            Paths.RoomPath(home.HomeId, home.RoomId),
            $"{Paths.DevicesPath}/{deviceId}",
            $"{Paths.OperationsPath}/{operationId}",
            $"{Paths.AutomationPath}/{automationId}",
        })
        {
            using var read = await Owner.GetAsync(path);
            await Assert.Status(HttpStatusCode.NotFound, read);
        }
    }

    [Fact]
    public async Task HomeIcons_AreListed()
    {
        // Act
        using var response = await Owner.GetAsync($"{Paths.HomesPath}/icons");

        // Assert
        Assert.NotEmpty(await Assert.StatusAndBody<JsonArray>(HttpStatusCode.OK, response));
    }

    private async Task<string?> ReadName(Guid homeId)
    {
        using var response = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        return (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response))["name"]?.GetValue<string>();
    }

    private async Task<IReadOnlyList<Guid>> ListedHomeIds(string path)
    {
        using var response = await Owner.GetAsync(path);
        return (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response))["items"]!.AsArray()
            .Select(item => item!["id"]!.GetValue<Guid>())
            .ToList();
    }
}
