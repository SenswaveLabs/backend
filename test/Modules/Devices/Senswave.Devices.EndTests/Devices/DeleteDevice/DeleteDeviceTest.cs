using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.DevicesTests.DeleteDevice;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class DeleteDeviceTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var items = await Arrange();
        
        // Act
        var response = await client.DeleteAsync($"{_baseDevicesPath}/{items["device"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task ClientCanDeleteDevice()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var items = await Arrange(postDashboard:false, postOperation:false);
        
        // Act
        var response = await client.DeleteAsync($"{_baseDevicesPath}/{items["device"]}");
        var getResponse = await client.GetAsync($"{_baseDevicesPath}/{items["device"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
    
    [Fact]
    public async Task ClientCanNotDeleteDeviceWhenHasGotOperation()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var items = await Arrange(postDashboard:false, postOperation:true);
        
        // Act
        var response = await client.DeleteAsync($"{_baseDevicesPath}/{items["device"]}");
        var getResponse = await client.GetAsync($"{_baseDevicesPath}/{items["device"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }
    
    [Fact]
    public async Task ClientCanNotDeleteDeviceWhenHasGotDashboard()
    {
        // Arrange
        var client = CreateClient();
        await AuthorizeClientAsUser(client);
        var items = await Arrange(postDashboard:true, postOperation:false);
        
        // Act
        var response = await client.DeleteAsync($"{_baseDevicesPath}/{items["device"]}");
        var getResponse = await client.GetAsync($"{_baseDevicesPath}/{items["device"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }
    
    [Fact]
    public async Task MaliciousUserCanNotDeleteDevice()
    {
        // Arrange
        var client = CreateClient();
        var malicious = CreateClient();
        await AuthorizeClientAsUser(client);
        await AuthorizeClientAsAdmin(malicious);
            
        var items = await Arrange(postDashboard:false, postOperation:false);
        
        // Act
        var response = await malicious.DeleteAsync($"{_baseDevicesPath}/{items["device"]}");
        var getResponse = await client.GetAsync($"{_baseDevicesPath}/{items["device"]}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }
    
    private async Task<Dictionary<string, Guid>> Arrange(bool postDashboard=true, bool postOperation=true)
    {
        var items = new Dictionary<string, Guid> 
            { { "home", await PostHome() }, { "broker", await PostBroker() } };
        
        await PutBrokerForHome(items["broker"], items["home"]);
        items["device"] = await PostDevice(items["home"]);
        if (postDashboard)
            items["dashboard"] = await PostDashboard(items["device"]);
            
        if (postOperation)
            items["operation"] = await PostBooleanOperation(items["device"]);
        
        return items;
    }
}