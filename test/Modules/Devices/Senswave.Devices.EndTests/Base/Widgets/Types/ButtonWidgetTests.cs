using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Widgets.Types;

[Collection("Base E2E Tests Collection")]
[Trait("Collection", "EndTest")]
public class ButtonWidgetTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task CanCreateIntegerButton()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostIntegerRangedOperation(device);

        var request = RequestFactory.CreatePostWidget(
            operationId: operation,
            type: "Button",
            name: Guid.NewGuid().ToString(),
            config: new()
            {
                ["value"] = 42
            });


        // Act
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CanCreateBooleanButton()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var request = RequestFactory.CreatePostWidget(
            operationId: operation,
            type: "Button",
            name: Guid.NewGuid().ToString(),
            config: new()
            {
                ["value"] = true
            });
        // Act
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());
        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task OptionButton()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostOptionsOperation(device);
        var request = RequestFactory.CreatePostWidget(
            operationId: operation,
            type: "Button",
            name: Guid.NewGuid().ToString(),
            config: new()
            {
                ["value"] = JsonValue.Create("Option3")
            });

        // Act
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

    }

    [Fact]
    public async Task HexColorButton()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostHexColorOperation(device);
        var request = RequestFactory.CreatePostWidget(
            operationId: operation,
            type: "Button",
            name: Guid.NewGuid().ToString(),
            config: new()
            {
                ["value"] = "#FF5733"
            });

        // Act
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task NumberButton()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostNumberOperation(device);
        var request = RequestFactory.CreatePostWidget(
            operationId: operation,
            type: "Button",
            name: Guid.NewGuid().ToString(),
            config: new()
            {
                ["value"] = 3.14
            });
        // Act
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task TextButton()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostTextOperation(device);
        var request = RequestFactory.CreatePostWidget(
            operationId: operation,
            type: "Button",
            name: Guid.NewGuid().ToString(),
            config: new()
            {
                ["value"] = "Hello World"
            });

        // Act
        var response = await client.PostAsync(Paths.WidgetsPath, request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
