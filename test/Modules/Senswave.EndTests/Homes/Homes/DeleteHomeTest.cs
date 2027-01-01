using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Infrastructure;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.EndTests.Automations;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Homes.Homes;

[Trait("Collection", "EndTest")]
public class DeleteHomeTest(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ShouldBeSecuredEndpoint()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var id = await PostHome();
        var path = $"{Paths.HomesPath}/{id}";
        var response = await client.DeleteAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CanNotDeleteNotExistingHome()
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        var randomGuid = Guid.NewGuid();

        // Act
        await AuthorizeClientAsUser(client);
        var path = $"{Paths.HomesPath}/{randomGuid}";
        var response = await client.DeleteAsync(path);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UserCanDeleteExistingHome()
    {
        // Arrange
        var client = CreateUnauthorizedClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsUser(client);
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{id}");
        var getResponse = await client.GetAsync($"{Paths.HomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task UserCanNotDeleteAnotherUserHome()
    {
        // Arrange
        var admin = CreateUnauthorizedClient();
        var client = CreateUnauthorizedClient();

        // Act
        var id = await PostHome();
        await AuthorizeClientAsAdmin(admin);
        await AuthorizeClientAsUser(client);
        var adminResponse = await admin.DeleteAsync($"{Paths.HomesPath}/{id}");
        var clientResponse = await client.DeleteAsync($"{Paths.HomesPath}/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, clientResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, adminResponse.StatusCode);

    }

    [Fact]
    public async Task DeletesEverythingInTheHomeAndNothingOfAnotherHome()
    {
        // Arrange
        var client = await AuthorizedUser();
        var friend = await AuthorizedAdmin();
        var (deleted, other) = (await PostFullHome(), await PostFullHome());
        Assert.DoesNotContain(0, (await CountRows(deleted)).Values);
        var otherRows = await CountRows(other);

        // Act
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{deleted.Home}");
        var secondResponse = await client.DeleteAsync($"{Paths.HomesPath}/{deleted.Home}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await AutomationAssertions.AssertError(secondResponse, HttpStatusCode.NotFound, "HomeNotFound");
        Assert.All(await CountRows(deleted), table => Assert.Equal(0, table.Value));
        Assert.Equal(otherRows, await CountRows(other));

        foreach (var reader in new[] { client, friend })
        {
            await AssertStatus(reader, HttpStatusCode.NotFound, deleted);
            await AssertStatus(reader, HttpStatusCode.OK, other);
        }
    }

    [Fact]
    public async Task BrokerAndSubscriptionsStayAndAnotherHomeCanUseThem()
    {
        // Arrange
        var client = await AuthorizedUser();
        var content = await PostFullHome();
        var otherHome = await PostHome();

        // Act
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{content.Home}");
        await PutBrokerForHome(content.Broker, otherHome);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Services.CreateScope();
        var homes = scope.ServiceProvider.GetRequiredService<HomesContext>();
        var dataSources = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        Assert.Equal(otherHome, (await homes.DataSourceReferences.SingleAsync(x => x.DataSourceId == content.Broker)).HomeId);
        Assert.Equal(2, await dataSources.Subscribtions.CountAsync(x => x.BrokerId == content.Broker));
    }

    [Fact]
    public async Task FriendWhoManagesTheHomeCanNotDeleteIt()
    {
        // Arrange
        var content = await PostFullHome();
        var rows = await CountRows(content);
        var friend = await AuthorizedAdmin();

        // Act
        var response = await friend.DeleteAsync($"{Paths.HomesPath}/{content.Home}");

        // Assert
        await AutomationAssertions.AssertError(response, HttpStatusCode.Forbidden, "AccessDenied");
        Assert.Equal(rows, await CountRows(content));
    }

    [Fact]
    public async Task MaliciousUserCanNotDeleteHome()
    {
        // Arrange
        var content = await PostFullHome();
        var rows = await CountRows(content);
        var malicious = await AuthorizedIntruder();

        // Act
        var response = await malicious.DeleteAsync($"{Paths.HomesPath}/{content.Home}");

        // Assert
        await AutomationAssertions.AssertError(response, HttpStatusCode.NotFound, "HomeNotFound");
        Assert.Equal(rows, await CountRows(content));
    }

    private sealed record FullHome(
        Guid Home, Guid Broker, Guid Room, Guid[] Devices, Guid[] Operations, Guid Widget, Guid Dashboard, Guid Automation);

    private async Task<FullHome> PostFullHome()
    {
        var home = await PostHome();
        var broker = await PostBroker();
        await PutBrokerForHome(broker, home);
        await PrepareHomeSharingForAdmin(home);
        var room = await PostRoom(home);

        Guid[] devices = [await PostDevice(home, room), await PostDevice(home)];
        Guid[] operations = [await PostBooleanOperation(devices[0]), await PostBooleanOperation(devices[1])];
        await SetOperationValue(operations[0], true);
        var widget = await PostButtonWidget(operations[0]);
        var dashboard = await PostDashboard(devices[1]);
        var automation = await PostAutomation(
            home, [CreateCondition(operations[0])], [CreateResult(operations[1])], [CreateTrigger(operations[0])]);

        return new FullHome(home, broker, room, devices, operations, widget, dashboard, automation);
    }

    private async Task<Dictionary<string, int>> CountRows(FullHome content)
    {
        using var scope = Services.CreateScope();
        var homes = scope.ServiceProvider.GetRequiredService<HomesContext>();
        var devices = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var automations = scope.ServiceProvider.GetRequiredService<AutomationsContext>();

        return new Dictionary<string, int>
        {
            ["Homes"] = await homes.Homes.CountAsync(x => x.Id == content.Home),
            ["Rooms"] = await homes.Rooms.CountAsync(x => x.Id == content.Room),
            ["HomeSharings"] = await homes.HomeSharings.CountAsync(x => x.HomeId == content.Home),
            ["DataSourceReferences"] = await homes.DataSourceReferences.CountAsync(x => x.HomeId == content.Home),
            ["DevicesHomeReferences"] = await devices.HomeReferences.CountAsync(x => x.HomeId == content.Home),
            ["Devices"] = await devices.Devices.CountAsync(x => content.Devices.Contains(x.Id)),
            ["Operations"] = await devices.Operations.CountAsync(x => content.Operations.Contains(x.Id)),
            ["OperationValues"] = await devices.OperationValues.CountAsync(x => content.Operations.Contains(x.OperationId)),
            ["Widgets"] = await devices.Widgets.CountAsync(x => x.Id == content.Widget),
            ["Dashboards"] = await devices.Dashboards.CountAsync(x => x.Id == content.Dashboard),
            ["AutomationsHomeReferences"] = await automations.HomeReferences.CountAsync(x => x.HomeId == content.Home),
            ["Automations"] = await automations.Automations.CountAsync(x => x.Id == content.Automation),
            ["AutomationTriggers"] = await automations.AutomationTriggers.CountAsync(x => x.Automation.Id == content.Automation),
            ["AutomationConditions"] = await automations.AutomationConditions.CountAsync(x => x.Automation.Id == content.Automation),
            ["AutomationResults"] = await automations.AutomationResults.CountAsync(x => x.Automation.Id == content.Automation)
        };
    }

    private static async Task AssertStatus(HttpClient client, HttpStatusCode expected, FullHome content)
    {
        foreach (var path in new[]
        {
            $"{Paths.HomesPath}/{content.Home}",
            Paths.RoomPath(content.Home, content.Room),
            $"{Paths.DevicesPath}/{content.Devices[0]}",
            $"{Paths.DevicesPath}/{content.Devices[1]}",
            $"{Paths.OperationsPath}/{content.Operations[0]}",
            $"{Paths.WidgetsPath}/{content.Widget}",
            $"{Paths.DashboardsPath}/{content.Dashboard}",
            $"{Paths.AutomationPath}/{content.Automation}",
            $"{Paths.AutomationPath}/display?homeId={content.Home}"
        })
        {
            Assert.Equal((path, expected), (path, (await client.GetAsync(path)).StatusCode));
        }
    }
}
