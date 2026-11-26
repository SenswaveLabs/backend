using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Dashbaords;

[Trait("Collection", "EndTest")]
public class DisplayDashboardsV2Tests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = CreateUnauthorizedClient();
        var response = await client.GetAsync($"{Paths.DashboardsPathV2}/display?deviceId={Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerGetsEmptyItemsArrayWhenNoDashboards()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DashboardsPathV2}/display?deviceId={device}");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(json["items"]!.AsArray());
        Assert.Equal(0, json["totalCount"]!.GetValue<int>());
        Assert.Equal(1, json["page"]!.GetValue<int>());
        Assert.Equal(20, json["pageSize"]!.GetValue<int>());
        Assert.True(json["permissions"]!["manages"]!.GetValue<bool>());
        Assert.True(json["permissions"]!["owns"]!.GetValue<bool>());
    }

    [Fact]
    public async Task OwnerCanDisplayDashboardsWithPaginationAndStructure()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var dashboard1 = await PostDashboard(device);
        var dashboard2 = await PostDashboard(device);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DashboardsPathV2}/display?deviceId={device}&page=1&pageSize=1");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(json["items"]!.AsArray());
        Assert.Equal(2, json["totalCount"]!.GetValue<int>());
        Assert.Equal(1, json["page"]!.GetValue<int>());
        Assert.Equal(1, json["pageSize"]!.GetValue<int>());
        Assert.True(json["permissions"]!["manages"]!.GetValue<bool>());
        Assert.True(json["permissions"]!["owns"]!.GetValue<bool>());

        var item = json["items"]!.AsArray()[0]!;
        Assert.NotNull(item["id"]);
        Assert.NotNull(item["name"]);
        Assert.NotNull(item["type"]);
        Assert.NotNull(item["rows"]);
        Assert.NotNull(item["columns"]);
        Assert.NotNull(item["positionedWidgets"]);
        Assert.NotNull(item["calculatedWidgets"]);
    }

    [Theory]
    [MemberData(nameof(DisplayDevicePrivileges))]
    public async Task FriendCanDisplayDashboardsWithPermissions(string privilege)
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        await PostDashboard(device);
        await PostDashboard(device);
        await PrepareHomeSharingForAdmin(home, _displayPrivilege);
        await PrepareDeviceSharing(privilege, device);

        // Act
        var response = await friend.GetAsync($"{Paths.DashboardsPathV2}/display?deviceId={device}");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, json["items"]!.AsArray().Count);
        Assert.False(json["permissions"]!["owns"]!.GetValue<bool>());
        Assert.Equal(privilege == "Manage", json["permissions"]!["manages"]!.GetValue<bool>());
    }
}
