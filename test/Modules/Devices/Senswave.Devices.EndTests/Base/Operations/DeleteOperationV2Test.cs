using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.EndTests.Base.Operations;

[Trait("Collection", "EndTest")]
public class DeleteOperationV2Test(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task DeletesWidgetsAndResetsTileAndPresenceButKeepsDataReference()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);
        var dashboard = await PostDashboard(device);
        await SetWidgetOnDashboard(dashboard, widget);
        await PatchDeviceWithSwitchTile(device, operation);
        await PatchDeviceWithBooleanPresence(device, operation);
        var dataReference = await GetDataReferenceId(operation);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPathV2}/{operation}");
        var getOperation = await client.GetAsync($"{Paths.OperationsPath}/{operation}");
        var getWidget = await client.GetAsync($"{Paths.WidgetsPath}/{widget}");
        var display = await client.GetAsync($"{Paths.DevicesPath}/{device}/display");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getOperation.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getWidget.StatusCode);
        Assert.Equal(HttpStatusCode.OK, display.StatusCode);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var tile = await context.DeviceTiles.AsNoTracking().FirstAsync(x => x.DeviceId == device);
        var presence = await context.DevicePresence.AsNoTracking().FirstAsync(x => x.DeviceId == device);
        var dashboardEntity = await context.Dashboards.AsNoTracking().FirstAsync(x => x.Id == dashboard);
        Assert.Equal(DeviceTileType.Default, tile.Type);
        Assert.Null(tile.SwitchOperationId);
        Assert.Equal(DevicePresenceType.Default, presence.Type);
        Assert.Null(presence.OperationId);
        Assert.Empty(dashboardEntity.Configuration["positionedWidgets"]!.AsArray());
        Assert.True(await context.DataReferences.AnyAsync(x => x.Id == dataReference));
    }

    [Fact]
    public async Task DeletingAdditionalReadingKeepsDisplayTile()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (device, primary, additional) = await PrepareDisplayTileWithReading(client);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPathV2}/{additional}");
        var display = await client.GetAsync($"{Paths.DevicesPath}/{device}/display");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, display.StatusCode);
        var json = JsonNode.Parse(await display.Content.ReadAsStringAsync())!;
        Assert.Equal("Display", json["tile"]!["type"]!.GetValue<string>());
        Assert.Empty(json["tile"]!["configuration"]!["readings"]!.AsArray());

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var tile = await context.DeviceTiles.AsNoTracking().FirstAsync(x => x.DeviceId == device);
        Assert.Equal(primary, tile.DisplayableOperationId);
    }

    [Fact]
    public async Task DeletingPrimaryReadingResetsDisplayTile()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (device, primary, _) = await PrepareDisplayTileWithReading(client);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPathV2}/{primary}");
        var display = await client.GetAsync($"{Paths.DevicesPath}/{device}/display");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, display.StatusCode);
        var json = JsonNode.Parse(await display.Content.ReadAsStringAsync())!;
        Assert.Equal("Default", json["tile"]!["type"]!.GetValue<string>());
    }

    [Fact]
    public async Task ReturnsNotFoundForMissingOperation()
    {
        // Arrange
        var client = await AuthorizedUser();

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPathV2}/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<(Guid Device, Guid Primary, Guid Additional)> PrepareDisplayTileWithReading(HttpClient client)
    {
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var primary = await PostNumberOperation(device);
        var additional = await PostBooleanOperation(device);
        var configuration = new JsonObject
        {
            ["readings"] = new JsonArray(new JsonObject { ["operationId"] = additional, ["unit"] = "" })
        };
        var assign = await client.PatchAsync($"{Paths.DevicesPath}/{device}",
            RequestFactory.CreateAssignOperationToDevice(type: "Display", displayableOperationId: primary.ToString(),
                configuration: configuration).Serialize());
        Assert.Equal(HttpStatusCode.NoContent, assign.StatusCode);

        return (device, primary, additional);
    }

    private async Task<Guid> GetDataReferenceId(Guid operationId)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var operation = await context.Operations.AsNoTracking().FirstAsync(x => x.Id == operationId);
        return operation.DataReferenceId!.Value;
    }
}
