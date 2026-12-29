using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Dashbaords;

[Trait("Collection", "EndTest")]
public class DisplayDashboardGraphTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task GraphContainsOnlyTheLastValue()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var operationId = await PostNumberOperation(deviceId);

        for (var i = 1; i <= 4; i++)
            await SetOperationValue(operationId, i, now.AddMinutes(-i));

        var graphId = await PostGraph(operationId);
        var dashboardId = await PostDashboard(deviceId);
        await SetWidget(user, dashboardId, graphId, column: 0);

        // Act
        var response = await user.GetAsync($"{Paths.DashboardsPath}/{dashboardId}/display");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dashboard = await response.Content.ReadAsStringAsync();
        Assert.Equal([1], ReadGraph(dashboard, graphId));
    }

    [Fact]
    public async Task WidgetsOfOneOperationEachShowItsLastValue()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        await SetOperationValue(operationId, true);
        var dashboardId = await PostDashboard(deviceId);
        await SetWidget(user, dashboardId, await PostSwitchWidget(operationId), column: 0);
        await SetWidget(user, dashboardId, await PostSwitchWidget(operationId), column: 1);

        // Act
        var response = await user.GetAsync($"{Paths.DashboardsPath}/{dashboardId}/display");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dashboard = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var widgets = dashboard["configuration"]!["calculatedWidgets"]!.AsArray();
        Assert.Equal(2, widgets.Count);
        Assert.All(widgets, widget => Assert.True(
            (widget!["configuration"] ?? widget["Configuration"])!["runtime"]!["value"]!.GetValue<bool>()));
    }

    private Task<Guid> PostGraph(Guid operationId)
        => Tests.CreateTimeSeriesGraphWidget(Factory.CreateClient(), operationId, new JsonObject
        {
            ["displayUnit"] = "%",
            ["initialNumberOfData"] = 100,
            ["displayType"] = "lines"
        });

    private static async Task SetWidget(HttpClient client, Guid dashboardId, Guid widgetId, int column)
    {
        var request = new JsonObject
        {
            ["widgetId"] = widgetId,
            ["row"] = 0,
            ["column"] = column,
            ["rowSpan"] = 1,
            ["columnSpan"] = 1
        };

        var response = await client.PutAsync($"{Paths.DashboardsPath}/{dashboardId}/widgets", request.Serialize());
        response.EnsureSuccessStatusCode();
    }

    private static double[] ReadGraph(string dashboard, Guid widgetId)
    {
        var widgets = JsonNode.Parse(dashboard)!["configuration"]!["calculatedWidgets"]!.AsArray();
        var widget = widgets.Single(x => (x!["id"] ?? x["Id"])!.GetValue<Guid>() == widgetId)!;
        var configuration = (widget["configuration"] ?? widget["Configuration"])!;

        return [.. configuration["runtime"]!["values"]!.AsArray().Select(x => x!["value"]!.GetValue<double>())];
    }
}
