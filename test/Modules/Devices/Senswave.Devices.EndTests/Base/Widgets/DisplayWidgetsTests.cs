using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Widgets;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DisplayWidgetsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    //TODO: Fix
    ////TODO: Fix
    //public static List<object[]> CanDisplayPriviliges => DevicePrivileges;

    //[Fact]
    //public async Task ShouldBeSecuredEndpoint()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var (_, _, _, widget) = await Arrange();

    //    // Act
    //    var response = await client.GetAsync($"{Paths.WidgetsPath}/display?dashboardId={dashboard}");

    //    // Assert
    //    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    //}

    //[Fact]
    //public async Task OwnerCanDisplayWidgets()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var home = await PostHome();
    //    await PutBrokerForHome(home);
    //    var device = await PostDevice(home);
    //    var dashboard = await PostDashboard(device);
    //    var operation = await PostBooleanOperation(device);
    //    await PostButtonWidget(operation);

    //    // Act
    //    await AuthorizeClientAsUser(client);
    //    var response = await client.GetAsync($"{Paths.WidgetsPath}/display?dashboardId={dashboard}");
    //    var stringResponse = await response.Content.ReadAsStringAsync();
    //    var json = JsonNode.Parse(stringResponse)!;
    //    var widgets = json["items"]!.AsArray();

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    //    Assert.Single(widgets);
    //}

    //[Fact]
    //public async Task WidgetsFromSingleDashboardAreDisplayed()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var home = await PostHome();
    //    await PutBrokerForHome(home);
    //    var device = await PostDevice(home);
    //    var dashboard = await PostDashboard(device);
    //    var operation = await PostBooleanOperation(device);
    //    await PostButtonWidget(operation);

    //    var dashboard2 = await PostDashboard(device);
    //    var operation2 = await PostBooleanOperation(device);
    //    await PostButtonWidget(operation);

    //    // Act
    //    await AuthorizeClientAsUser(client);
    //    var response = await client.GetAsync($"{Paths.WidgetsPath}/display?dashboardId={dashboard2}");
    //    var stringResponse = await response.Content.ReadAsStringAsync();
    //    var json = JsonNode.Parse(stringResponse)!;
    //    var widgets = json["items"]!.AsArray();

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    //    Assert.Single(widgets);
    //}

    //[Fact]
    //public async Task FailsToGetEmptyDashboard()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var home = await PostHome();
    //    await PutBrokerForHome(home);
    //    var device = await PostDevice(home);
    //    var dashboard = await PostDashboard(device);

    //    // Act
    //    await AuthorizeClientAsUser(client);
    //    var response = await client.GetAsync($"{Paths.WidgetsPath}/display?dashboardId={dashboard}");

    //    // Assert
    //    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    //}

    //[Theory]
    //[MemberData(nameof(CanDisplayPriviliges))]
    //public async Task FriendCanGetDashboard(string privilige)
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var home = await PostHome();
    //    await PutBrokerForHome(home);
    //    var device = await PostDevice(home);
    //    var dashboard = await PostDashboard(device);
    //    var operation = await PostBooleanOperation(device);
    //    await PostButtonWidget(operation);

    //    await PrepareHomeSharingForAdmin(home, "Display");
    //    await PrepareDeviceSharing(privilige, device);

    //    // Act
    //    await AuthorizeClientAsAdmin(client);
    //    var response = await client.GetAsync($"{Paths.WidgetsPath}/display?dashboardId={dashboard}");
    //    var stringResponse = await response.Content.ReadAsStringAsync();
    //    var json = JsonNode.Parse(stringResponse)!;
    //    var widgets = json["items"]!.AsArray();

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    //    Assert.Single(widgets);
    //}

    //private async Task<(Guid, Guid, Guid, Guid)> Arrange()
    //{
    //    var home = await PostHomeWithBroker();
    //    var device = await PostDevice(home);
    //    var operation = await PostBooleanOperation(device);
    //    var widget = await PostButtonWidget(operation);

    //    return (home, device, operation, widget);
    //}
}
