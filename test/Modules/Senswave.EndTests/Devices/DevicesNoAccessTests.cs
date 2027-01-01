using System.Text.Json.Nodes;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.EndTests.Devices;

[Trait("Collection", "EndTest")]
public class DevicesNoAccessTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task StrangerGetsTheSameAnswerAsForAMissingResource()
    {
        // Arrange
        var stranger = await CreateIntruder();
        var resources = await PostResources();
        var missing = new Resources(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        foreach (var (name, request) in Requests.SelectMany(x => x.Value))
        {
            // Act
            var foreignResponse = await stranger.SendAsync(request(resources));
            var missingResponse = await stranger.SendAsync(request(missing));

            // Assert
            await NoAccessAssertions.AssertSameNotFound(missingResponse, foreignResponse, name);
        }
    }

    [Theory]
    [InlineData(DisplayPrivilege, new[] { Act, Manage, Own })]
    [InlineData(ActionPrivilege, new[] { Manage, Own })]
    [InlineData(ManagePrivilege, new[] { Own })]
    public async Task GuestWithoutTheRightGetsForbidden(string privilege, string[] refused)
    {
        // Arrange
        var guest = await CreateAdmin();
        var resources = await PostResources();
        await PrepareDeviceSharing(privilege, resources.DeviceId);

        foreach (var (name, request) in refused.SelectMany(right => Requests[right]))
        {
            // Act
            var response = await guest.SendAsync(request(resources));
            var body = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{name}: {response.StatusCode} {body}");
            Assert.Contains("\"AccessDenied\"", body);
        }
    }

    [Fact]
    public async Task GuestWhoDisplaysTheHomeCanNotCreateDevice()
    {
        // Arrange
        var guest = await CreateAdmin();
        var homeId = await PostHome();
        await PrepareHomeSharingForAdmin(homeId, DisplayPrivilege);

        // Act
        var response = await guest.PostAsync(Paths.DevicesPath, NewDevice(homeId));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Contains("\"AccessDenied\"", await response.Content.ReadAsStringAsync());
    }

    private const string Display = "Display";
    private const string Act = "Act";
    private const string Manage = "Manage";
    private const string Own = "Own";
    private const string Home = "Home";

    private static readonly Dictionary<string, (string Name, Func<Resources, HttpRequestMessage> Request)[]> Requests = new()
    {
        [Home] =
        [
            ("list devices", x => Get($"{Paths.DevicesPath}?homeId={x.HomeId}")),
            ("display devices", x => Get($"{Paths.DevicesPath}/display?homeId={x.HomeId}")),
            ("display devices v2", x => Get($"{Paths.DevicesPathV2}/display?homeId={x.HomeId}")),
            ("create device", x => new(HttpMethod.Post, Paths.DevicesPath) { Content = NewDevice(x.HomeId) }),
            ("create data point", x => Send("POST", Paths.DataPointsPath, new JsonObject { ["homeId"] = x.HomeId, ["topic"] = "no/access" })),
            ("list data points", x => Get($"{Paths.DataPointsPath}?homeId={x.HomeId}")),
            ("get free data point", x => Get($"{Paths.DataPointsPath}/{x.FreeDataPointId}"))
        ],
        [Display] =
        [
            ("get device", x => Get($"{Paths.DevicesPath}/{x.DeviceId}")),
            ("get device v2", x => Get($"{Paths.DevicesPathV2}/{x.DeviceId}")),
            ("display device", x => Get($"{Paths.DevicesPath}/{x.DeviceId}/display")),
            ("get operation", x => Get($"{Paths.OperationsPath}/{x.OperationId}")),
            ("get operation v2", x => Get($"{Paths.OperationsPathV2}/{x.OperationId}")),
            ("get used data point", x => Get($"{Paths.DataPointsPath}/{x.UsedDataPointId}")),
            ("display operations", x => Get($"{Paths.OperationsPath}/display?deviceId={x.DeviceId}")),
            ("get widget", x => Get($"{Paths.WidgetsPath}/{x.WidgetId}")),
            ("get widget values", x => Get($"{Paths.WidgetsPath}/{x.WidgetId}/values")),
            ("display widgets", x => Get($"{Paths.WidgetsPath}/display?deviceId={x.DeviceId}")),
            ("display widgets v2", x => Get($"{Paths.WidgetsPathV2}/display?deviceId={x.DeviceId}")),
            ("widget types", x => Get($"{Paths.WidgetsPath}/types?operationId={x.OperationId}")),
            ("get dashboard", x => Get($"{Paths.DashboardsPath}/{x.DashboardId}")),
            ("display dashboard", x => Get($"{Paths.DashboardsPath}/{x.DashboardId}/display")),
            ("display dashboards", x => Get($"{Paths.DashboardsPath}/display?deviceId={x.DeviceId}")),
            ("display dashboards v2", x => Get($"{Paths.DashboardsPathV2}/display?deviceId={x.DeviceId}"))
        ],
        [Act] =
        [
            ("tile action", x => Send("POST", $"{Paths.DevicesPath}/{x.DeviceId}/tile/action", RequestFactory.CreateActionRequest(true))),
            ("widget action", x => Send("POST", $"{Paths.WidgetsPath}/{x.WidgetId}/action", RequestFactory.CreateActionRequest(true)))
        ],
        [Manage] =
        [
            ("update device", x => Send("PATCH", $"{Paths.DevicesPath}/{x.DeviceId}", Rename())),
            ("create operation", x => Send("POST", Paths.OperationsPath, RequestFactory.CreatePostOperation(
                x.DeviceId, "Operation", "Boolean", new JsonObject { ["jsonNames"] = new JsonArray("value"), ["isJson"] = true }, "no/access"))),
            ("update operation", x => Send("PATCH", $"{Paths.OperationsPath}/{x.OperationId}", Rename())),
            ("delete operation", x => Send("DELETE", $"{Paths.OperationsPath}/{x.OperationId}")),
            ("create widget", x => Send("POST", Paths.WidgetsPath, RequestFactory.CreatePostWidget(x.OperationId, "Widget", "Switch", []))),
            ("update widget", x => Send("PATCH", $"{Paths.WidgetsPath}/{x.WidgetId}", Rename())),
            ("widget state", x => Send("PUT", $"{Paths.WidgetsPath}/{x.WidgetId}/state", new JsonObject { ["enabled"] = false })),
            ("delete widget", x => Send("DELETE", $"{Paths.WidgetsPath}/{x.WidgetId}")),
            ("create dashboard", x => Send("POST", Paths.DashboardsPath, NewDashboard(x.DeviceId))),
            ("update dashboard", x => Send("PATCH", $"{Paths.DashboardsPath}/{x.DashboardId}", Rename())),
            ("set dashboard widget", x => Send("PUT", $"{Paths.DashboardsPath}/{x.DashboardId}/widgets", new JsonObject
            {
                ["widgetId"] = x.WidgetId,
                ["row"] = 0,
                ["rowSpan"] = 1,
                ["column"] = 0,
                ["columnSpan"] = 1
            })),
            ("delete dashboard widget", x => Send("DELETE", $"{Paths.DashboardsPath}/{x.DashboardId}/widgets/{x.WidgetId}")),
            ("delete dashboard", x => Send("DELETE", $"{Paths.DashboardsPath}/{x.DashboardId}"))
        ],
        [Own] =
        [
            ("delete device", x => Send("DELETE", $"{Paths.DevicesPath}/{x.DeviceId}")),
            ("list sharings", x => Get($"{Paths.DevicesPath}/sharings?deviceId={x.DeviceId}")),
            ("share device", x => Send("PUT", $"{Paths.DevicesPath}/sharings", RequestFactory.CreatePostDeviceSharing(
                x.DeviceId, DisplayPrivilege, "intruder@gmail.com"))),
            ("delete sharing", x => Send("DELETE", $"{Paths.DevicesPath}/sharings/{x.SharingId}"))
        ]
    };

    private async Task<Resources> PostResources()
    {
        var homeId = await PostHome();
        var brokerId = await PostBroker();
        await PutBrokerForHome(brokerId, homeId);
        await PrepareHomeSharingForAdmin(homeId, DisplayPrivilege);

        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        var usedDataPointId = await GetDataPointId(operationId);
        var freeDataPointId = await PrepareSubscribtion(brokerId);
        var widgetId = await PostSwitchWidget(operationId);
        var dashboardId = await PostDashboard(deviceId);
        await PrepareDeviceSharing(DisplayPrivilege, deviceId);
        var sharingIds = await GetDeviceSharings(await CreateUser(), deviceId);

        return new(homeId, deviceId, operationId, widgetId, dashboardId, sharingIds[0], usedDataPointId, freeDataPointId);
    }

    private async Task<Guid> GetDataPointId(Guid operationId)
    {
        var owner = await CreateUser();
        var response = await owner.GetStringAsync($"{Paths.OperationsPathV2}/{operationId}");
        return JsonNode.Parse(response)!["dataPointId"]!.GetValue<Guid>();
    }

    private static HttpContent NewDevice(Guid homeId)
        => RequestFactory.CreatePostDevice(name: "Guest device", icon: "bulb-outline", homeId: homeId).Serialize();

    private static JsonObject NewDashboard(Guid deviceId) => RequestFactory.CreatePostDashboard(
        deviceId, "Dashboard", "default-icon", new JsonObject { ["rows"] = 6, ["columns"] = 4 });

    private static JsonObject Rename() => new() { ["name"] = "Renamed" };

    private static HttpRequestMessage Get(string path) => new(HttpMethod.Get, path);

    private static HttpRequestMessage Send(string method, string path, JsonObject? body = null)
        => new(new HttpMethod(method), path) { Content = body?.Serialize() };

    private sealed record Resources(
        Guid HomeId,
        Guid DeviceId,
        Guid OperationId,
        Guid WidgetId,
        Guid DashboardId,
        Guid SharingId,
        Guid UsedDataPointId,
        Guid FreeDataPointId);
}
