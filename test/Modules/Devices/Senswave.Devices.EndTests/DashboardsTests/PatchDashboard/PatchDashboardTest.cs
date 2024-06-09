using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.Devices.EndTests.DashboardsTests.PatchDashboard;

[Collection("Base E2E Tests Collection")]
public class PatchDashboardTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var user = Factory.CreateClient();

        var home = await PostHome();

        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var request = ToRequest(device);

        // Act
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanPatchDashboard()
    {
        // Arrange
        var user = Factory.CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        var request = ToRequest(device);

        // Act
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task MaliciousUserCanNotPatchDashboard()
    {
        var malicious = Factory.CreateClient();
        await AuthorizeClientAsAdmin(malicious);
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        var request = ToRequest(device);

        // Act
        var response = await malicious.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CanNotChangeDeviceIfWidgetExists()
    {
        // Arrange
        var user = Factory.CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        var operation = await PostBooleanOperation(device);
        await PostSwitchWidget(operation, dashboard);

        var anotherDevice = await PostDevice(home);

        var request = ToRequest(anotherDevice);

        // Act
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task NameOfDashboardAlreadyUsed()
    {
        // Arrange
        var user = Factory.CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var dashboardWithTheSameName = await PostDashboard(device);

        var request = ToRequest(device);

        // Act
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());
        var wrongResponse = await user.PatchAsync($"{_baseDashboardsPath}/{dashboardWithTheSameName}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, wrongResponse.StatusCode);
    }

    [Fact]
    public async Task WidgetPositionOutOfRange()
    {
        // Arrange
        var user = Factory.CreateClient();
        await AuthorizeClientAsUser(user);

        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);

        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);

        var operation = await PostBooleanOperation(device);
        await PostSwitchWidget(operation, dashboard, x: 3);

        var anotherDevice = await PostDevice(home);

        var request = ToRequest(anotherDevice);

        // Act
        var response = await user.PatchAsync($"{_baseDashboardsPath}/{dashboard}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private static PatchDashboardTestDto ToRequest(Guid deviceId) => new()
    {
        DeviceId = deviceId,

        Name = Guid.NewGuid().ToString(),
        Icon = Guid.NewGuid().ToString(),

        Columns = 3
    };
}