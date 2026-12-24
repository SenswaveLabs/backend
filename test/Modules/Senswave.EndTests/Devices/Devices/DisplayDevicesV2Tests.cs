using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Devices;

[Trait("Collection", "EndTest")]
public class DisplayDevicesV2Tests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await Arrange();

        // Act
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task EmptyHome_Returns200WithEmptyItemsAndTotalCountZero()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHome();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseContent)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(responseContent);
        Assert.Equal(0, jsonNode["totalCount"]!.GetValue<int>());
        Assert.Empty(jsonNode["items"]!.AsArray());
        Assert.True(jsonNode["permissions"]!["creates"]!.GetValue<bool>());
    }

    [Fact]
    public async Task OwnerCanGetDevices_WithPaginationAndOrdering()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await Arrange();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=1&size=2");
        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseContent)!;
        var items = jsonNode["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(4, jsonNode["totalCount"]!.GetValue<int>());
        Assert.Equal(2, items.Count);
        Assert.True(jsonNode["permissions"]!["creates"]!.GetValue<bool>());

        foreach (var item in items)
        {
            Assert.True(item!["permissions"]!["acts"]!.GetValue<bool>());
            Assert.True(item["permissions"]!["manages"]!.GetValue<bool>());
            Assert.True(item["permissions"]!["owns"]!.GetValue<bool>());
            Assert.Equal(home, item["home"]!["id"]!.GetValue<Guid>());
            Assert.False(string.IsNullOrWhiteSpace(item["home"]!["name"]!.GetValue<string>()));
            Assert.NotNull(item["tile"]);
            Assert.NotNull(item["presence"]);
        }
    }

    [Fact]
    public async Task OwnerCanGetDevices_WithRoomFilterAndSize24()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var room = await PostRoom(home, "Living Room");
        var otherRoom = await PostRoom(home, "Kitchen");

        var inRoomDevice1 = await PostDevice(home, room);
        var inRoomDevice2 = await PostDevice(home, room);
        var otherDevice = await PostDevice(home, otherRoom);
        var noRoomDevice = await PostDevice(home);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&roomId={room}&page=1&size=24");
        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseContent)!;
        var items = jsonNode["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, jsonNode["totalCount"]!.GetValue<int>());
        Assert.Equal(2, items.Count);
        Assert.Equal(1, jsonNode["page"]!.GetValue<int>());
        Assert.Equal(24, jsonNode["pageSize"]!.GetValue<int>());
        Assert.True(jsonNode["permissions"]!["creates"]!.GetValue<bool>());

        var returnedIds = items.Select(x => x!["id"]!.GetValue<Guid>()).ToHashSet();
        Assert.Contains(inRoomDevice1, returnedIds);
        Assert.Contains(inRoomDevice2, returnedIds);
        Assert.DoesNotContain(otherDevice, returnedIds);
        Assert.DoesNotContain(noRoomDevice, returnedIds);

        foreach (var item in items)
        {
            Assert.Equal(room, item!["roomId"]!.GetValue<Guid>());
            Assert.True(item["permissions"]!["acts"]!.GetValue<bool>());
        }
    }

    [Fact]
    public async Task InaccessibleHome_ReturnsFailure()
    {
        var client = CreateUnauthorizedClient();
        var home = await PostHome();

        await AuthorizeClientAsIntruder(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PermissionsMatrix_HomeDisplayRoleAndDeviceOverrides()
    {
        // Arrange
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var regularDevice = await PostDevice(home);
        var displayOverrideDevice = await PostDevice(home);
        var actionOverrideDevice = await PostDevice(home);
        var manageOverrideDevice = await PostDevice(home);

        await PrepareHomeSharingForAdmin(home, "Display");

        await PrepareDeviceSharing("Display", displayOverrideDevice);
        await PrepareDeviceSharing("Action", actionOverrideDevice);
        await PrepareDeviceSharing("Manage", manageOverrideDevice);

        var adminClient = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(adminClient);

        // Act
        var response = await adminClient.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=1&size=24");
        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseContent)!;
        var items = jsonNode["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(4, jsonNode["totalCount"]!.GetValue<int>());
        Assert.False(jsonNode["permissions"]!["creates"]!.GetValue<bool>());

        var itemMap = items.ToDictionary(x => x!["id"]!.GetValue<Guid>());

        // Regular device: inherits Home Display -> canAct = true, canManage = false, isOwner = false
        var regItem = itemMap[regularDevice]!;
        Assert.True(regItem["permissions"]!["acts"]!.GetValue<bool>());
        Assert.False(regItem["permissions"]!["manages"]!.GetValue<bool>());
        Assert.False(regItem["permissions"]!["owns"]!.GetValue<bool>());

        // Display override: canAct = false, canManage = false, isOwner = false
        var dispItem = itemMap[displayOverrideDevice]!;
        Assert.False(dispItem["permissions"]!["acts"]!.GetValue<bool>());
        Assert.False(dispItem["permissions"]!["manages"]!.GetValue<bool>());
        Assert.False(dispItem["permissions"]!["owns"]!.GetValue<bool>());

        // Action override: canAct = true, canManage = false, isOwner = false
        var actItem = itemMap[actionOverrideDevice]!;
        Assert.True(actItem["permissions"]!["acts"]!.GetValue<bool>());
        Assert.False(actItem["permissions"]!["manages"]!.GetValue<bool>());
        Assert.False(actItem["permissions"]!["owns"]!.GetValue<bool>());

        // Manage override: canAct = true, canManage = true, isOwner = false
        var manItem = itemMap[manageOverrideDevice]!;
        Assert.True(manItem["permissions"]!["acts"]!.GetValue<bool>());
        Assert.True(manItem["permissions"]!["manages"]!.GetValue<bool>());
        Assert.False(manItem["permissions"]!["owns"]!.GetValue<bool>());
    }

    [Fact]
    public async Task PermissionsMatrix_HomeManageRoleAndDeviceDisplayOverride()
    {
        // Arrange
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var regularDevice = await PostDevice(home);
        var displayOverrideDevice = await PostDevice(home);

        await PrepareHomeSharingForAdmin(home, "Manage");
        await PrepareDeviceSharing("Display", displayOverrideDevice);

        var adminClient = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(adminClient);

        // Act
        var response = await adminClient.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=1&size=24");
        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseContent)!;
        var items = jsonNode["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(jsonNode["permissions"]!["creates"]!.GetValue<bool>());

        var itemMap = items.ToDictionary(x => x!["id"]!.GetValue<Guid>());

        // Regular device: inherits Home Manage -> canAct = true, canManage = true, isOwner = false
        var regItem = itemMap[regularDevice]!;
        Assert.True(regItem["permissions"]!["acts"]!.GetValue<bool>());
        Assert.True(regItem["permissions"]!["manages"]!.GetValue<bool>());
        Assert.False(regItem["permissions"]!["owns"]!.GetValue<bool>());

        // Display override on Home Manage: canAct = false, canManage = false
        var dispItem = itemMap[displayOverrideDevice]!;
        Assert.False(dispItem["permissions"]!["acts"]!.GetValue<bool>());
        Assert.False(dispItem["permissions"]!["manages"]!.GetValue<bool>());
        Assert.False(dispItem["permissions"]!["owns"]!.GetValue<bool>());
    }

    [Fact]
    public async Task NoDeviceLeakBetweenHomes()
    {
        var client = CreateUnauthorizedClient();
        var firstHome = await Arrange();
        var secondHome = await Arrange();

        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={firstHome}&page=1&size=24");
        var data = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var items = data["items"]!.AsArray();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(4, data["totalCount"]!.GetValue<int>());
        Assert.Equal(4, items.Count);

        foreach (var item in items)
        {
            Assert.Equal(firstHome, item!["home"]!["id"]!.GetValue<Guid>());
            Assert.NotEqual(secondHome, item["home"]!["id"]!.GetValue<Guid>());
        }
    }

    [Fact]
    public async Task MissingHomeId_ReturnsBadRequest()
    {
        var client = CreateUnauthorizedClient();
        await Arrange();

        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?page=1&size=10");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -5)]
    public async Task InvalidPaginationParameters_ReturnsBadRequest(int page, int size)
    {
        var client = CreateUnauthorizedClient();
        var home = await PostHome();

        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page={page}&size={size}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PageOutOfBounds_Returns200WithEmptyItemsAndPreservesTotalCount()
    {
        var client = CreateUnauthorizedClient();
        var home = await Arrange();

        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=99&size=24");
        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseContent)!;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(4, jsonNode["totalCount"]!.GetValue<int>());
        Assert.Empty(jsonNode["items"]!.AsArray());
        Assert.Equal(99, jsonNode["page"]!.GetValue<int>());
        Assert.Equal(24, jsonNode["pageSize"]!.GetValue<int>());
        Assert.True(jsonNode["permissions"]!["creates"]!.GetValue<bool>());
    }

    [Fact]
    public async Task DeterministicSorting_ByNameAndId_AcrossPages()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        // Create 6 devices with distinct alphabetical names in Home
        var devAlpha = await PostDeviceWithName(home, "AlphaDevice");
        var devBeta = await PostDeviceWithName(home, "BetaDevice");
        var devCharlie = await PostDeviceWithName(home, "CharlieDevice");
        var devDelta = await PostDeviceWithName(home, "DeltaDevice");
        var devEcho = await PostDeviceWithName(home, "EchoDevice");
        var devZeta = await PostDeviceWithName(home, "ZetaDevice");

        // Device names are unique per home, so Id tie-breaking is covered by the repository ordering only
        await PostDeviceWithName(home, $"TieDevice_{Guid.NewGuid():N}");

        await AuthorizeClientAsUser(client);

        // Act: Retrieve 4 pages of size 2 (7 devices in home)
        var page1Response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=1&size=2");
        var page1Json = JsonNode.Parse(await page1Response.Content.ReadAsStringAsync())!;
        var page1Items = page1Json["items"]!.AsArray();

        var page2Response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=2&size=2");
        var page2Json = JsonNode.Parse(await page2Response.Content.ReadAsStringAsync())!;
        var page2Items = page2Json["items"]!.AsArray();

        var page3Response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=3&size=2");
        var page3Json = JsonNode.Parse(await page3Response.Content.ReadAsStringAsync())!;
        var page3Items = page3Json["items"]!.AsArray();

        var page4Response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=4&size=2");
        var page4Json = JsonNode.Parse(await page4Response.Content.ReadAsStringAsync())!;
        var page4Items = page4Json["items"]!.AsArray();

        // Assert HTTP statuses and counts for home-scoped pagination
        Assert.Equal(HttpStatusCode.OK, page1Response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, page2Response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, page3Response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, page4Response.StatusCode);

        Assert.Equal(2, page1Items.Count);
        Assert.Equal(2, page2Items.Count);
        Assert.Equal(2, page3Items.Count);
        Assert.Single(page4Items);

        Assert.Equal(7, page1Json["totalCount"]!.GetValue<int>());
        Assert.Equal(7, page2Json["totalCount"]!.GetValue<int>());
        Assert.Equal(7, page3Json["totalCount"]!.GetValue<int>());
        Assert.Equal(7, page4Json["totalCount"]!.GetValue<int>());

        var page1Ids = page1Items.Select(x => x!["id"]!.GetValue<Guid>()).ToList();
        var page2Ids = page2Items.Select(x => x!["id"]!.GetValue<Guid>()).ToList();
        var page3Ids = page3Items.Select(x => x!["id"]!.GetValue<Guid>()).ToList();
        var page4Ids = page4Items.Select(x => x!["id"]!.GetValue<Guid>()).ToList();

        // Verify pages are completely disjoint (no duplicate devices across pages)
        Assert.Empty(page1Ids.Intersect(page2Ids));
        Assert.Empty(page2Ids.Intersect(page3Ids));
        Assert.Empty(page3Ids.Intersect(page4Ids));
        Assert.Empty(page1Ids.Intersect(page3Ids));
        Assert.Empty(page1Ids.Intersect(page4Ids));
        Assert.Empty(page2Ids.Intersect(page4Ids));

        var allHomeItems = page1Items.Concat(page2Items).Concat(page3Items).Concat(page4Items).ToList();
        Assert.Equal(7, allHomeItems.Count);
        Assert.Equal(7, allHomeItems.Select(x => x!["id"]!.GetValue<Guid>()).Distinct().Count());

        // Verify deterministic sorting: Name ASC, then Id ASC for home items
        for (var i = 0; i < allHomeItems.Count - 1; i++)
        {
            var current = allHomeItems[i]!;
            var next = allHomeItems[i + 1]!;

            var currentName = current["name"]!.GetValue<string>();
            var nextName = next["name"]!.GetValue<string>();
            var currentId = current["id"]!.GetValue<Guid>();
            var nextId = next["id"]!.GetValue<Guid>();

            var nameComparison = string.Compare(currentName, nextName, StringComparison.Ordinal);
            Assert.True(nameComparison <= 0, $"Expected '{currentName}' <= '{nextName}' at position {i}");

            if (nameComparison == 0)
            {
                Assert.True(currentId.CompareTo(nextId) < 0,
                    $"Expected Id {currentId} < {nextId} for identical name '{currentName}' at position {i}");
            }
        }
    }

    [Fact]
    public async Task DeviceThatCannotBeReadIsListedWithAnError()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var healthyDevice = await PostDevice(home);

        var brokenPresenceDevice = await PostDevice(home);
        var presenceOperation = await PostBooleanOperation(brokenPresenceDevice);
        await PatchDeviceWithBooleanPresence(brokenPresenceDevice, presenceOperation);

        var brokenTileDevice = await PostDevice(home);
        var tileOperation = await PostBooleanOperation(brokenTileDevice);
        await PatchDeviceWithSwitchTile(brokenTileDevice, tileOperation);

        using (var scope = Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
            await context.Operations
                .Where(x => x.Id == presenceOperation || x.Id == tileOperation)
                .ExecuteUpdateAsync(x => x.SetProperty(operation => operation.Type, OperationType.Invalid));
        }

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}");
        var content = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, content["totalCount"]!.GetValue<int>());
        var items = content["items"]!.AsArray().ToDictionary(x => x!["id"]!.GetValue<Guid>());
        Assert.Equal(3, items.Count);
        Assert.Null(items[healthyDevice]!["error"]);
        Assert.Equal("Default", items[healthyDevice]!["tile"]!["type"]!.GetValue<string>());

        foreach (var broken in new[] { items[brokenPresenceDevice]!, items[brokenTileDevice]! })
        {
            Assert.Equal("DeviceParsingFailed", broken["error"]!["code"]!.GetValue<string>());
            Assert.False(string.IsNullOrWhiteSpace(broken["error"]!["description"]!.GetValue<string>()));
            Assert.Equal(string.Empty, broken["tile"]!["type"]!.GetValue<string>());
            Assert.False(string.IsNullOrWhiteSpace(broken["name"]!.GetValue<string>()));
            Assert.True(broken["permissions"]!["owns"]!.GetValue<bool>());
        }
    }

    [Fact]
    public async Task FullContractWithTileAndPresenceVariants()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var room = await PostRoom(home, "Living Room");

        // Device 1: Switch tile (with operation value true) + BooleanOperation presence (with presence value true)
        var switchDevice = await PostDevice(home);
        var switchOp = await PostBooleanOperation(switchDevice);
        var presenceOp = await PostBooleanOperation(switchDevice);
        await PatchDeviceWithSwitchTile(switchDevice, switchOp);
        await PatchDeviceWithBooleanPresence(switchDevice, presenceOp);
        await SetOperationValue(switchOp, JsonValue.Create(true));
        await SetPresenceOperationValue(presenceOp, true);

        // Device 2: Display tile (with custom configuration and numeric value 23.5) + Default presence without a room (null roomId)
        var displayDevice = await PostDevice(home);
        var displayOp = await PostNumberOperation(displayDevice);
        var displayConfig = new JsonObject
        {
            ["unit"] = "°C",
            ["precision"] = 1
        };
        await PatchDeviceWithDisplayTile(displayDevice, displayOp, displayConfig);
        await SetOperationValue(displayOp, JsonValue.Create(23.5));

        // Device 3: Default tile + Default presence in a room
        var defaultDevice = await PostDevice(home, room);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DevicesPathV2}/display?homeId={home}&page=1&size=24");
        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseContent)!;
        var items = jsonNode["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, jsonNode["totalCount"]!.GetValue<int>());
        Assert.Equal(1, jsonNode["page"]!.GetValue<int>());
        Assert.Equal(24, jsonNode["pageSize"]!.GetValue<int>());
        Assert.True(jsonNode["permissions"]!["creates"]!.GetValue<bool>());

        var itemMap = items.ToDictionary(x => x!["id"]!.GetValue<Guid>());

        // 1. Switch device contract assertions
        var switchItem = itemMap[switchDevice]!;
        Assert.Equal(home, switchItem["home"]!["id"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(switchItem["home"]!["name"]!.GetValue<string>()));
        Assert.Null(switchItem["roomId"]);
        Assert.False(string.IsNullOrWhiteSpace(switchItem["name"]!.GetValue<string>()));
        Assert.False(string.IsNullOrWhiteSpace(switchItem["icon"]!.GetValue<string>()));
        Assert.NotEqual(default, switchItem["createdAtUtc"]!.GetValue<DateTime>());
        Assert.NotEqual(default, switchItem["updatedAtUtc"]!.GetValue<DateTime>());
        Assert.True(switchItem["permissions"]!["acts"]!.GetValue<bool>());
        Assert.True(switchItem["permissions"]!["manages"]!.GetValue<bool>());
        Assert.True(switchItem["permissions"]!["owns"]!.GetValue<bool>());

        // Tile: Switch type, value true, configuration null
        Assert.Equal("Switch", switchItem["tile"]!["type"]!.GetValue<string>());
        Assert.NotNull(switchItem["tile"]!["value"]);
        Assert.True(switchItem["tile"]!["value"]!.GetValue<bool>());
        Assert.Null(switchItem["tile"]!["configuration"]);

        // Presence: BooleanOperation type, value true, lastSeenAtUtc not null
        Assert.Equal("BooleanOperation", switchItem["presence"]!["type"]!.GetValue<string>());
        Assert.NotNull(switchItem["presence"]!["value"]);
        Assert.True(switchItem["presence"]!["value"]!.GetValue<bool>());
        Assert.NotNull(switchItem["presence"]!["lastSeenAtUtc"]);

        // 2. Display device contract assertions
        var displayItem = itemMap[displayDevice]!;
        Assert.Equal(home, displayItem["home"]!["id"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(displayItem["home"]!["name"]!.GetValue<string>()));
        Assert.Null(displayItem["roomId"]);
        Assert.False(string.IsNullOrWhiteSpace(displayItem["name"]!.GetValue<string>()));
        Assert.False(string.IsNullOrWhiteSpace(displayItem["icon"]!.GetValue<string>()));
        Assert.NotEqual(default, displayItem["createdAtUtc"]!.GetValue<DateTime>());
        Assert.NotEqual(default, displayItem["updatedAtUtc"]!.GetValue<DateTime>());
        Assert.True(displayItem["permissions"]!["acts"]!.GetValue<bool>());
        Assert.True(displayItem["permissions"]!["manages"]!.GetValue<bool>());
        Assert.True(displayItem["permissions"]!["owns"]!.GetValue<bool>());

        // Tile: Display type, value 23.5, configuration populated
        Assert.Equal("Display", displayItem["tile"]!["type"]!.GetValue<string>());
        Assert.NotNull(displayItem["tile"]!["value"]);
        Assert.Equal(23.5, displayItem["tile"]!["value"]!.GetValue<double>());
        Assert.NotNull(displayItem["tile"]!["configuration"]);
        Assert.Equal("°C", displayItem["tile"]!["configuration"]!["unit"]!.GetValue<string>());
        Assert.Equal(1, displayItem["tile"]!["configuration"]!["precision"]!.GetValue<int>());

        // Presence: Default type, value null, lastSeenAtUtc null
        Assert.Equal("Default", displayItem["presence"]!["type"]!.GetValue<string>());
        Assert.Null(displayItem["presence"]!["value"]);
        Assert.Null(displayItem["presence"]!["lastSeenAtUtc"]);

        // 3. Default device in room contract assertions
        var defaultItem = itemMap[defaultDevice]!;
        Assert.Equal(home, defaultItem["home"]!["id"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(defaultItem["home"]!["name"]!.GetValue<string>()));
        Assert.Equal(room, defaultItem["roomId"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(defaultItem["name"]!.GetValue<string>()));
        Assert.False(string.IsNullOrWhiteSpace(defaultItem["icon"]!.GetValue<string>()));
        Assert.NotEqual(default, defaultItem["createdAtUtc"]!.GetValue<DateTime>());
        Assert.NotEqual(default, defaultItem["updatedAtUtc"]!.GetValue<DateTime>());
        Assert.True(defaultItem["permissions"]!["acts"]!.GetValue<bool>());
        Assert.True(defaultItem["permissions"]!["manages"]!.GetValue<bool>());
        Assert.True(defaultItem["permissions"]!["owns"]!.GetValue<bool>());

        // Tile: Default type, value null, configuration null
        Assert.Equal("Default", defaultItem["tile"]!["type"]!.GetValue<string>());
        Assert.Null(defaultItem["tile"]!["value"]);
        Assert.Null(defaultItem["tile"]!["configuration"]);

        // Presence: Default type, value null, lastSeenAtUtc null
        Assert.Equal("Default", defaultItem["presence"]!["type"]!.GetValue<string>());
        Assert.Null(defaultItem["presence"]!["value"]);
        Assert.Null(defaultItem["presence"]!["lastSeenAtUtc"]);
    }

    private async Task<Guid> Arrange()
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        await PostDevice(home);
        await PostDevice(home);
        await PostDevice(home);
        await PostDevice(home);

        return home;
    }
}
