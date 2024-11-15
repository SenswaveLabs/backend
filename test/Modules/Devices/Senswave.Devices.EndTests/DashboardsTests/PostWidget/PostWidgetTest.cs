using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;

namespace Senswave.Devices.EndTests.DashboardsTests.PostWidget;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class PostWidgetTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var request = new PostWidgetRequest().Serialize();

        // Act
        var response = await client.PostAsync(_baseWidgetsPath, request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotPostWidgetToNotHisDashboard()
    {
        // Arrange
        var malicious = CreateClient();
        await AuthorizeClientAsUser(malicious);

        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var request = CreateRequest(dashboard, operation);

        // Act
        await AuthorizeClientAsAdmin(malicious);
        var response = await malicious.PostAsync(_baseWidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanNotPostWidgetWithNotHisOperation()
    {
        // Arrange
        var malicious = CreateClient();

        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var request = CreateRequest(dashboard, operation);

        // Act
        await AuthorizeClientAsAdmin(malicious);
        var response = await malicious.PostAsync(_baseWidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanCreateWidget()
    {
        // Arrange
        var client = CreateClient();

        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var request = CreateRequest(dashboard, operation);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseWidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task ValidationWorking()
    {
        // Arrange
        var client = CreateClient();

        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);

        var tooLongNameRequest = CreateRequest(dashboard, operation);
        tooLongNameRequest.Name = $"{Guid.NewGuid()}{Guid.NewGuid()}{Guid.NewGuid()}{Guid.NewGuid()}";

        var wrongSwitchConf = CreateRequest(dashboard, operation); 
        wrongSwitchConf.WidgetType = "RadioButton";
        wrongSwitchConf.WidgetConfiguration = "{\"onVale\": \"on\",\"offValue\": \"off\"}";

        var emptyConf = CreateRequest(dashboard, operation);
        wrongSwitchConf.WidgetType = "RadioButton";
        emptyConf.WidgetConfiguration = "";

        var nonExistingWidgetType = CreateRequest(dashboard, operation);
        nonExistingWidgetType.WidgetType = "WRONG";

        // Act
        await AuthorizeClientAsUser(client);
        var wrongResponse1 = await client.PostAsync(_baseWidgetsPath, tooLongNameRequest.Serialize());
        var wrongResponse2 = await client.PostAsync(_baseWidgetsPath, wrongSwitchConf.Serialize());
        var wrongResponse3 = await client.PostAsync(_baseWidgetsPath, emptyConf.Serialize());
        var wrongResponse4 = await client.PostAsync(_baseWidgetsPath, nonExistingWidgetType.Serialize());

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
        var client = CreateClient();

        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);

        var request = CreateRequest(dashboard, operation);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseWidgetsPath, request.Serialize());
        var wrongResponse = await client.PostAsync(_baseWidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, wrongResponse.StatusCode);
    }

    [Fact]
    public async Task OperationAndDashboardMustHaveTheSameDevice()
    {
        // Arrange
        var client = CreateClient();

        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        var deviceId1 = await PostDevice(homeId);
        var deviceId2 = await PostDevice(homeId);
        
        var dashboard = await PostDashboard(deviceId1);
        var operation = await PostBooleanOperation(deviceId2);
        var request = CreateRequest(dashboard, operation);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(_baseWidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task UserWithProperPrivilegeCanPostWidget(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var request = CreateRequest(dashboard, operation);

        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId }, new List<string> { privilege }));

        // Act
        var response = await friend.PostAsync(_baseWidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData(_getPrivilege)]
    [InlineData(_invokePrivilege)]
    public async Task UserWithNonProperPrivilegeCanNotPostWidget(string privilege)
    {
        // Arrange
        var friend = CreateClient();
        await AuthorizeClientAsAdmin(friend);
        
        var broker = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(broker, homeId);
        
        var deviceId = await PostDevice(homeId);
        var dashboard = await PostDashboard(deviceId);
        var operation = await PostBooleanOperation(deviceId);
        var request = CreateRequest(dashboard, operation);

        await PrepareDeviceSharing(PostDeviceSharingsRequest.PrepareRequest(
            new List<Guid> { deviceId }, new List<string> { privilege }));

        // Act
        var response = await friend.PostAsync(_baseWidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    private static PostWidgetRequest CreateRequest(Guid dashboardId, Guid operationId)
        => new()
        {
            DashboardId = dashboardId,
            OperationId = operationId,

            Icon = "bandage-outline",
            Name = "Widget" + Guid.NewGuid(),
            WidgetType = "Switch",
            WidgetConfiguration = "{\"onValue\": \"on\",\"offValue\": \"off\"}",

            Position = new PositionRequestModel
            {
                X = 0,
                Y = 0,
                Height = 1,
                Width = 1
            }
        };
}