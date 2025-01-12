using Senswave.Devices.EndTests.Models;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.Base.Widgets;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class ActionTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateClient();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var dashboard = await PostDashboard(deviceId);
        var widgetId = await PostSwitchWidget(operationId, dashboard);

        var action = new ActionRequest
        {
            Value = ""
        }.Serialize();

        // Act
        var response = await client.PostAsync($"{Paths.WidgetsPath}/{widgetId}/action", action);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ActionFailsIfNoWorkingBroker()
    {
        // Arrange
        var client = CreateClient();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var dashboard = await PostDashboard(deviceId);
        var widgetId = await PostSwitchWidget(operationId, dashboard);

        var action = new ActionRequest
        {
            Value = "false"
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{Paths.WidgetsPath}/{widgetId}/action", action);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IfNotOwnerCanNotInvokeAction()
    {
        // Arrange
        var client = CreateClient();
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var dashboard = await PostDashboard(deviceId);
        var widgetId = await PostSwitchWidget(operationId, dashboard);

        var action = new ActionRequest
        {
            Value = "false"
        }.Serialize();

        // Act
        await AuthorizeClientAsAdmin(client);
        var response = await client.PostAsync($"{Paths.WidgetsPath}/{widgetId}/action", action);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
