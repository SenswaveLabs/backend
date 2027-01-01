using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Operations;

[Trait("Collection", "EndTest")]
public class DeleteOperationTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, _, operation) = await TestInitialize();

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanDeleteOperation()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var (_, _, operation) = await TestInitialize();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");
        var checkExistenceResponse = await client.GetAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, checkExistenceResponse.StatusCode);
    }

    [Fact]
    public async Task DataPointOfDeletedOperationCanBeUsedByAnotherDevice()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (home, _, operation) = await TestInitialize();
        var otherOperation = await PostBooleanOperation(await PostDevice(home));
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var dataPoint = await context.Operations
            .Where(x => x.Id == operation)
            .Select(x => x.DataPointId!.Value)
            .FirstAsync();
        var take = new JsonObject { ["dataPointId"] = dataPoint };

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");
        var checkExistenceResponse = await client.GetAsync($"{Paths.OperationsPath}/{operation}");
        var takeResponse = await client.PatchAsync($"{Paths.OperationsPath}/{otherOperation}", take.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, checkExistenceResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, takeResponse.StatusCode);
    }

    [Fact]
    public async Task DeletesTheWidgetsAndTheirPositions()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, device, operation) = await TestInitialize();
        var otherOperation = await PostBooleanOperation(device);
        var (widget, otherWidget) = (await PostButtonWidget(operation), await PostButtonWidget(otherOperation));
        var (sharedDashboard, dashboard) = (await PostDashboard(device), await PostDashboard(device));
        await SetWidgetOnDashboard(sharedDashboard, widget);
        await SetWidgetOnDashboard(dashboard, widget);
        var place = new JsonObject { ["widgetId"] = otherWidget, ["row"] = 2, ["rowSpan"] = 1, ["column"] = 1, ["columnSpan"] = 2 };
        var placed = await client.PutAsync($"{Paths.DashboardsPath}/{sharedDashboard}/widgets", place.Serialize());
        Assert.Equal(HttpStatusCode.NoContent, placed.StatusCode);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"{Paths.WidgetsPath}/{widget}")).StatusCode);
        Assert.Empty(await PositionedWidgets(client, dashboard));

        var position = Assert.Single(await PositionedWidgets(client, sharedDashboard))!;
        Assert.True(JsonNode.DeepEquals(place, position));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Paths.OperationsPath}/{otherOperation}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Paths.WidgetsPath}/{otherWidget}")).StatusCode);
    }

    [Fact]
    public async Task DeletesTheHistoryOfTheOperation()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, device, operation) = await TestInitialize();
        var otherOperation = await PostBooleanOperation(device);
        await SetOperationValue(operation, true);
        await SetOperationValue(otherOperation, true);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        Assert.False(await context.OperationValues.AnyAsync(x => x.OperationId == operation));
        Assert.True(await context.OperationValues.AnyAsync(x => x.OperationId == otherOperation));
    }

    [Fact]
    public async Task SwitchTileOfTheOperationGoesBackToDefault()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, device, operation) = await TestInitialize();
        await PatchDeviceWithSwitchTile(device, operation);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("Default", (await GetDevice(client, device))["tile"]!["type"]!.GetValue<string>());

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var tile = await context.DeviceTiles.SingleAsync(x => x.DeviceId == device);
        Assert.Equal(DeviceTileType.Default, tile.Type);
        Assert.Null(tile.SwitchOperationId);
        Assert.Empty(tile.Configuration);
    }

    [Fact]
    public async Task PresenceOfTheOperationGoesBackToDefault()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, device, operation) = await TestInitialize();
        await PatchDeviceWithBooleanPresence(device, operation);
        Assert.Equal("BooleanOperation", (await GetDevice(client, device))["presence"]!["type"]!.GetValue<string>());

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var presence = Assert.Single(await context.DevicePresence.Where(x => x.DeviceId == device).ToListAsync());
        Assert.Equal(DevicePresenceType.Default, presence.Type);
        Assert.Null(presence.OperationId);
    }

    [Fact]
    public async Task TileAndPresenceOfAnotherOperationStay()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, device, operation) = await TestInitialize();
        var otherOperation = await PostBooleanOperation(device);
        await PatchDeviceWithSwitchTile(device, otherOperation);
        await PatchDeviceWithBooleanPresence(device, otherOperation);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var read = await GetDevice(client, device);
        Assert.Equal("Switch", read["tile"]!["type"]!.GetValue<string>());
        Assert.Equal("BooleanOperation", read["presence"]!["type"]!.GetValue<string>());
    }

    [Fact]
    public async Task FailsOnInvalidOperationGuid()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MaliciousCanNotOperate()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var malicious = CreateUnauthorizedClient();
        var (_, _, operation) = await TestInitialize();

        // Act
        await AuthorizeClientAsIntruder(malicious);
        var response = await malicious.DeleteAsync($"{Paths.OperationsPath}/{operation}");

        await AuthorizeClientAsUser(client);
        var checkExistenceResponse = await client.GetAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, checkExistenceResponse.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ManageDevicePrivileges))]
    public async Task FriendCanOperate(string privilege)
    {
        // Arrange
        var friend = CreateUnauthorizedClient();
        var (home, _, operation) = await TestInitialize();

        // Act
        await AuthorizeClientAsAdmin(friend);
        await PrepareHomeSharingForAdmin(home, privilege);

        var response = await friend.DeleteAsync($"{Paths.OperationsPath}/{operation}");
        var checkExistenceResponse = await friend.GetAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, checkExistenceResponse.StatusCode);
    }

    [Theory]
    [MemberData(nameof(NotManageDevicePrivileges))]
    public async Task FriendCanNotOperate(string privilege)
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var friend = CreateUnauthorizedClient();
        var (home, device, operation) = await TestInitialize();

        // Act
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(privilege, device);

        await AuthorizeClientAsAdmin(friend);
        var response = await friend.DeleteAsync($"{Paths.OperationsPath}/{operation}");

        await AuthorizeClientAsUser(client);
        var checkExistenceResponse = await client.GetAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, checkExistenceResponse.StatusCode);
    }

    private static Task<JsonNode> GetDevice(HttpClient client, Guid device) => GetJson(client, $"{Paths.DevicesPath}/{device}");

    private static async Task<JsonArray> PositionedWidgets(HttpClient client, Guid dashboard)
        => (await GetJson(client, $"{Paths.DashboardsPath}/{dashboard}"))["configuration"]!["positionedWidgets"]!.AsArray();

    private static async Task<JsonNode> GetJson(HttpClient client, string path)
        => JsonNode.Parse(await client.GetStringAsync(path))!;

    private async Task<(Guid, Guid, Guid)> TestInitialize()
    {
        var brokerId = await PostBroker();
        var homeId = await PostHome();
        await PutBrokerForHome(brokerId, homeId);
        var deviceId = await PostDevice(homeId);
        var operationId = await PostBooleanOperation(deviceId);
        return (homeId, deviceId, operationId);
    }
}
