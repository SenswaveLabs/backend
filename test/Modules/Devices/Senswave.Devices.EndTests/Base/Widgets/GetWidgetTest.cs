using Senswave.Homes.Domain.Homes.Entities;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.Base.Widgets;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class GetWidgetTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var admin = CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var widget = await PostSwitchWidget(operation, dashboard);
        var response = await admin.GetAsync($"{Paths.WidgetsPath}/{widget}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisWidget()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var widget = await PostSwitchWidget(operation, dashboard);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{Paths.WidgetsPath}/{widget}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotStealWidget()
    {
        // Arrange
        var stealer = CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var widget = await PostSwitchWidget(operation, dashboard);
        await AuthorizeClientAsAdmin(stealer);
        var response = await stealer.GetAsync($"{Paths.WidgetsPath}/{widget}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(GetDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanGetWidget(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);

        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var widget = await PostSwitchWidget(operation, dashboard);
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, deviceId);

        // Act
        var response = await friend.GetAsync($"{Paths.WidgetsPath}/{widget}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}