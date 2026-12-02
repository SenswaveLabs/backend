using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Devices;

[Trait("Collection", "EndTest")]
public sealed class GetDevicesTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var response = await CreateUnauthorizedClient().GetAsync(Paths.DevicesPath);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerGetsLightweightDevicesWithHomeAndRoomRelations()
    {
        var homeId = await PostHomeWithBroker();
        var roomId = await PostRoom(homeId, "Living room");
        var assignedDeviceId = await PostDevice(homeId, roomId);
        var unassignedDeviceId = await PostDevice(homeId);
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var response = await client.GetAsync($"{Paths.DevicesPath}?homeId={homeId}&page=1&size=10");
        var data = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, data["totalCount"]!.GetValue<int>());
        Assert.True(data["permissions"]!["creates"]!.GetValue<bool>());

        var assigned = data["items"]!.AsArray().Single(item => item!["id"]!.GetValue<Guid>() == assignedDeviceId)!;
        Assert.Equal(homeId, assigned["home"]!["id"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(assigned["home"]!["name"]!.GetValue<string>()));
        Assert.NotNull(assigned["home"]!["icon"]);
        Assert.Equal(roomId, assigned["room"]!["id"]!.GetValue<Guid>());
        Assert.Equal("Living room", assigned["room"]!["name"]!.GetValue<string>());
        Assert.True(assigned["permissions"]!["manages"]!.GetValue<bool>());
        Assert.True(assigned["permissions"]!["owns"]!.GetValue<bool>());
        Assert.False(assigned.AsObject().ContainsKey("tile"));
        Assert.False(assigned.AsObject().ContainsKey("presence"));

        var unassigned = data["items"]!.AsArray().Single(item => item!["id"]!.GetValue<Guid>() == unassignedDeviceId)!;
        Assert.Null(unassigned["room"]);
    }

    [Fact]
    public async Task RoomFilterAndPaginationAreApplied()
    {
        var homeId = await PostHomeWithBroker();
        var firstRoomId = await PostRoom(homeId, "First room");
        var secondRoomId = await PostRoom(homeId, "Second room");
        await PostDevice(homeId, firstRoomId);
        await PostDevice(homeId, firstRoomId);
        await PostDevice(homeId, firstRoomId);
        await PostDevice(homeId, secondRoomId);
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var response = await client.GetAsync(
            $"{Paths.DevicesPath}?homeId={homeId}&roomId={firstRoomId}&page=1&size=2");
        var data = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, data["totalCount"]!.GetValue<int>());
        Assert.Equal(2, data["items"]!.AsArray().Count);
        Assert.All(data["items"]!.AsArray(), item =>
            Assert.Equal(firstRoomId, item!["room"]!["id"]!.GetValue<Guid>()));
    }

    [Fact]
    public async Task GlobalListingIncludesDevicesFromAllOwnedHomes()
    {
        var firstHomeId = await PostHomeWithBroker();
        var secondHomeId = await PostHomeWithBroker();
        await PostDevice(firstHomeId);
        await PostDevice(secondHomeId);
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var response = await client.GetAsync($"{Paths.DevicesPath}?page=1&size=10000");
        var data = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var homeIds = data["items"]!.AsArray()
            .Select(item => item!["home"]!["id"]!.GetValue<Guid>())
            .ToHashSet();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(firstHomeId, homeIds);
        Assert.Contains(secondHomeId, homeIds);
    }

    [Fact]
    public async Task EmptyScopeReturnsEmptyPage()
    {
        var homeId = await PostHome();
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var response = await client.GetAsync($"{Paths.DevicesPath}?homeId={homeId}&page=2&size=5");
        var data = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(data["items"]!.AsArray());
        Assert.Equal(0, data["totalCount"]!.GetValue<int>());
        Assert.Equal(2, data["page"]!.GetValue<int>());
        Assert.Equal(5, data["pageSize"]!.GetValue<int>());
    }

    [Fact]
    public async Task UserWithoutHomeAccessCannotUseHomeFilter()
    {
        var homeId = await PostHomeWithBroker();
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsIntruder(client);

        var response = await client.GetAsync($"{Paths.DevicesPath}?homeId={homeId}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserWithoutHomesGetsEmptyGlobalPage()
    {
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsIntruder(client);

        var response = await client.GetAsync($"{Paths.DevicesPath}?page=2&size=5");
        var data = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(data["items"]!.AsArray());
        Assert.Equal(0, data["totalCount"]!.GetValue<int>());
        Assert.Equal(2, data["page"]!.GetValue<int>());
        Assert.Equal(5, data["pageSize"]!.GetValue<int>());
    }

    [Fact]
    public async Task DeviceSharingOverridesHomeManagePermission()
    {
        var homeId = await PostHomeWithBroker();
        var regularDeviceId = await PostDevice(homeId);
        var displayOnlyDeviceId = await PostDevice(homeId);
        await PrepareHomeSharingForAdmin(homeId, "Manage");
        await PrepareDeviceSharing("Display", displayOnlyDeviceId);
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(client);

        var response = await client.GetAsync($"{Paths.DevicesPath}?homeId={homeId}&page=1&size=10");
        var data = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var items = data["items"]!.AsArray().ToDictionary(item => item!["id"]!.GetValue<Guid>());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(items[regularDeviceId]!["permissions"]!["manages"]!.GetValue<bool>());
        Assert.False(items[regularDeviceId]!["permissions"]!["owns"]!.GetValue<bool>());
        Assert.False(items[displayOnlyDeviceId]!["permissions"]!["manages"]!.GetValue<bool>());
    }

    [Fact]
    public async Task RoomWithoutDevicesReturnsEmptyPageWithCount()
    {
        var homeId = await PostHomeWithBroker();
        var emptyRoomId = await PostRoom(homeId, "Empty room");
        await PostDevice(homeId);
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var response = await client.GetAsync($"{Paths.DevicesPath}?homeId={homeId}&roomId={emptyRoomId}");
        var data = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(data["items"]!.AsArray());
        Assert.Equal(0, data["totalCount"]!.GetValue<int>());
        Assert.True(data["permissions"]!["creates"]!.GetValue<bool>());
    }
}
