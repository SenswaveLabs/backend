namespace Senswave.Devices.EndTests.DashboardsTests.GetWidget;

[Collection("Sequential")]
public class GetWidgetTest(TestApiFactory factory) : BaseDeviceTest(factory)
{

    private const string BasePath = "/api/devices/widgets";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var admin = Factory.CreateClient();
        var widgetId = await EnsureUserHasWidget();
        
        // Act
        var response = await admin.GetAsync($"{BasePath}/{widgetId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanGetHisWidget()
    {
        // Arrange
        var admin = Factory.CreateClient();
        var widgetId = await EnsureUserHasWidget();
        await AuthorizeClientAsAdmin(admin);
        
        // Act
        var response = await admin.GetAsync($"{BasePath}/{widgetId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanNotStealWidget()
    {
        // Arrange
        var stealer = Factory.CreateClient();
        var widgetId = await EnsureUserHasWidget(forAdmin:true);
        await AuthorizeClientAsUser(stealer);
        
        // Act
        var response = await stealer.GetAsync($"{BasePath}/{widgetId}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}