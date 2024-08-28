using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.DashboardsTests.DeleteDashboard;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteDashboardTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var guids = await Arrange();
        
        // Act
        var response = await client.DeleteAsync($"{_baseDashboardsPath}/{guids["dashboard"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteDashboard()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var guids = await Arrange();
        
        // Act
        var response = await client.DeleteAsync($"{_baseDashboardsPath}/{guids["dashboard"]}");
        var getWidgetResponse = await client.GetAsync($"{_baseWidgetsPath}/{guids["widget"]}");
        var getOperationResponse = await client.GetAsync($"{_baseOperationsPath}/{guids["operation"]}");
        var getDashboardResponse = await client.GetAsync($"{_baseDashboardsPath}/{guids["dashboard"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getDashboardResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getWidgetResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getOperationResponse.StatusCode);        
    }
    
    [Fact]
    public async Task UserCanNotDeleteNonExistingDashboard()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var guids = await Arrange();
        
        // Act
        var response = await client.DeleteAsync($"{_baseDashboardsPath}/{Guid.NewGuid()}");
        var getWidgetResponse = await client.GetAsync($"{_baseWidgetsPath}/{guids["widget"]}");
        var getOperationResponse = await client.GetAsync($"{_baseOperationsPath}/{guids["operation"]}");
        var getDashboardResponse = await client.GetAsync($"{_baseDashboardsPath}/{guids["dashboard"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getDashboardResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getWidgetResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getOperationResponse.StatusCode);         
    }
    
    [Fact]
    public async Task MaliciousCanNotDeleteDashboard()
    {
        // Arrange
        var malicious = CreateClient();
        await AuthorizeClientAsAdmin(malicious);
        
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        
        var guids = await Arrange();
        
        // Act
        var response = await malicious.DeleteAsync($"{_baseDashboardsPath}/{guids["dashboard"]}");
        var getWidgetResponse = await client.GetAsync($"{_baseWidgetsPath}/{guids["widget"]}");
        var getOperationResponse = await client.GetAsync($"{_baseOperationsPath}/{guids["operation"]}");
        var getDashboardResponse = await client.GetAsync($"{_baseDashboardsPath}/{guids["dashboard"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getDashboardResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getWidgetResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getOperationResponse.StatusCode);         
    }
    
    private async Task<Dictionary<string, Guid>> Arrange()
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var dashboard = await PostDashboard(device);
        var operation = await PostBooleanOperation(device);
        var widget = await PostSwitchWidget(operation, dashboard);

        return new Dictionary<string, Guid>
        {
            {"dashboard", dashboard}, {"operation", operation}, {"widget", widget}
        };
    }
}