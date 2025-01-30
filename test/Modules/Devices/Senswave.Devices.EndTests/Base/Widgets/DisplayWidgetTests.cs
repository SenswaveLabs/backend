using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;


namespace Senswave.Devices.EndTests.Base.Widgets;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DisplayWidgetTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    //TODO: Fix
    //public static List<object[]> CanDisplayPriviliges => HomePriviliges;

    //[Fact]
    //public async Task ShouldBeSecuredEndpoint()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var (_, _, widgetId) = await Arrange();

    //    // Act
    //    var response = await client.GetAsync($"{Paths.DevicesPath}/widgets/{widgetId}/display");

    //    // Assert
    //    Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    //}

    //[Fact]
    //public async Task OwnerGetsWidget()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var (_, _, widgetId) = await Arrange();

    //    // Act
    //    await AuthorizeClientAsUser(client);
    //    var response = await client.GetAsync($"{Paths.DevicesPath}/widgets/{widgetId}/display");
    //    var responseContent = await response.Content.ReadAsStringAsync();
    //    var widget = JsonNode.Parse(responseContent)!.AsObject();

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    //    Assert.NotNull(responseContent);
    //    Assert.Equal(widgetId.ToString(), widget["id"]!.ToString());
    //}

    //[Theory]
    //[MemberData(nameof(CanDisplayPriviliges))]
    //public async Task FriendCanDisplayWidget(string privilege)
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var (homeId, deviceId, widgetId) = await Arrange();
    //    await PrepareHomeSharingForAdmin(homeId, "Display");
    //    await PrepareDeviceSharing(privilege, deviceId);

    //    // Act
    //    await AuthorizeClientAsAdmin(client);
    //    var response = await client.GetAsync($"{Paths.DevicesPath}/widgets/{widgetId}/display");
    //    var responseContent = await response.Content.ReadAsStringAsync();
    //    var device = JsonNode.Parse(responseContent)!.AsObject();

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    //    Assert.NotNull(responseContent);
    //    Assert.Equal(widgetId.ToString(), device["id"]!.ToString());
    //}

    //[Fact]
    //public async Task IntruderHasNoAccess()
    //{
    //    // Arrange
    //    var client = CreateClient();
    //    var (_, _, widgetId) = await Arrange();

    //    // Act
    //    await AuthorizeClientAsIntruder(client);
    //    var response = await client.GetAsync($"{Paths.DevicesPath}/widgets/{widgetId}/display");

    //    // Assert
    //    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    //}

    //private async Task<(Guid, Guid, Guid)> Arrange()
    //{
    //    var home = await PostHome();
    //    var broker = await PostBroker();
    //    await PutBrokerForHome(broker, home);
    //    var device = await PostDevice(home);
    //    var dashboard = await PostDashboard(device);
    //    var operation = await PostBooleanOperation(device);
    //    var widget = await PostSwitchWidget(operation, dashboard);
    //    return (home, device, widget);
    //}
}
