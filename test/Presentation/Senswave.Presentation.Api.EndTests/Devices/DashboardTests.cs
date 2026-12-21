namespace Senswave.Presentation.Api.EndTests.Devices;

[Trait("Collection", "EnvironmentTests")]
public class DashboardTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    private const string NewIcon = "home-outline";
    private const string GridType = "grid";

    [Fact]
    public async Task Dashboard_Lifecycle()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationId = await CreateBooleanOperation(deviceId);
        var widgetId = await CreateWidget(operationId, "Switch");
        var name = NewName("dashboard");
        var newName = NewName("dashboard");

        // Act: create
        var dashboardId = await CreateDashboard(deviceId, name);

        // Assert: the dashboard reads back as an empty grid
        var dashboard = await ReadJson($"{Paths.DashboardsPath}/{dashboardId}");
        Assert.Equal(name, dashboard["name"]?.GetValue<string>());
        Assert.Equal(DashboardIcon, dashboard["icon"]?.GetValue<string>());
        Assert.Equal(GridType, dashboard["type"]?.GetValue<string>());
        Assert.Equal(DashboardRows, dashboard["configuration"]?["rows"]?.GetValue<int>());
        Assert.Equal(DashboardColumns, dashboard["configuration"]?["columns"]?.GetValue<int>());

        // Assert: both versions of the list show it
        var listed = await ReadItems($"{Paths.DashboardsPath}/display?deviceId={deviceId}");
        Assert.Contains(listed, item => item["id"]?.GetValue<Guid>() == dashboardId && item["name"]?.GetValue<string>() == name);

        var page = await ReadJson($"{Paths.DashboardsPathV2}/display?deviceId={deviceId}&page=1&pageSize=10");
        Assert.Equal(1, page["totalCount"]?.GetValue<int>());
        var listedV2 = Assert.Single(page["items"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(dashboardId, listedV2["id"]?.GetValue<Guid>());
        Assert.Equal(DashboardRows, listedV2["rows"]?.GetValue<int>());
        Assert.Equal(DashboardColumns, listedV2["columns"]?.GetValue<int>());
        Assert.Empty(listedV2["positionedWidgets"]!.AsArray());

        var display = await ReadDisplay(dashboardId);
        Assert.Equal(GridType, display["type"]?.GetValue<string>());
        Assert.Empty(display["configuration"]!["positionedWidgets"]!.AsArray());

        // Act: rename and change the icon
        using var patch = await Owner.PatchAsync(
            $"{Paths.DashboardsPath}/{dashboardId}",
            Json(new JsonObject { ["name"] = newName, ["icon"] = NewIcon }));

        // Assert
        await AssertStatus(HttpStatusCode.NoContent, patch);
        dashboard = await ReadJson($"{Paths.DashboardsPath}/{dashboardId}");
        Assert.Equal(newName, dashboard["name"]?.GetValue<string>());
        Assert.Equal(NewIcon, dashboard["icon"]?.GetValue<string>());

        // Act: put the widget on the dashboard
        using var put = await Owner.PutAsync($"{Paths.DashboardsPath}/{dashboardId}/widgets", Json(new JsonObject
        {
            ["widgetId"] = widgetId,
            ["row"] = 0,
            ["rowSpan"] = 1,
            ["column"] = 0,
            ["columnSpan"] = 2,
        }));

        // Assert: the display shows the widget at its place and with its data
        await AssertStatus(HttpStatusCode.NoContent, put);
        var configuration = (await ReadDisplay(dashboardId))["configuration"]!;
        var positioned = Assert.Single(configuration["positionedWidgets"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(widgetId, positioned["widgetId"]?.GetValue<Guid>());
        Assert.Equal(2, positioned["columnSpan"]?.GetValue<int>());
        var calculated = Assert.Single(configuration["calculatedWidgets"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(widgetId, calculated["id"]?.GetValue<Guid>());
        Assert.Equal("Switch", calculated["type"]?.GetValue<string>());

        // Act: take the widget off the dashboard
        using var remove = await Owner.DeleteAsync($"{Paths.DashboardsPath}/{dashboardId}/widgets/{widgetId}");

        // Assert: the dashboard is empty, the widget still exists
        await AssertStatus(HttpStatusCode.NoContent, remove);
        Assert.Empty((await ReadDisplay(dashboardId))["configuration"]!["positionedWidgets"]!.AsArray());
        await ReadJson($"{Paths.WidgetsPath}/{widgetId}");

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.DashboardsPath}/{dashboardId}");

        // Assert: the dashboard is gone
        await AssertStatus(HttpStatusCode.NoContent, delete);
        using var read = await Owner.GetAsync($"{Paths.DashboardsPath}/{dashboardId}");
        await AssertStatus(HttpStatusCode.NotFound, read);
    }

    private Task<JsonObject> ReadDisplay(Guid dashboardId) => ReadJson($"{Paths.DashboardsPath}/{dashboardId}/display");

    private async Task<List<JsonObject>> ReadItems(string path) =>
        (await ReadJson(path))["items"]!.AsArray().OfType<JsonObject>().ToList();

    private async Task<JsonObject> ReadJson(string path)
    {
        using var response = await Owner.GetAsync(path);
        await AssertStatus(HttpStatusCode.OK, response);

        return await Read<JsonObject>(response);
    }
}
