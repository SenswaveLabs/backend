using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Widgets.Types;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class RadioTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task CanCreateRadio()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostOptionsOperation(device);
        var request = CreateRequest(operation);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task InvalidOption()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostOptionsOperation(device);
        var request = CreateRequest(operation);
        request["configuration"]!["options"] = new JsonArray(
            new JsonObject
            {
                ["displayName"] = "Option 1",
                ["icon"] = "Icon1",
                ["optionName"] = "Option1"
            },
            new JsonObject
            {
                ["displayName"] = "Option 2",
                ["icon"] = "Icon2",
                ["optionName"] = "Option213"
            }
        );

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task LackOfOptions()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostOptionsOperation(device);
        var request = CreateRequest(operation);
        request["configuration"]!["options"] = new JsonArray();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static JsonObject CreateRequest(Guid operationId) => RequestFactory.CreatePostWidget(
        operationId: operationId,
        type: "Radio",
        name: Guid.NewGuid().ToString(),
        config: new()
        {
            ["options"] = new JsonArray(
                new JsonObject 
                { 
                    ["displayName"] = "Option 1",
                    ["icon"] = "Icon1", 
                    ["optionName"] = "Option1" 
                },
                new JsonObject 
                { 
                    ["displayName"] = "Option 2",
                    ["icon"] = "Icon1", 
                    ["optionName"] = "Option2" 
                },
                new JsonObject 
                { 
                    ["displayName"] = "Option 3", 
                    ["icon"] = "Icon31", 
                    ["optionName"] = "Option3" 
                }
            )
        });
}
