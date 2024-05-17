using Senswave.TestInfrastructure.BaseTest;

namespace Senswave.Devices.EndTests.DashboardsTests.GetWidget;

[Collection("Sequential")]
public class GetWidgetTest(TestApiFactory factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var admin = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var widget = await PostSwitchWidget(operation, dashboard);
        var response = await admin.GetAsync($"{_baseWidgetsPath}/{widget}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisWidget()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var widget = await PostSwitchWidget(operation, dashboard);
        await AuthorizeClientAsUser(client);
        var response = await client.GetAsync($"{_baseWidgetsPath}/{widget}");
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanNotStealWidget()
    {
        // Arrange
        var stealer = Factory.CreateClient();

        // Act
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var widget = await PostSwitchWidget(operation, dashboard);
        await AuthorizeClientAsAdmin(stealer);
        var response = await stealer.GetAsync($"{_baseWidgetsPath}/{widget}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}