using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Infrastructure;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Homes.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Net;

namespace Senswave.Homes.EndTests.Base.Homes;

[Trait("Collection", "EndTest")]
public class DeleteHomeWithContentTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task DeletesDevicesAndAutomationsOfTheHome()
    {
        // Arrange
        var client = await AuthorizedUser();
        var deleted = await SetUpTestEntities();
        var widget = await PostButtonWidget(deleted.OperationId1);
        var dashboard = await PostDashboard(deleted.DeviceId);
        await SetWidgetOnDashboard(dashboard, widget);
        var subscription = await GetSubscriptionId(deleted.OperationId1);

        var kept = await SetUpTestEntities();

        // Act
        var response = await client.DeleteAsync($"{Paths.HomesPath}/{deleted.HomeId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Factory.Services.CreateScope();

        var homes = scope.ServiceProvider.GetRequiredService<HomesContext>();
        Assert.False(await homes.Homes.AnyAsync(x => x.Id == deleted.HomeId));
        Assert.True(await homes.Homes.AnyAsync(x => x.Id == kept.HomeId));

        var devices = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        Assert.False(await devices.Devices.AnyAsync(x => x.Id == deleted.DeviceId));
        Assert.False(await devices.Operations.AnyAsync(x => x.DeviceId == deleted.DeviceId));
        Assert.False(await devices.Widgets.AnyAsync(x => x.Id == widget));
        Assert.False(await devices.Dashboards.AnyAsync(x => x.DeviceId == deleted.DeviceId));
        Assert.False(await devices.DataReferences.AnyAsync(x => x.DeviceId == deleted.DeviceId));
        Assert.False(await devices.HomeReferences.AnyAsync(x => x.HomeId == deleted.HomeId));
        Assert.True(await devices.Devices.AnyAsync(x => x.Id == kept.DeviceId));
        Assert.Equal(2, await devices.Operations.CountAsync(x => x.DeviceId == kept.DeviceId));

        var automations = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        Assert.False(await automations.Automations.AnyAsync(x => x.Id == deleted.AutomationId));
        Assert.False(await automations.AutomationConditions.AnyAsync(x => x.Automation.Id == deleted.AutomationId));
        Assert.False(await automations.AutomationResults.AnyAsync(x => x.Automation.Id == deleted.AutomationId));
        Assert.False(await automations.HomeReferences.AnyAsync(x => x.HomeId == deleted.HomeId));
        Assert.True(await automations.Automations.AnyAsync(x => x.Id == kept.AutomationId));

        var dataSources = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();
        Assert.True(await dataSources.Subscribtions.AnyAsync(x => x.Id == subscription));
    }

    private async Task<Guid> GetSubscriptionId(Guid operationId)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        return await context.Operations
            .Where(x => x.Id == operationId)
            .Select(x => x.DataReference!.DataSourceDataReferenceId)
            .SingleAsync();
    }
}
