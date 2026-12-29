using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Dashbaords;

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
    }

    [Fact]
    public async Task OwnerSeesTheListWithoutWidgets()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var first = await PostDashboard(device);
        var second = await PostDashboard(device);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.DashboardsPathV2}/display?deviceId={device}");
        var items = JsonNode.Parse(await response.Content.ReadAsStringAsync())!["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new[] { first, second }.Order(), items.Select(item => item!["id"]!.GetValue<Guid>()).Order());
        Assert.All(items, item => Assert.Equal(["id", "name", "icon", "type"], item!.AsObject().Select(field => field.Key)));
    }

    [Theory]
    [MemberData(nameof(DisplayDevicePrivileges))]
    public async Task FriendCanDisplayDashboards(string privilege)
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(friend);

        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        await PostDashboard(device);
        await PostDashboard(device);
        await PrepareHomeSharingForAdmin(home, DisplayPrivilege);
        await PrepareDeviceSharing(privilege, device);

        // Act
        var response = await friend.GetAsync($"{Paths.DashboardsPathV2}/display?deviceId={device}");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, json["items"]!.AsArray().Count);
    }
}
