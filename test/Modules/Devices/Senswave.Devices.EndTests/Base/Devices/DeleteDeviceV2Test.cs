using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.Devices.EndTests.Base.Devices;

[Trait("Collection", "EndTest")]
public class DeleteDeviceV2Test(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task DeletesDeviceWithEverythingItContains()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var otherOperation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);
        var dashboard = await PostDashboard(device);
        await SetWidgetOnDashboard(dashboard, widget);
        await PatchDeviceWithSwitchTile(device, operation);
        await PatchDeviceWithBooleanPresence(device, otherOperation);
        await PrepareHomeSharingForAdmin(home);
        await PrepareDeviceSharing(ManagePrivilege, device);

        // Act
        var response = await client.DeleteAsync($"{Paths.DevicesPathV2}/{device}");
        var getDevice = await client.GetAsync($"{Paths.DevicesPath}/{device}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getDevice.StatusCode);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        Assert.False(await context.Devices.AnyAsync(x => x.Id == device));
        Assert.False(await context.Operations.AnyAsync(x => x.DeviceId == device));
        Assert.False(await context.Widgets.AnyAsync(x => x.Id == widget));
        Assert.False(await context.Dashboards.AnyAsync(x => x.DeviceId == device));
        Assert.False(await context.DeviceTiles.AnyAsync(x => x.DeviceId == device));
        Assert.False(await context.DevicePresence.AnyAsync(x => x.DeviceId == device));
        Assert.False(await context.DeviceSharings.AnyAsync(x => x.DeviceId == device));
        Assert.False(await context.DataReferences.AnyAsync(x => x.DeviceId == device));
    }

    [Fact]
    public async Task ReturnsNotFoundForMissingDevice()
    {
        // Arrange
        var client = await AuthorizedUser();

        // Act
        var response = await client.DeleteAsync($"{Paths.DevicesPathV2}/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
