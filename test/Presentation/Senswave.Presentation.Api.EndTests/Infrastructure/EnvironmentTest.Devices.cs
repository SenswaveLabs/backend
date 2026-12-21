namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Helpers for devices, operations, widgets and dashboards. The API does not delete the devices of
/// a home together with the home, so each of them has its own entry in <see cref="Tracker"/>.
/// </summary>
public abstract partial class EnvironmentTest
{
    protected const string DeviceIcon = "bulb-outline";
    protected const string DashboardIcon = "grid-outline";
    protected const int DashboardRows = 6;
    protected const int DashboardColumns = 4;

    /// <summary>
    /// A home with a room and a test broker attached; the client of the broker is started when asked.
    /// </summary>
    /// <remarks>
    /// The broker is created first, so the tracker deletes it last: after the home is gone no home
    /// uses the broker, and its delete works even when a device of the home could not be deleted.
    /// The tracker stops a running client before it deletes the broker.
    /// </remarks>
    protected async Task<DeviceHome> CreateDeviceHome(bool startClient = false)
    {
        var brokerId = await CreateBroker();
        var homeId = await CreateHome();
        var roomId = await CreateRoom(homeId);
        await AttachBroker(homeId, brokerId);

        if (startClient)
            await StartClient(brokerId);

        return new DeviceHome(homeId, roomId, brokerId);
    }

    /// <summary>
    /// Creates a device of the owner in the room of the home and registers its delete in
    /// <see cref="Tracker"/>. The API refuses to delete a device that still has operations or
    /// dashboards, so create those after the device: the tracker deletes them first.
    /// </summary>
    protected async Task<Guid> CreateDevice(DeviceHome home, string? name = null)
    {
        using var response = await Owner.PostAsync(Paths.DevicesPath, Json(new JsonObject
        {
            ["homeId"] = home.HomeId,
            ["roomId"] = home.RoomId,
            ["name"] = name ?? NewName("device"),
            ["icon"] = DeviceIcon,
        }));

        await AssertStatus(HttpStatusCode.Created, response);
        var deviceId = (await Read<JsonObject>(response))["id"]!.GetValue<Guid>();

        Tracker.Add($"device {deviceId}", () => DeleteIfPresent(Owner, $"{Paths.DevicesPath}/{deviceId}"));
        return deviceId;
    }

    /// <summary>
    /// Creates an operation of the device on <paramref name="topic"/>, or on a new topic, and
    /// registers its delete in <see cref="Tracker"/>. The API creates a subscription of the topic on
    /// the broker of the home; it goes away with the data source of the home.
    /// </summary>
    protected async Task<Guid> CreateOperation(Guid deviceId, string type, JsonObject configuration, string? topic = null)
    {
        using var response = await Owner.PostAsync(Paths.OperationsPath, Json(new JsonObject
        {
            ["deviceId"] = deviceId,
            ["name"] = NewName("operation"),
            ["type"] = type,
            ["configuration"] = configuration,
            ["topic"] = topic ?? NewTopic("operation"),
        }));

        await AssertStatus(HttpStatusCode.Created, response);
        var operationId = (await Read<JsonObject>(response))["id"]!.GetValue<Guid>();

        Tracker.Add($"operation {operationId}", () => DeleteIfPresent(Owner, $"{Paths.OperationsPath}/{operationId}"));
        return operationId;
    }

    /// <summary>
    /// A boolean operation whose messages are JSON with the value under <c>value</c>, for example
    /// <c>{"value":true}</c>.
    /// </summary>
    protected Task<Guid> CreateBooleanOperation(Guid deviceId, string? topic = null) =>
        CreateOperation(deviceId, "Boolean", BooleanConfiguration(), topic);

    /// <summary>
    /// A number operation from -1000 to 1000 whose messages are JSON with the value under
    /// <c>value</c>, for example <c>{"value":21.5}</c>.
    /// </summary>
    protected Task<Guid> CreateNumberOperation(Guid deviceId, string? topic = null) =>
        CreateOperation(deviceId, "Number", NumberConfiguration(), topic);

    /// <summary>
    /// Creates a widget of <paramref name="type"/> on the operation and registers its delete in
    /// <see cref="Tracker"/>. The API refuses to delete an operation that has a widget, so create
    /// the widget after its operation: the tracker deletes it first.
    /// </summary>
    protected async Task<Guid> CreateWidget(Guid operationId, string type, JsonObject? configuration = null)
    {
        using var response = await Owner.PostAsync(Paths.WidgetsPath, Json(new JsonObject
        {
            ["operationId"] = operationId,
            ["name"] = NewName("widget"),
            ["type"] = type,
            ["configuration"] = configuration ?? [],
        }));

        await AssertStatus(HttpStatusCode.Created, response);
        var widgetId = (await Read<JsonObject>(response))["id"]!.GetValue<Guid>();

        Tracker.Add($"widget {widgetId}", () => DeleteIfPresent(Owner, $"{Paths.WidgetsPath}/{widgetId}"));
        return widgetId;
    }

    /// <summary>
    /// Creates an empty grid dashboard of <see cref="DashboardRows"/> by <see cref="DashboardColumns"/>
    /// on the device and registers its delete in <see cref="Tracker"/>. The API refuses to delete a
    /// device that has a dashboard, so create the dashboard after its device.
    /// </summary>
    protected async Task<Guid> CreateDashboard(Guid deviceId, string? name = null)
    {
        using var response = await Owner.PostAsync(Paths.DashboardsPath, Json(new JsonObject
        {
            ["deviceId"] = deviceId,
            ["name"] = name ?? NewName("dashboard"),
            ["icon"] = DashboardIcon,
            ["configuration"] = new JsonObject
            {
                ["rows"] = DashboardRows,
                ["columns"] = DashboardColumns,
            },
        }));

        await AssertStatus(HttpStatusCode.Created, response);
        var dashboardId = (await Read<JsonObject>(response))["id"]!.GetValue<Guid>();

        Tracker.Add($"dashboard {dashboardId}", () => DeleteIfPresent(Owner, $"{Paths.DashboardsPath}/{dashboardId}"));
        return dashboardId;
    }

    private static JsonObject BooleanConfiguration() => new()
    {
        ["isJson"] = true,
        ["jsonNames"] = new JsonArray("value"),
    };

    private static JsonObject NumberConfiguration() => new()
    {
        ["isJson"] = true,
        ["jsonNames"] = new JsonArray("value"),
        ["decimalSeparator"] = ".",
        ["min"] = -1000,
        ["max"] = 1000,
    };
}
