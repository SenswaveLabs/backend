using Senswave.Devices.EndTests.Models;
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
        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var widgetId = await PostButtonWidget(operationId);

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
    public async Task BrokerMustBeConnected()
    {
        // Arrange
        var client = CreateClient();
        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var widgetId = await PostButtonWidget(operationId);

        var action = new ActionRequest
        {
            Value = ""
        }.Serialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{Paths.WidgetsPath}/{widgetId}/action", action);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task MalciousCannotInvoke()
    {
        // Arrange
        var malcious = CreateClient();
        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var widgetId = await PostButtonWidget(operationId);

        var action = new ActionRequest
        {
            Value = ""
        }.Serialize();

        // Act
        await AuthorizeClientAsAdmin(malcious);
        var response = await malcious.PostAsync($"{Paths.WidgetsPath}/{widgetId}/action", action);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
