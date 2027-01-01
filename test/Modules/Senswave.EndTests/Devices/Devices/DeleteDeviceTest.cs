using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.EndTests.Automations;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Devices;

[Trait("Collection", "EndTest")]
public class DeleteDeviceTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var device = await PostDevice(await PostHomeWithBroker());

        // Act
        var response = await client.DeleteAsync($"{Paths.DevicesPath}/{device}");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task OwnerCanDeleteDevice()
    {
        // Arrange
        var client = await AuthorizedUser();
        var device = await PostDevice(await PostHomeWithBroker());

        // Act
        var response = await client.DeleteAsync($"{Paths.DevicesPath}/{device}");
        var getResponse = await client.GetAsync($"{Paths.DevicesPath}/{device}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeletesEverythingThatTheDeviceOwnsAndNothingOfAnotherDevice()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        await PrepareHomeSharingForAdmin(home);
        var (deleted, other) = (await PostFullDevice(home), await PostFullDevice(home));
        Assert.DoesNotContain(0, (await CountRows(deleted)).Values);
        var otherRows = await CountRows(other);
        var otherDevice = await client.GetStringAsync($"{Paths.DevicesPath}/{other.Device}");

        // Act
        var response = await client.DeleteAsync($"{Paths.DevicesPath}/{deleted.Device}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"{Paths.DevicesPath}/{deleted.Device}")).StatusCode);
        Assert.All(await CountRows(deleted), table => Assert.Equal(0, table.Value));
        Assert.Equal(otherRows, await CountRows(other));
        Assert.Equal(otherDevice, await client.GetStringAsync($"{Paths.DevicesPath}/{other.Device}"));
    }

    [Fact]
    public async Task SubscriptionsStayAndAnotherDeviceCanUseThem()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        Guid[] dataPoints =
        [
            await GetDataPointId(await PostBooleanOperation(device)),
            await GetDataPointId(await PostBooleanOperation(device))
        ];
        var otherOperation = await PostBooleanOperation(await PostDevice(home));

        // Act
        var response = await client.DeleteAsync($"{Paths.DevicesPath}/{device}");
        var takeResponse = await client.PatchAsync(
            $"{Paths.OperationsPath}/{otherOperation}", new JsonObject { ["dataPointId"] = dataPoints[0] }.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, takeResponse.StatusCode);
        Assert.Equal(dataPoints[0], await GetDataPointId(otherOperation));

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        Assert.Equal(2, await context.Subscribtions.CountAsync(x => dataPoints.Contains(x.Id)));
    }

    [Fact]
    public async Task AutomationNamesTheDeletedOperationsInItsReview()
    {
        // Arrange
        var client = await AuthorizedUser();
        var entities = await SetUpTestEntities();
        var kept = await PostBooleanOperation(await PostDevice(entities.HomeId));
        var automationId = await PostAutomation(
            entities.HomeId,
            [CreateCondition(entities.OperationId1)],
            [CreateResult(entities.OperationId2, JsonValue.Create(1)), CreateResult(kept)]);
        var firstName = await GetOperationName(client, entities.OperationId1);
        var secondName = await GetOperationName(client, entities.OperationId2);

        // Act
        var response = await client.DeleteAsync($"{Paths.DevicesPath}/{entities.DeviceId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var automation = await AutomationAssertions.GetAutomation(client, automationId);
        Assert.False(automation["isEnabled"]!.GetValue<bool>());
        Assert.True(automation["review"]!["requiresReview"]!.GetValue<bool>());

        var description = automation["review"]!["description"]!.GetValue<string>();
        Assert.Contains(firstName, description);
        Assert.Contains(secondName, description);

        Assert.Empty(automation["conditions"]!.AsArray());
        Assert.Equal(kept, Assert.Single(automation["results"]!.AsArray())!["operationId"]!.GetValue<Guid>());
    }

    [Fact]
    public async Task FriendWhoManagesTheHomeCanNotDeleteDevice()
    {
        // Arrange
        var owner = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        await PrepareHomeSharingForAdmin(home, ManagePrivilege);
        var content = await PostFullDevice(home);
        var automationId = await PostAutomation(
            home, [CreateCondition(content.Operations[0])], [CreateResult(content.Operations[1])]);
        var automation = await AutomationAssertions.GetAutomation(owner, automationId);
        var rows = await CountRows(content);
        var friend = await AuthorizedAdmin();

        // Act
        var response = await friend.DeleteAsync($"{Paths.DevicesPath}/{content.Device}");

        // Assert
        await AutomationAssertions.AssertError(response, HttpStatusCode.Forbidden, "AccessDenied");
        Assert.Equal(rows, await CountRows(content));
        Assert.True(JsonNode.DeepEquals(automation, await AutomationAssertions.GetAutomation(owner, automationId)));
    }

    [Fact]
    public async Task MaliciousUserCanNotDeleteDevice()
    {
        // Arrange
        var client = await AuthorizedUser();
        var malicious = await AuthorizedIntruder();
        var device = await PostDevice(await PostHomeWithBroker());

        // Act
        var response = await malicious.DeleteAsync($"{Paths.DevicesPath}/{device}");
        var getResponse = await client.GetAsync($"{Paths.DevicesPath}/{device}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    private sealed record FullDevice(Guid Device, Guid[] Operations, Guid Widget, Guid Dashboard, Guid LeftoverDataPoint);

    private async Task<FullDevice> PostFullDevice(Guid home)
    {
        var device = await PostDevice(home);
        Guid[] operations = [await PostBooleanOperation(device), await PostBooleanOperation(device)];
        await SetOperationValue(operations[0], true);
        await SetOperationValue(operations[1], true);

        var widget = await PostButtonWidget(operations[0]);
        var dashboard = await PostDashboard(device);
        await SetWidgetOnDashboard(dashboard, widget);
        await PatchDeviceWithSwitchTile(device, operations[0]);
        await PatchDeviceWithBooleanPresence(device, operations[1]);
        await PrepareDeviceSharing(ManagePrivilege, device);

        var leftoverDataPoint = Guid.NewGuid();
        await AddLeftoverDataPoint(device, leftoverDataPoint);

        return new FullDevice(device, operations, widget, dashboard, leftoverDataPoint);
    }

    private async Task<Dictionary<string, int>> CountRows(FullDevice content)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        return new Dictionary<string, int>
        {
            ["Devices"] = await context.Devices.CountAsync(x => x.Id == content.Device),
            ["Operations"] = await context.Operations.CountAsync(x => content.Operations.Contains(x.Id)),
            ["OperationValues"] = await context.OperationValues.CountAsync(x => content.Operations.Contains(x.OperationId)),
            ["Widgets"] = await context.Widgets.CountAsync(x => x.Id == content.Widget),
            ["Dashboards"] = await context.Dashboards.CountAsync(x => x.Id == content.Dashboard),
            ["DeviceTiles"] = await context.DeviceTiles.CountAsync(x => x.DeviceId == content.Device),
            ["DevicePresence"] = await context.DevicePresence.CountAsync(x => x.DeviceId == content.Device),
            ["DeviceSharing"] = await context.DeviceSharings.CountAsync(x => x.DeviceId == content.Device),
            ["DataPoints"] = await context.DataPoints.CountAsync(x => x.DeviceId == content.Device),
            ["LeftoverDataPoint"] = await context.DataPoints.CountAsync(x => x.Id == content.LeftoverDataPoint)
        };
    }

    private async Task<Guid> GetDataPointId(Guid operation)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        return await context.Operations
            .Where(x => x.Id == operation)
            .Select(x => x.DataPointId!.Value)
            .FirstAsync();
    }

    private static async Task<string> GetOperationName(HttpClient client, Guid operation)
        => JsonNode.Parse(await client.GetStringAsync($"{Paths.OperationsPath}/{operation}"))!["name"]!.GetValue<string>();
}
