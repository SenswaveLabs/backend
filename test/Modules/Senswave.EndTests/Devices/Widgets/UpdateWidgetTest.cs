using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Widgets;

[Trait("Collection", "EndTest")]
public class UpdateWidgetTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, _, _, widget) = await ArrangeButton();
        var request = new JsonObject { ["name"] = "New name" };

        // Act
        var response = await client.PatchAsync(WidgetPath(widget), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task StrangerCanNotUpdateWidget()
    {
        // Arrange
        var stranger = await AuthorizedAdmin();
        var (_, _, _, widget) = await ArrangeButton();
        var request = new JsonObject { ["name"] = "New name" };

        // Act
        var response = await stranger.PatchAsync(WidgetPath(widget), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MissingWidgetIsNotFound()
    {
        // Arrange
        var client = await AuthorizedUser();
        var request = new JsonObject { ["name"] = "New name" };

        // Act
        var response = await client.PatchAsync(WidgetPath(Guid.NewGuid()), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task FriendWithManageCanUpdateWidget(string privilege)
    {
        // Arrange
        var (home, device, _, widget) = await ArrangeButton();
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);
        var friend = await AuthorizedAdmin();
        var request = new JsonObject { ["name"] = "Friend name" };

        // Act
        var response = await friend.PatchAsync(WidgetPath(widget), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(NotManageDevicePrivileges))]
    public async Task FriendWithoutManageCanNotUpdateWidget(string privilege)
    {
        // Arrange
        var (home, device, _, widget) = await ArrangeButton();
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);
        var friend = await AuthorizedAdmin();
        var request = new JsonObject { ["name"] = "Friend name" };

        // Act
        var response = await friend.PatchAsync(WidgetPath(widget), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UserCanChangeNameOnly()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, widget) = await ArrangeButton();
        var before = await GetWidget(client, widget);
        var request = new JsonObject { ["name"] = "Changed name" };

        // Act
        var response = await client.PatchAsync(WidgetPath(widget), request.Serialize());
        var after = await GetWidget(client, widget);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("Changed name", after["name"]!.GetValue<string>());
        Assert.Equal(before["enabled"]!.GetValue<bool>(), after["enabled"]!.GetValue<bool>());
        Assert.True(JsonNode.DeepEquals(before["configuration"], after["configuration"]));
    }

    [Fact]
    public async Task UserCanChangeEnabledAndConfiguration()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, operation, widget) = await ArrangeButton();
        var before = await GetWidget(client, widget);
        var request = new JsonObject
        {
            ["enabled"] = false,
            ["configuration"] = new JsonObject { ["value"] = false },
            // Ignored: the type and the operation of a widget cannot change.
            ["type"] = "Switch",
            ["operationId"] = Guid.NewGuid(),
        };

        // Act
        var response = await client.PatchAsync(WidgetPath(widget), request.Serialize());
        var after = await GetWidget(client, widget);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(after["enabled"]!.GetValue<bool>());
        Assert.False(after["configuration"]!["value"]!.GetValue<bool>());
        Assert.Equal(before["name"]!.GetValue<string>(), after["name"]!.GetValue<string>());
        Assert.Equal("Button", after["type"]!.GetValue<string>());
        Assert.Equal(operation, after["operationId"]!.GetValue<Guid>());
    }

    [Fact]
    public async Task SameNameIsAccepted()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, widget) = await ArrangeButton();
        var before = await GetWidget(client, widget);
        var request = new JsonObject { ["name"] = before["name"]!.GetValue<string>() };

        // Act
        var response = await client.PatchAsync(WidgetPath(widget), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task NameOfAnotherWidgetOfOperationIsRejected()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, operation, widget) = await ArrangeButton();
        var other = await PostButtonWidget(operation);
        var otherName = (await GetWidget(client, other))["name"]!.GetValue<string>();
        var request = new JsonObject { ["name"] = otherName };

        // Act
        var response = await client.PatchAsync(WidgetPath(widget), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task InvalidNameIsRejected()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, _, _, widget) = await ArrangeButton();
        var request = new JsonObject { ["name"] = $"{Guid.NewGuid()}{Guid.NewGuid()}{Guid.NewGuid()}" };

        // Act
        var response = await client.PatchAsync(WidgetPath(widget), request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task InvalidConfigurationIsRejected()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostNumberRangedOperation(device);
        var widget = await PostSliderWidget(operation);
        var before = await GetWidget(client, widget);
        // A slider of a number operation needs a step.
        var request = new JsonObject { ["configuration"] = new JsonObject() };

        // Act
        var response = await client.PatchAsync(WidgetPath(widget), request.Serialize());
        var after = await GetWidget(client, widget);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(JsonNode.DeepEquals(before["configuration"], after["configuration"]));
    }

    private static string WidgetPath(Guid widgetId) => $"{Paths.WidgetsPath}/{widgetId}";

    private static async Task<JsonObject> GetWidget(HttpClient client, Guid widgetId)
    {
        var response = await client.GetAsync(WidgetPath(widgetId));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonSerializer.Deserialize<JsonObject>(await response.Content.ReadAsStringAsync())!;
    }

    private async Task<(Guid Home, Guid Device, Guid Operation, Guid Widget)> ArrangeButton()
    {
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);
        return (home, device, operation, widget);
    }
}
