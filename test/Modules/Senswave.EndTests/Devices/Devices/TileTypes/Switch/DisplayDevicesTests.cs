using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Devices.TileTypes.Switch;

[Trait("Collection", "EndTest")]
public class DisplayDevicesTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SwitchTileHasValue(bool value)
    {
        // Arrange
        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsUser(client);

        var home = await PostHomeWithBroker();
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        await PatchDeviceWithSwitchTile(deviceId, operationId);

        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        var operation = await devicesContext.Operations
            .FirstAsync(x => x.Id == operationId);

        devicesContext.OperationValues.Add(new OperationValue
        {
            Operation = operation,
            InternalValue = new() { ["value"] = value },
            ProcessedAtUtc = DateTime.UtcNow,
        });
        await devicesContext.SaveChangesAsync();

        // Act
        var response = await client.GetAsync($"{Paths.DevicesPath}/display?homeId={home}");
        var responseContent = await response.Content.ReadAsStringAsync();
        var devices = JsonNode.Parse(responseContent)!["items"]!.AsArray();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(devices);
        Assert.Equal("Switch", devices[0]!["tile"]!["type"]!.GetValue<string>());
        Assert.Equal(value, devices[0]!["tile"]!["value"]!.GetValue<bool>());
    }
}
