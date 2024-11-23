using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Widgets.Display;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DisplayWidgetsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    public static List<object[]> CanDisplayPriviliges => DevicePrivilegeList;

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        await PutBrokerForHome(home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var operation = await PostBooleanOperation(device);
        var widget = await PostSwitchWidget(operation, dashboard);

        // Act
        var response = await client.GetAsync($"{_baseWidgetsPath}/display?dashboardId={dashboard}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanDisplayWidgets()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        await PutBrokerForHome(home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var operation = await PostBooleanOperation(device);
        var widget = await PostSwitchWidget(operation, dashboard);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseWidgetsPath}/display?dashboardId={dashboard}");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse);
        var widgets = json["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(widgets);
    }

    [Fact]
    public async Task WidgetsFromSingleDashboardAreDisplayed()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        await PutBrokerForHome(home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var operation = await PostBooleanOperation(device);
        var widget = await PostSwitchWidget(operation, dashboard);

        var dashboard2 = await PostDashboard(device);
        var operation2 = await PostBooleanOperation(device);
        var widget2 = await PostSwitchWidget(operation2, dashboard2);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseWidgetsPath}/display?dashboardId={dashboard2}");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse);
        var widgets = json["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(widgets);
    }

    [Fact]
    public async Task FailsToGetEmptyDashboard()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        await PutBrokerForHome(home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseWidgetsPath}/display?dashboardId={dashboard}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(CanDisplayPriviliges))]
    public async Task FriendCanGetDashboard(string privilige)
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHome();
        await PutBrokerForHome(home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var operation = await PostBooleanOperation(device);
        var widget = await PostSwitchWidget(operation, dashboard);

        await PrepareHomeSharing(home, "Get");
        await PrepareDeviceSharing(device, privilige);

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.GetAsync($"{_baseWidgetsPath}/display?dashboardId={dashboard}");
        var stringResponse = await response.Content.ReadAsStringAsync();
        var json = JsonNode.Parse(stringResponse);
        var widgets = json["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(widgets);
    }
}
