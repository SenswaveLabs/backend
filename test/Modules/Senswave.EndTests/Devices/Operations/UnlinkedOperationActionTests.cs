using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Operations;

[Trait("Collection", "EndTest")]
public class UnlinkedOperationActionTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task WidgetActionOnUnlinkedOperationConflicts()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);
        await UnlinkOperation(operation);

        var action = RequestFactory.CreateActionRequest(value: "").Serialize();

        // Act
        var response = await client.PostAsync($"{Paths.WidgetsPath}/{widget}/action", action);

        // Assert
        await AssertNotLinked(response, operation);
    }

    [Fact]
    public async Task TileActionOnUnlinkedOperationConflicts()
    {
        // Arrange
        var client = await AuthorizedUser();
        var home = await PostHomeWithBroker();
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        await PatchDeviceWithSwitchTile(device, operation);
        await UnlinkOperation(operation);

        var action = RequestFactory.CreateActionRequest(value: false).Serialize();

        // Act
        var response = await client.PostAsync($"{Paths.DevicesPath}/{device}/tile/action", action);

        // Assert
        await AssertNotLinked(response, operation);
    }

    private async Task AssertNotLinked(HttpResponseMessage response, Guid operationId)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var codes = body["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>());
        Assert.Equal(["OperationNotLinked"], codes);

        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        Assert.False(await context.OperationValues.AnyAsync(x => x.OperationId == operationId));
    }
}
