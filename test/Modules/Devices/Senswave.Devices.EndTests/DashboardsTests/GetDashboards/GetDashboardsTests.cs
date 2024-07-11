using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestFixtures;

namespace Senswave.Devices.EndTests.DashboardsTests.GetDashboards;

[Collection("Base E2E Tests Collection")]
public class GetDashboardsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        await PostDashboard(deviceId);

        var response = await client.GetAsync($"{_baseDashboardsPath}?deviceId={deviceId}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDashboards()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        await PostDashboard(deviceId);
        await PostDashboard(deviceId);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDashboardsPath}?deviceId={deviceId}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);

        var items = JsonSerializer.Deserialize<DashboardListDto>(responseContent) ?? new();
        Assert.True(items.Dashboards.Count() == 2);
    }
}
