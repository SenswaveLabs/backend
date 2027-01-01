using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Devices;

[Trait("Collection", "EndTest")]
public class DeviceValueHistoryTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const int DefaultHistoryLimit = 100;

    // Above the default limit, so that a query that multiplies the histories always times out.
    private const int LongHistory = 3000;

    [Fact]
    public async Task CanUpdateDeviceWithFullHistory()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var (_, deviceId, operationIds) = await Arrange(operations: 10, DefaultHistoryLimit);

        var request = RequestFactory.CreatePatchDevice(
            type: "Switch",
            operationId: operationIds[2],
            presenceType: "BooleanOperation",
            presenceOperationId: operationIds[3]);

        // Act
        var response = await user.PatchAsync($"{Paths.DevicesPath}/{deviceId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Factory.Server.Services.CreateScope();
        var device = await scope.ServiceProvider.GetRequiredService<DevicesContext>().Devices
            .Include(x => x.Tile)
            .Include(x => x.Presence)
            .AsNoTracking()
            .FirstAsync(x => x.Id == deviceId);

        Assert.Equal(operationIds[2], device.Tile.SwitchOperationId);
        Assert.Equal(operationIds[3], device.Presence.OperationId);
    }

    [Fact]
    public async Task DeletingDeviceDeletesItsLongHistory()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var (_, deviceId, operationIds) = await Arrange(operations: 2, LongHistory);

        // Act
        var response = await user.DeleteAsync($"{Paths.DevicesPath}/{deviceId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        Assert.False(await context.OperationValues.AnyAsync(x => operationIds.Contains(x.OperationId)));
    }

    [Fact]
    public async Task CanDisplayDeviceWithLongHistory()
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var (_, deviceId, _) = await Arrange(operations: 2, LongHistory);

        // Act
        var response = await user.GetAsync($"{Paths.DevicesPath}/{deviceId}/display");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var device = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        Assert.True(device["tile"]!["value"]!.GetValue<bool>());
    }

    [Theory]
    [InlineData(Paths.DevicesPath, "")]
    [InlineData(Paths.DevicesPath, "&page=1&size=10")]
    [InlineData(Paths.DevicesPathV2, "&page=1&size=10")]
    public async Task CanDisplayDevicesWithLongHistory(string path, string paging)
    {
        // Arrange
        var user = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(user);
        var (homeId, _, _) = await Arrange(operations: 2, LongHistory);

        // Act
        var response = await user.GetAsync($"{path}/display?homeId={homeId}{paging}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var devices = JsonNode.Parse(await response.Content.ReadAsStringAsync())!["items"]!.AsArray();
        var device = Assert.Single(devices);
        Assert.True(device!["tile"]!["value"]!.GetValue<bool>());
    }

    private async Task<(Guid HomeId, Guid DeviceId, List<Guid> OperationIds)> Arrange(int operations, int valuesPerOperation)
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);
        var operationIds = new List<Guid>();

        for (var i = 0; i < operations; i++)
            operationIds.Add(await PostBooleanOperation(deviceId));

        await PatchDeviceWithSwitchTile(deviceId, operationIds[0]);
        await PatchDeviceWithBooleanPresence(deviceId, operationIds[1]);
        await FillHistory(deviceId, valuesPerOperation);

        return (homeId, deviceId, operationIds);
    }

    private async Task FillHistory(Guid deviceId, int valuesPerOperation)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var operations = await context.Operations.Where(x => x.DeviceId == deviceId).ToListAsync();

        foreach (var operation in operations)
        {
            context.OperationValues.AddRange(Enumerable.Range(0, valuesPerOperation).Select(i => new OperationValue
            {
                OperationId = operation.Id,
                Value = i % 2 == 0,
                ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-i)
            }));
        }

        await context.SaveChangesAsync();
    }
}
