using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.Base.Widgets;

[Trait("Collection", "EndTest")]
public class DeleteWidgetV2Test(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task RemovesPositionSoThatThePlaceCanBeUsedAgain()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);
        var otherWidget = await PostSwitchWidget(operation);
        var dashboard = await PostDashboard(device);
        await SetWidgetOnDashboard(dashboard, widget);

        // Act
        var response = await client.DeleteAsync($"{Paths.WidgetsPathV2}/{widget}");
        var getWidget = await client.GetAsync($"{Paths.WidgetsPath}/{widget}");
        await SetWidgetOnDashboard(dashboard, otherWidget);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getWidget.StatusCode);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var configuration = (await context.Dashboards.AsNoTracking().FirstAsync(x => x.Id == dashboard)).Configuration;
        var positionedWidgets = configuration["positionedWidgets"]!.AsArray();
        Assert.Single(positionedWidgets);
        Assert.Equal(otherWidget, positionedWidgets[0]!["widgetId"]!.GetValue<Guid>());
    }

    [Fact]
    public async Task ReturnsNotFoundForMissingWidget()
    {
        // Arrange
        var client = await AuthorizedUser();

        // Act
        var response = await client.DeleteAsync($"{Paths.WidgetsPathV2}/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
