using Senswave.TestInfrastructure.BaseTest;

namespace Senswave.Devices.EndTests.DashboardsTests.GetDashboard;

[Collection("Sequential")]
public class GetDashboardTests(TestApiFactory factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);

        var response = await client.GetAsync($"{_baseDashboardsPath}/{dashboard}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDashboard()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);

        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseDashboardsPath}/{dashboard}");
        var responseContent = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Content);
    }
}
