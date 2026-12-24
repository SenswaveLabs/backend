using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Widgets;

[Trait("Collection", "EndTest")]
public class DisplayWidgetsV2Tests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        var client = CreateUnauthorizedClient();
        var response = await client.GetAsync($"{Paths.WidgetsPathV2}/display?deviceId={Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerGetsEmptyItemsArrayWhenNoWidgets()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHome();
        await PutBrokerForHome(home);
        var device = await PostDevice(home);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.WidgetsPathV2}/display?deviceId={device}");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse)!;

        // Assert - V2 must return 200 with empty array (not 404)
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(json["items"]!.AsArray());
        Assert.Equal(0, json["totalCount"]!.GetValue<int>());
        Assert.Equal(1, json["page"]!.GetValue<int>());
        Assert.Equal(20, json["pageSize"]!.GetValue<int>());
        Assert.True(json["permissions"]!["acts"]!.GetValue<bool>());
        Assert.True(json["permissions"]!["manages"]!.GetValue<bool>());
        Assert.True(json["permissions"]!["owns"]!.GetValue<bool>());
    }

    [Fact]
    public async Task OwnerCanDisplayWidgetsWithPagination()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, device, _, _, _, _) = await Arrange();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.WidgetsPathV2}/display?deviceId={device}&page=1&pageSize=1");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(json["items"]!.AsArray());
        Assert.Equal(2, json["totalCount"]!.GetValue<int>());
        Assert.Equal(1, json["page"]!.GetValue<int>());
        Assert.Equal(1, json["pageSize"]!.GetValue<int>());
        Assert.True(json["permissions"]!["acts"]!.GetValue<bool>());
        Assert.True(json["permissions"]!["manages"]!.GetValue<bool>());
        Assert.True(json["permissions"]!["owns"]!.GetValue<bool>());
    }

    [Fact]
    public async Task EveryPageListsAllOperationsAlsoWithoutWidgets()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, device, operation, _, operation2, _) = await Arrange();
        var emptyOperation = await PostNumberOperation(device);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.WidgetsPathV2}/display?deviceId={device}&page=2&pageSize=1");
        var json = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(json["items"]!.AsArray());
        Assert.Equal(2, json["totalCount"]!.GetValue<int>());
        var operations = json["operations"]!.AsArray().ToDictionary(x => x!["id"]!.GetValue<Guid>());
        Assert.Equal(
            new[] { operation, operation2, emptyOperation }.Order(),
            operations.Keys.Order());
        Assert.Equal("Number", operations[emptyOperation]!["type"]!.GetValue<string>());
        Assert.False(string.IsNullOrWhiteSpace(operations[emptyOperation]!["name"]!.GetValue<string>()));
    }

    [Fact]
    public async Task IntruderGetsNotFound()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, device, _, _, _, _) = await Arrange();

        // Act
        await AuthorizeClientAsIntruder(client);
        var response = await client.GetAsync($"{Paths.WidgetsPathV2}/display?deviceId={device}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(DevicePrivileges))]
    public async Task FriendCanDisplayWidgetsWithPermissions(string privilege)
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (home, device, _, _, _, _) = await Arrange();

        await PrepareHomeSharingForAdmin(home, "Display");
        await PrepareDeviceSharing(privilege, device);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{Paths.WidgetsPathV2}/display?deviceId={device}");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse)!;

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, json["items"]!.AsArray().Count);
        Assert.False(json["permissions"]!["owns"]!.GetValue<bool>());
        Assert.Equal(privilege == "Manage", json["permissions"]!["manages"]!.GetValue<bool>());
        Assert.Equal(privilege is "Action" or "Manage", json["permissions"]!["acts"]!.GetValue<bool>());
    }

    private async Task<(Guid, Guid, Guid, Guid, Guid, Guid)> Arrange()
    {
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);

        var operation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);

        var operation2 = await PostBooleanOperation(device);
        var widget2 = await PostButtonWidget(operation2);

        return (home, device, operation, widget, operation2, widget2);
    }
}
