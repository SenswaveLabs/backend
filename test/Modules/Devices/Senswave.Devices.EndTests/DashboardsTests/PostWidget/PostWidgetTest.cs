using Senswave.Devices.Domain.Enums;
using Senswave.TestInfrastructure.Extensions;

namespace Senswave.Devices.EndTests.DashboardsTests.PostWidget;

[Collection("Sequential")]
public class PostWidgetTest(TestApiFactory factory): BaseDeviceTest(factory)
{
    private const string _basePath = "api/devices/widgets";

    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = factory.CreateClient();
        var request = new PostWidgetTestDto().Serialize();
        
        // Act
        var response = await client.PostAsync(_basePath, request);
        
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotPostWidgetToNotHisDashboard()
    {
        // Arrange
        var malicious = factory.CreateClient();
        await AuthorizeClientAsUser(malicious);
        
        var dashboard = await EnsureUserHasDashboard(forAdmin:true);
        var operation = await EnsureUserHasOperation(forAdmin:false);

        var request = CreateRequest(dashboard, operation);
        
        // Act
        var response = await malicious.PostAsync(_basePath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanNotPostWidgetWithNotHisOperation()
    {
        // Arrange
        var malicious = factory.CreateClient();
        await AuthorizeClientAsUser(malicious);
        
        var dashboard = await EnsureUserHasDashboard(forAdmin:false);
        var operation = await EnsureUserHasOperation(forAdmin:true);

        var request = CreateRequest(dashboard, operation);
        
        // Act
        var response = await malicious.PostAsync(_basePath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task UserCanCreateWidget()
    {
        // Arrange
        var admin = factory.CreateClient();
        await AuthorizeClientAsAdmin(admin);
        
        var dashboard = await EnsureUserHasDashboard();
        var operation = await EnsureUserHasOperation();

        var request = CreateRequest(dashboard, operation);
        
        // Act
        var response = await admin.PostAsync(_basePath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task ValidationWorking()
    {
        // Arrange
        var admin = factory.CreateClient();
        await AuthorizeClientAsUser(admin);
        
        var dashboard = await EnsureUserHasDashboard();
        var operation = await EnsureUserHasOperation();

        var tooLongNameRequest = CreateRequest(dashboard, operation);
        tooLongNameRequest.Name = RandomString(101);

        var wrongSwitchConf = CreateRequest(dashboard, operation);
        wrongSwitchConf.WidgetConfiguration = "{\"onVale\": \"on\",\"offValue\": \"off\"}";

        var emptyConf = CreateRequest(dashboard, operation);
        emptyConf.WidgetConfiguration = "";

        var nonExistingWidgetType = CreateRequest(dashboard, operation);
        nonExistingWidgetType.WidgetType = "WRONG";
        
        // Act
        var wrongResponse1 = await admin.PostAsync(_basePath, tooLongNameRequest.Serialize());
        var wrongResponse2 = await admin.PostAsync(_basePath, wrongSwitchConf.Serialize());
        var wrongResponse3 = await admin.PostAsync(_basePath, emptyConf.Serialize());
        var wrongResponse4 = await admin.PostAsync(_basePath, nonExistingWidgetType.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse1.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse2.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse3.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse4.StatusCode);
    }
    
    [Fact]
    public async Task OnlyOneWidgetWithTheSameName()
    {
        // Arrange
        var admin = factory.CreateClient();
        await AuthorizeClientAsAdmin(admin);
        
        var dashboard = await EnsureUserHasDashboard();
        var operation = await EnsureUserHasOperation();

        var request = CreateRequest(dashboard, operation);
        
        // Act
        var response = await admin.PostAsync(_basePath, request.Serialize());
        var wrongResponse = await admin.PostAsync(_basePath, request.Serialize());
        
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, wrongResponse.StatusCode);
    }


    private PostWidgetTestDto CreateRequest(Guid dashboardId, Guid operationId)
    {
        return new PostWidgetTestDto
        {
            DashboardId = dashboardId,
            OperationId = operationId,

            Icon = "bandage-outline",
            Name = "Widget" + Guid.NewGuid(),
            WidgetType = "Switch",
            WidgetConfiguration = "{\"onValue\": \"on\",\"offValue\": \"off\"}",

            Position = new PositionTestDto
            {
                X = 0,
                Y = 0,
                Height = 1,
                Width = 1
            }
        };
    }
}