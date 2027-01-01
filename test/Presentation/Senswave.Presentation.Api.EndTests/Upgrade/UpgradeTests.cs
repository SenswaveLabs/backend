namespace Senswave.Presentation.Api.EndTests.Upgrade;

/// <summary>
/// The two phases of an upgrade check. CI runs the first phase on the published version, replaces
/// the containers with the new version on the same database and runs the second phase. The data of
/// the first phase has to survive. Unlike the other tests, the first phase tracks nothing for
/// deletion: the second phase deletes the data set in the order the API needs, its tracker sweeps
/// what a failed second phase left, and the first phase sweeps what a failed run left.
/// </summary>
[Trait("Collection", "EnvironmentTests")]
public class UpgradeTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    // The two phases are separate runs, and the second one must find the data set on the same
    // accounts, so the roles do not rotate here.
    protected override TestRoles Roles => Fixture.FixedRoles;

    // The two values differ, so a check of the known value proves that the change survived.
    private const string KnownTheme = "highcontrast";
    private const string NeutralTheme = "default";

    private const string DeviceSharingType = "Manage";
    private const string WidgetType = "Switch";
    private const string TileType = "Switch";

    private string HomeName => $"{Settings.UpgradePrefix}home";
    private string RoomName => $"{Settings.UpgradePrefix}room";
    private string NewRoomName => $"{Settings.UpgradePrefix}room-renamed";
    private string BrokerName => $"{Settings.UpgradePrefix}broker";
    private string ClientName => $"{Settings.UpgradePrefix}client";
    private string Topic => $"{Settings.Mqtt.TopicPrefix}upgrade/state";
    private string DeviceName => $"{Settings.UpgradePrefix}device";
    private string NewDeviceName => $"{Settings.UpgradePrefix}device-renamed";
    private string OperationName => $"{Settings.UpgradePrefix}operation";
    private string SharedName => $"{Settings.UpgradePrefix}operation-shared";
    private string WidgetName => $"{Settings.UpgradePrefix}widget";
    private string DashboardName => $"{Settings.UpgradePrefix}dashboard";
    private string OperationTopic => $"{Settings.Mqtt.TopicPrefix}upgrade/switch";
    private string AutomationName => $"{Settings.UpgradePrefix}automation";
    private string SourceName => $"{Settings.UpgradePrefix}automation-source";
    private string TargetName => $"{Settings.UpgradePrefix}automation-target";
    private string SourceTopic => $"{Settings.Mqtt.TopicPrefix}upgrade/automation-source";
    private string TargetTopic => $"{Settings.Mqtt.TopicPrefix}upgrade/automation-target";

    [Fact]
    [Trait("Phase", "BeforeUpgrade")]
    public async Task BeforeUpgrade_CreatesTheDataSet()
    {
        // Arrange: full cleaning, the owner goes first so its homes are gone before the others leave
        // them; the sweep deletes the homes before the brokers they use
        var brokerHost = Settings.Mqtt.UpgradeHostForWorker;
        foreach (var name in new[] { HomeName, RoomName, NewRoomName, BrokerName, ClientName, DeviceName, NewDeviceName, OperationName, SharedName, WidgetName, DashboardName, AutomationName, SourceName, TargetName })
        {
            if (name.Length > MaxNameLength)
                throw new InvalidOperationException($"The name '{name}' is longer than {MaxNameLength} characters. Use a shorter upgrade prefix.");
        }

        foreach (var session in new[] { OwnerSession, GuestSession, IntruderSession })
            await Sweeper.DeleteByPrefix(session.Client, Settings.UpgradePrefix);

        // Act
        using var createHome = await Owner.PostAsync(Paths.HomesPath, Json(new JsonObject
        {
            ["name"] = HomeName,
            ["icon"] = "home-outline",
            ["latitude"] = 50,
            ["longitude"] = 20,
        }));
        var createdHome = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.Created, createHome);
        var homeId = createdHome["id"]!.GetValue<Guid>();

        using var createRoom = await Owner.PostAsync(
            Paths.RoomsPath(homeId),
            Json(new JsonObject { ["name"] = RoomName }));
        var createdRoom = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.Created, createRoom);
        var roomId = createdRoom["id"]!.GetValue<Guid>();

        await ShareHome(homeId, GuestSession, "Display");

        using var setTheme = await Owner.PatchAsync(
            $"{Paths.UsersPath}/settings",
            Json(new JsonObject { ["theme"] = KnownTheme }));
        await Assert.Status(HttpStatusCode.NoContent, setTheme);

        // The client runs only for the widget action below: the second phase starts it itself, on the
        // new version.
        using var createBroker = await Owner.PostAsync(Paths.BrokersPath, Json(new JsonObject
        {
            ["name"] = BrokerName,
            ["url"] = brokerHost,
            ["clientName"] = ClientName,
            ["port"] = Settings.Mqtt.PortForWorker,
            ["protocolVersion"] = "MqttV5",
            ["useTls"] = Settings.Mqtt.UseTls,
            ["username"] = Settings.Mqtt.Username,
            ["password"] = Settings.Mqtt.Password,
        }));
        var createdBroker = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.Created, createBroker);
        var brokerId = createdBroker["id"]!.GetValue<Guid>();

        using var createSubscription = await Owner.PostAsync(
            Paths.SubscribtionsPath(brokerId),
            Json(new JsonObject { ["topic"] = Topic }));
        await Assert.Status(HttpStatusCode.Created, createSubscription);

        using var attach = await Owner.PutAsync(
            $"{Paths.HomesPath}/{homeId}/datasource",
            Json(new JsonObject { ["brokerId"] = brokerId }));
        await Assert.Status(HttpStatusCode.NoContent, attach);

        // A device needs the data source of the home, a device sharing needs the sharing of the home.
        var deviceId = await CreateUpgradeResource(Paths.DevicesPath, new JsonObject
        {
            ["homeId"] = homeId,
            ["roomId"] = roomId,
            ["name"] = DeviceName,
            ["icon"] = DeviceIcon,
        });

        var operationId = await CreateUpgradeResource(Paths.OperationsPath, new JsonObject
        {
            ["deviceId"] = deviceId,
            ["name"] = OperationName,
            ["type"] = "Boolean",
            ["configuration"] = new JsonObject
            {
                ["isJson"] = true,
                ["jsonNames"] = new JsonArray("value"),
            },
            ["topic"] = OperationTopic,
        });

        // Two operations of one device can use one topic, so both have to keep it.
        await CreateUpgradeResource(Paths.OperationsPath, new JsonObject
        {
            ["deviceId"] = deviceId,
            ["name"] = SharedName,
            ["type"] = "Boolean",
            ["configuration"] = new JsonObject
            {
                ["isJson"] = true,
                ["jsonNames"] = new JsonArray("value"),
            },
            ["topic"] = OperationTopic,
        });

        var widgetId = await CreateUpgradeResource(Paths.WidgetsPath, new JsonObject
        {
            ["operationId"] = operationId,
            ["name"] = WidgetName,
            ["type"] = WidgetType,
            ["configuration"] = new JsonObject(),
        });

        var dashboardId = await CreateUpgradeResource(Paths.DashboardsPath, new JsonObject
        {
            ["deviceId"] = deviceId,
            ["name"] = DashboardName,
            ["icon"] = DashboardIcon,
            ["configuration"] = new JsonObject
            {
                ["rows"] = DashboardRows,
                ["columns"] = DashboardColumns,
            },
        });

        using var putWidget = await Owner.PutAsync($"{Paths.DashboardsPath}/{dashboardId}/widgets", Json(new JsonObject
        {
            ["widgetId"] = widgetId,
            ["row"] = 0,
            ["rowSpan"] = 1,
            ["column"] = 0,
            ["columnSpan"] = 1,
        }));
        await Assert.Status(HttpStatusCode.NoContent, putWidget);

        // The tile uses the operation, so the second phase resets it before it deletes the operation.
        using var setTile = await Owner.PatchAsync($"{Paths.DevicesPath}/{deviceId}", Json(new JsonObject
        {
            ["type"] = TileType,
            ["operationId"] = operationId,
        }));
        await Assert.Status(HttpStatusCode.NoContent, setTile);

        await ShareDevice(deviceId, GuestSession, DeviceSharingType);

        // The automation reads a number and sends true to a boolean. The source takes the Unix time of
        // the second phase, so its range is wide. Nothing is published to the source in this phase.
        var sourceId = await CreateUpgradeResource(Paths.OperationsPath, new JsonObject
        {
            ["deviceId"] = deviceId,
            ["name"] = SourceName,
            ["type"] = "Number",
            ["configuration"] = new JsonObject
            {
                ["isJson"] = true,
                ["jsonNames"] = new JsonArray("value"),
                ["decimalSeparator"] = ".",
                ["min"] = 0,
                ["max"] = 4_000_000_000,
            },
            ["topic"] = SourceTopic,
        });

        var targetId = await CreateUpgradeResource(Paths.OperationsPath, new JsonObject
        {
            ["deviceId"] = deviceId,
            ["name"] = TargetName,
            ["type"] = "Boolean",
            ["configuration"] = new JsonObject
            {
                ["isJson"] = true,
                ["jsonNames"] = new JsonArray("value"),
            },
            ["topic"] = TargetTopic,
        });

        await CreateUpgradeResource(Paths.AutomationPath, new JsonObject
        {
            ["homeId"] = homeId,
            ["name"] = AutomationName,
            ["icon"] = "gear",
            ["triggers"] = new JsonArray(OperationTrigger(sourceId)),
            ["conditions"] = new JsonArray(),
            ["results"] = new JsonArray(OperationResult(targetId, true)),
        });

        // The operation stores the value of the action, so the second phase finds a stored value.
        await StartClient(brokerId);
        using var action = await Owner.PostAsync(
            $"{Paths.WidgetsPath}/{widgetId}/action",
            Json(new JsonObject { ["value"] = false }));
        await Assert.Status(HttpStatusCode.NoContent, action);
        await WaitForTileValue(deviceId, JsonValueKind.False);
        await StopClient(brokerId);

        // Assert
        using var read = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        var home = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, read);
        Assert.Equal(HomeName, home["name"]?.GetValue<string>());
        Assert.Equal(brokerId, home["dataSource"]?["id"]?.GetValue<Guid>());
        Assert.Contains(await ReadRoomNames(homeId), name => name == RoomName);
        Assert.Equal(KnownTheme, await ReadTheme());
        Assert.Contains(Topic, await ReadTopics(Paths.SubscribtionsPathV2(brokerId)));
        Assert.Equal(DeviceSharingType, (await FindGuestDeviceSharing(deviceId))["sharingType"]?.GetValue<string>());
    }

    [Fact]
    [Trait("Phase", "AfterUpgrade")]
    public async Task AfterUpgrade_TheDataSetSurvived()
    {
        // Arrange
        var brokerHost = Settings.Mqtt.UpgradeHostForWorker;
        var homeId = await FindHomeId(Paths.HomesPath);
        var brokerId = await FindBrokerId();

        // The neutral value is set even when an assertion below fails.
        Tracker.Add("restore user settings", async () =>
        {
            using var restore = await Owner.PatchAsync(
                $"{Paths.UsersPath}/settings",
                Json(new JsonObject { ["theme"] = NeutralTheme }));
            await Assert.Status(HttpStatusCode.NoContent, restore);
        });

        // When an assertion fails, the sweep deletes what is left of the data set: the devices with
        // their operations, widgets and dashboards, the home, and the broker after its client stops.
        // After a successful run it finds nothing.
        Tracker.Add("the upgrade data set", () => Sweeper.DeleteByPrefix(Owner, Settings.UpgradePrefix));

        // Assert: both versions of the API list the home, the room and the sharing are there
        Assert.Equal(homeId, await FindHomeId(Paths.HomesPathV2));
        using var read = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        var home = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, read);
        Assert.Equal(brokerId, home["dataSource"]?["id"]?.GetValue<Guid>());
        Assert.Contains(await ReadRoomNames(homeId), name => name == RoomName);
        Assert.NotNull(await FindSharing(homeId, GuestSession.Account.Email));

        // Assert: the guest reads the home, the intruder cannot reach it (the API answers 404)
        using var guestRead = await Guest.GetAsync($"{Paths.HomesPath}/{homeId}");
        await Assert.Status(HttpStatusCode.OK, guestRead);
        using var intruderRead = await Intruder.GetAsync($"{Paths.HomesPath}/{homeId}");
        await Assert.Status(HttpStatusCode.NotFound, intruderRead);

        // Assert: the setting of the first phase is still there
        Assert.Equal(KnownTheme, await ReadTheme());

        // Assert: the broker reads with its address, both versions list its subscription
        using var readBroker = await Owner.GetAsync($"{Paths.BrokersPath}/{brokerId}");
        var broker = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, readBroker);
        Assert.Equal(brokerHost, broker["url"]?.GetValue<string>());
        Assert.Equal(Settings.Mqtt.PortForWorker, broker["port"]?.GetValue<int>());
        Assert.Contains(Topic, await ReadTopics(Paths.SubscribtionsPath(brokerId)));
        Assert.Contains(Topic, await ReadTopics(Paths.SubscribtionsPathV2(brokerId)));

        // Assert: the device, its operation, widget, dashboard and the guest's sharing, in every
        // version the API has
        var roomId = await FindRoomId(homeId, RoomName);
        var deviceId = await FindDevice(homeId, roomId);
        var operationId = await FindOperation(deviceId, OperationName, "Boolean", OperationTopic);
        var sharedId = await FindOperation(deviceId, SharedName, "Boolean", OperationTopic);
        var widgetId = await FindWidget(deviceId, operationId);
        var dashboardId = await FindDashboard(deviceId, widgetId);
        var sourceId = await FindOperation(deviceId, SourceName, "Number", SourceTopic);
        var targetId = await FindOperation(deviceId, TargetName, "Boolean", TargetTopic);
        var automationId = await FindAutomation(homeId, sourceId, targetId);

        // Assert: v2 gives the data point of each operation of the old version, and the two
        // operations on one topic share it
        var dataPointId = await ReadDataPointId(operationId);
        Assert.Equal(dataPointId, await ReadDataPointId(sharedId));
        Guid[] dataPointIds = [dataPointId, await ReadDataPointId(sourceId), await ReadDataPointId(targetId)];
        Assert.Equal(dataPointIds.Length, dataPointIds.Distinct().Count());

        // Assert: a data point that operations use gives its topic and the device, and a data point
        // that no operation uses gives no device
        await AssertDataPoint(dataPointId, OperationTopic, brokerId, deviceId);
        await AssertDataPoint(await FindSubscriptionId(brokerId, Topic), Topic, brokerId, null);

        // Assert: the list of the home has all four data points, and only the free one has no device
        var devicesByTopic = (await ReadItems($"{Paths.DataPointsPath}?homeId={homeId}"))
            .ToDictionary(item => item["topic"]!.GetValue<string>(), item => item["deviceId"]?.GetValue<Guid>());
        Assert.Equal(
            new Dictionary<string, Guid?>
            {
                [Topic] = null,
                [OperationTopic] = deviceId,
                [SourceTopic] = deviceId,
                [TargetTopic] = deviceId
            },
            devicesByTopic);

        var guestSharing = await FindGuestDeviceSharing(deviceId);
        Assert.Equal(DeviceSharingType, guestSharing["sharingType"]?.GetValue<string>());
        Assert.NotNull(guestSharing["sharingId"]?.GetValue<Guid?>());
        using var guestDevice = await Guest.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        await Assert.Status(HttpStatusCode.OK, guestDevice);

        // Assert: the displays show the tile of the device with the value that the old version stored,
        // and the widget at its place. No message was sent on the new version yet.
        var deviceDisplay = await ReadJson($"{Paths.DevicesPath}/{deviceId}/display");
        Assert.Equal(DeviceName, deviceDisplay["name"]?.GetValue<string>());
        Assert.Equal(TileType, deviceDisplay["tile"]?["type"]?.GetValue<string>());
        Assert.Equal(JsonValueKind.False, deviceDisplay["tile"]?["value"]?.GetValueKind());

        var dashboardDisplay = (await ReadJson($"{Paths.DashboardsPath}/{dashboardId}/display"))["configuration"]!;
        var positioned = Assert.Single(dashboardDisplay["positionedWidgets"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(widgetId, positioned["widgetId"]?.GetValue<Guid>());
        Assert.Equal(0, positioned["row"]?.GetValue<int>());
        Assert.Equal(0, positioned["column"]?.GetValue<int>());
        Assert.Equal(1, positioned["rowSpan"]?.GetValue<int>());
        Assert.Equal(1, positioned["columnSpan"]?.GetValue<int>());
        var calculated = Assert.Single(dashboardDisplay["calculatedWidgets"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(widgetId, calculated["id"]?.GetValue<Guid>());
        Assert.Equal(WidgetType, calculated["type"]?.GetValue<string>());

        // Act: the guest renames the device. The home sharing gives the guest display only, so the
        // rename works only through the Manage device sharing of the old version.
        using var guestRename = await Guest.PatchAsync(
            $"{Paths.DevicesPath}/{deviceId}",
            Json(new JsonObject { ["name"] = NewDeviceName }));

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, guestRename);
        Assert.Equal(NewDeviceName, (await ReadJson($"{Paths.DevicesPath}/{deviceId}"))["name"]?.GetValue<string>());

        // Act: the new worker connects with the broker that the old version wrote, and the widget
        // of the old version sends a value to the device. StartClient waits until the status says
        // connected.
        await StartClientAndWaitForSubscriptions(brokerId);
        await using (var mqttDevice = await MqttDevice.Connect(Settings.Mqtt))
        {
            await mqttDevice.Subscribe(OperationTopic);

            using var action = await Owner.PostAsync(
                $"{Paths.WidgetsPath}/{widgetId}/action",
                Json(new JsonObject { ["value"] = true }));

            // Assert
            await Assert.Status(HttpStatusCode.NoContent, action);
            Assert.Equal(TruePayload, await mqttDevice.WaitForMessage(OperationTopic, MessageTimeout));
        }

        // Act: a value that the trigger has never seen runs the automation of the old version. The
        // Unix time in seconds differs from every value an earlier run could have stored.
        await using (var automationDevice = await MqttDevice.Connect(Settings.Mqtt))
        {
            await automationDevice.Subscribe(TargetTopic);
            var value = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            await automationDevice.Publish(SourceTopic, $"{{\"value\":{value}}}");

            // Assert
            var message = await automationDevice.WaitForMessage(TargetTopic, MessageTimeout);
            Assert.True(JsonNode.DeepEquals(JsonNode.Parse(TruePayload), JsonNode.Parse(message)), $"The target got '{message}'.");
        }

        Assert.NotNull((await ReadAutomation(automationId))["lastTriggeredAtUtc"]);

        // Assert: the tile of the old version shows the value that the action stored
        await WaitForTileValue(deviceId, JsonValueKind.True);

        await StopClient(brokerId);

        // Act: edit the room
        using var rename = await Owner.PatchAsync(
            Paths.RoomPath(homeId, roomId),
            Json(new JsonObject { ["name"] = NewRoomName }));

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, rename);
        using var renamed = await Owner.GetAsync(Paths.RoomPath(homeId, roomId));
        var room = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, renamed);
        Assert.Equal(NewRoomName, room["name"]?.GetValue<string>());

        // Act: delete the devices part from the bottom up. The API refuses to delete an operation
        // with a widget or a tile, and a device with an operation or a dashboard, and it keeps the
        // devices of a deleted home. The device sharing goes with the device.
        using (var resetTile = await Owner.PatchAsync(
            $"{Paths.DevicesPath}/{deviceId}",
            Json(new JsonObject { ["type"] = "Default" })))
        {
            await Assert.Status(HttpStatusCode.NoContent, resetTile);
        }

        // The API keeps the automations of a deleted home, so the automation goes first.
        await DeleteUpgradeResource($"{Paths.AutomationPath}/{automationId}");
        await DeleteUpgradeResource($"{Paths.OperationsPath}/{sourceId}");
        await DeleteUpgradeResource($"{Paths.OperationsPath}/{targetId}");
        await DeleteUpgradeResource($"{Paths.DashboardsPath}/{dashboardId}");
        await DeleteUpgradeResource($"{Paths.WidgetsPath}/{widgetId}");
        await DeleteUpgradeResource($"{Paths.OperationsPath}/{operationId}");

        // The other operation still uses the topic, so it stays.
        await FindOperation(deviceId, SharedName, "Boolean", OperationTopic);
        await DeleteUpgradeResource($"{Paths.OperationsPath}/{sharedId}");
        await DeleteUpgradeResource($"{Paths.DevicesPath}/{deviceId}");

        // Assert
        using var readDeletedDevice = await Owner.GetAsync($"{Paths.DevicesPath}/{deviceId}");
        await Assert.Status(HttpStatusCode.NotFound, readDeletedDevice);

        // Act: delete the home
        using var delete = await Owner.DeleteAsync($"{Paths.HomesPath}/{homeId}");

        // Assert: the API answers 404 for a deleted home
        await Assert.Status(HttpStatusCode.NoContent, delete);
        using var readDeleted = await Owner.GetAsync($"{Paths.HomesPath}/{homeId}");
        await Assert.Status(HttpStatusCode.NotFound, readDeleted);

        // Act: delete the broker, which the API allows only when no home uses it
        using var deleteBroker = await Owner.DeleteAsync($"{Paths.BrokersPath}/{brokerId}");

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, deleteBroker);
        using var readDeletedBroker = await Owner.GetAsync($"{Paths.BrokersPath}/{brokerId}");
        await Assert.Status(HttpStatusCode.NotFound, readDeletedBroker);
    }

    // The first phase creates without the tracker: the data set has to stay for the second phase.
    private async Task<Guid> CreateUpgradeResource(string path, JsonObject body)
    {
        using var response = await Owner.PostAsync(path, Json(body));
        return (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.Created, response))["id"]!.GetValue<Guid>();
    }

    private async Task DeleteUpgradeResource(string path)
    {
        using var response = await Owner.DeleteAsync(path);
        await Assert.Status(HttpStatusCode.NoContent, response);
    }

    // The list finds the device, then both versions read it and both versions of the display list
    // show it.
    private async Task<Guid> FindDevice(Guid homeId, Guid roomId)
    {
        var listed = await ReadItems($"{Paths.DevicesPath}?homeId={homeId}&page=1&size=10");
        var item = listed.FirstOrDefault(item => item["name"]?.GetValue<string>() == DeviceName);
        Assert.True(item is not null, $"Home {homeId} has no device '{DeviceName}'.");
        var deviceId = item["id"]!.GetValue<Guid>();

        var device = await ReadJson($"{Paths.DevicesPath}/{deviceId}");
        Assert.Equal(DeviceName, device["name"]?.GetValue<string>());
        Assert.Equal(DeviceIcon, device["icon"]?.GetValue<string>());
        Assert.Equal(roomId, device["roomId"]?.GetValue<Guid>());

        var deviceV2 = await ReadJson($"{Paths.DevicesPathV2}/{deviceId}");
        Assert.Equal(DeviceName, deviceV2["name"]?.GetValue<string>());
        Assert.Equal(homeId, deviceV2["home"]?["id"]?.GetValue<Guid>());
        Assert.Equal(roomId, deviceV2["room"]?["id"]?.GetValue<Guid>());

        var displayed = await ReadItems($"{Paths.DevicesPath}/display?homeId={homeId}&page=1&size=10");
        Assert.Contains(displayed, item => item["id"]?.GetValue<Guid>() == deviceId);
        var displayedV2 = await ReadItems($"{Paths.DevicesPathV2}/display?homeId={homeId}&page=1&size=10");
        Assert.Contains(displayedV2, item => item["id"]?.GetValue<Guid>() == deviceId);

        return deviceId;
    }

    private Task WaitForTileValue(Guid deviceId, JsonValueKind expected) => Poll.Until(
        async () => (await ReadJson($"{Paths.DevicesPath}/{deviceId}/display"))["tile"]?["value"]?.GetValueKind() == expected,
        MessageTimeout,
        $"the tile of device {deviceId} to show {expected}");

    private async Task<Guid> FindOperation(Guid deviceId, string name, string type, string topic)
    {
        var listed = await ReadItems($"{Paths.OperationsPath}/display?deviceId={deviceId}&page=1&size=10");
        var item = listed.FirstOrDefault(item => item["name"]?.GetValue<string>() == name);
        Assert.True(item is not null, $"Device {deviceId} has no operation '{name}'.");
        var operationId = item["id"]!.GetValue<Guid>();

        var operation = await ReadJson($"{Paths.OperationsPath}/{operationId}");
        Assert.Equal(type, operation["type"]?.GetValue<string>());
        Assert.Equal(topic, operation["topic"]?.GetValue<string>());

        return operationId;
    }

    private async Task<Guid> ReadDataPointId(Guid operationId)
        => (await ReadJson($"{Paths.OperationsPathV2}/{operationId}"))["dataPointId"]!.GetValue<Guid>();

    private async Task<Guid> FindSubscriptionId(Guid brokerId, string topic)
    {
        var subscription = (await ReadItems(Paths.SubscribtionsPathV2(brokerId)))
            .FirstOrDefault(item => item["topic"]?.GetValue<string>() == topic);
        Assert.True(subscription is not null, $"Broker {brokerId} has no subscription of '{topic}'.");

        return subscription["id"]!.GetValue<Guid>();
    }

    private async Task AssertDataPoint(Guid dataPointId, string topic, Guid brokerId, Guid? deviceId)
    {
        var dataPoint = await ReadJson($"{Paths.DataPointsPath}/{dataPointId}");
        Assert.Equal(dataPointId, dataPoint["id"]?.GetValue<Guid>());
        Assert.Equal(topic, dataPoint["topic"]?.GetValue<string>());
        Assert.Equal(brokerId, dataPoint["dataSourceId"]?.GetValue<Guid>());
        Assert.Equal(deviceId, dataPoint["deviceId"]?.GetValue<Guid>());
    }

    // The display of the home lists the automation; it is enabled and keeps its trigger and result.
    private async Task<Guid> FindAutomation(Guid homeId, Guid sourceId, Guid targetId)
    {
        var listed = await ReadItems($"{Paths.AutomationPath}/display?homeId={homeId}");
        var item = listed.FirstOrDefault(item => item["name"]?.GetValue<string>() == AutomationName);
        Assert.True(item is not null, $"Home {homeId} has no automation '{AutomationName}'.");
        var automationId = item["id"]!.GetValue<Guid>();

        var automation = await ReadAutomation(automationId);
        Assert.True(automation["isEnabled"]?.GetValue<bool>());
        Assert.Equal(sourceId, Assert.Single(automation["triggers"]!.AsArray().OfType<JsonObject>())["operationId"]?.GetValue<Guid>());
        var result = Assert.Single(automation["results"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(targetId, result["operationId"]?.GetValue<Guid>());
        Assert.True(result["configuration"]?["value"]?.GetValue<bool>());

        return automationId;
    }

    // Version 1 lists the widgets under their operation, version 2 in a flat page.
    private async Task<Guid> FindWidget(Guid deviceId, Guid operationId)
    {
        var groups = await ReadItems($"{Paths.WidgetsPath}/display?deviceId={deviceId}");
        var group = groups.FirstOrDefault(group => group["operation"]?["id"]?.GetValue<Guid>() == operationId);
        Assert.True(group is not null, $"Device {deviceId} lists no widgets of operation {operationId}.");
        var item = group["widgets"]!.AsArray().OfType<JsonObject>()
            .FirstOrDefault(item => item["name"]?.GetValue<string>() == WidgetName);
        Assert.True(item is not null, $"Operation {operationId} has no widget '{WidgetName}'.");
        var widgetId = item["id"]!.GetValue<Guid>();

        var listedV2 = await ReadItems($"{Paths.WidgetsPathV2}/display?deviceId={deviceId}&page=1&pageSize=10");
        Assert.Contains(listedV2, item => item["id"]?.GetValue<Guid>() == widgetId);

        var widget = await ReadJson($"{Paths.WidgetsPath}/{widgetId}");
        Assert.Equal(operationId, widget["operationId"]?.GetValue<Guid>());
        Assert.Equal(WidgetType, widget["type"]?.GetValue<string>());
        Assert.True(widget["enabled"]?.GetValue<bool>());

        return widgetId;
    }

    private async Task<Guid> FindDashboard(Guid deviceId, Guid widgetId)
    {
        var listed = await ReadItems($"{Paths.DashboardsPath}/display?deviceId={deviceId}");
        var item = listed.FirstOrDefault(item => item["name"]?.GetValue<string>() == DashboardName);
        Assert.True(item is not null, $"Device {deviceId} has no dashboard '{DashboardName}'.");
        var dashboardId = item["id"]!.GetValue<Guid>();

        var listedV2 = await ReadItems($"{Paths.DashboardsPathV2}/display?deviceId={deviceId}");
        Assert.True(
            listedV2.Any(item => item["id"]?.GetValue<Guid>() == dashboardId),
            $"Version 2 does not list dashboard {dashboardId}.");

        var dashboard = await ReadJson($"{Paths.DashboardsPath}/{dashboardId}");
        Assert.Equal(DashboardRows, dashboard["configuration"]?["rows"]?.GetValue<int>());
        Assert.Contains(dashboard["configuration"]!["positionedWidgets"]!.AsArray().OfType<JsonObject>(), positioned =>
            positioned["widgetId"]?.GetValue<Guid>() == widgetId);

        return dashboardId;
    }

    private async Task<JsonObject> FindGuestDeviceSharing(Guid deviceId)
    {
        var items = await ReadItems($"{Paths.DevicesPath}/sharings?deviceId={deviceId}");
        var guest = items.FirstOrDefault(item => string.Equals(
            item["friendEmail"]?.GetValue<string>(), GuestSession.Account.Email, StringComparison.OrdinalIgnoreCase));
        Assert.True(guest is not null, $"The sharings of device {deviceId} do not list {GuestSession.Account.Email}.");

        return guest;
    }

    // The API allows one broker for each address, and this broker stays while the other tests run.
    private async Task<Guid> FindBrokerId()
    {
        // Version 2 answers an empty list when the account has no broker.
        using var response = await Owner.GetAsync($"{Paths.BrokersPathV2}?page=1&size=100");
        var broker = (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response))["items"]!.AsArray()
            .OfType<JsonObject>()
            .FirstOrDefault(item => item["name"]?.GetValue<string>() == BrokerName);

        Assert.True(broker is not null, "The broker of the upgrade data set is missing. Run the tests with Phase=BeforeUpgrade first.");
        return broker["id"]!.GetValue<Guid>();
    }

    private async Task<IReadOnlyList<string?>> ReadTopics(string path)
    {
        using var response = await Owner.GetAsync(path);
        return (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response))["items"]!.AsArray()
            .OfType<JsonObject>()
            .Select(item => item["topic"]?.GetValue<string>())
            .ToList();
    }

    private async Task<Guid> FindHomeId(string listPath)
    {
        using var response = await Owner.GetAsync($"{listPath}?page=1&size=100");

        // The API answers 404 when the account has no home.
        if (response.StatusCode != HttpStatusCode.NotFound)
        {
            var home = (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response))["items"]!.AsArray()
                .OfType<JsonObject>()
                .FirstOrDefault(item => item["name"]?.GetValue<string>() == HomeName);

            if (home is not null)
                return home["id"]!.GetValue<Guid>();
        }

        Assert.Fail("The upgrade data set is missing. Run the tests with Phase=BeforeUpgrade first.");
        return Guid.Empty;
    }

    private async Task<IReadOnlyList<JsonObject>> ReadRooms(Guid homeId)
    {
        using var response = await Owner.GetAsync($"{Paths.RoomsPath(homeId)}/display");
        var list = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response);
        return list["items"]!.AsArray().OfType<JsonObject>().ToList();
    }

    private async Task<IReadOnlyList<string?>> ReadRoomNames(Guid homeId) =>
        (await ReadRooms(homeId)).Select(room => room["name"]?.GetValue<string>()).ToList();

    private async Task<Guid> FindRoomId(Guid homeId, string name)
    {
        var room = (await ReadRooms(homeId)).FirstOrDefault(item => item["name"]?.GetValue<string>() == name);
        Assert.True(room is not null, $"Home {homeId} has no room '{name}'.");

        return room["id"]!.GetValue<Guid>();
    }

    private async Task<string?> ReadTheme()
    {
        using var response = await Owner.GetAsync(Paths.UsersPath);
        return (await Assert.StatusAndBody<JsonObject>(HttpStatusCode.OK, response))["theme"]?.GetValue<string>();
    }
}
