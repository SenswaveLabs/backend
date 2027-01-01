using Senswave.EndTests.Automations;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Operations;

[Trait("Collection", "EndTest")]
public class DeleteOperationFailedTests(FailingOperationsRemovalEnvironment factory)
    : BaseFeatureTest(factory), IClassFixture<FailingOperationsRemovalEnvironment>
{
    [Fact]
    public async Task OperationKeepsItsContentWhenTheAutomationsCanNotBeChanged()
    {
        // Arrange
        var client = await AuthorizedUser();
        var device = await PostDevice(await PostHomeWithBroker());
        var operation = await PostBooleanOperation(device);
        var widget = await PostButtonWidget(operation);
        var dashboard = await PostDashboard(device);
        await SetWidgetOnDashboard(dashboard, widget);
        await PatchDeviceWithSwitchTile(device, operation);
        await PatchDeviceWithBooleanPresence(device, operation);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPath}/{operation}");

        // Assert
        await AutomationAssertions.AssertError(response, HttpStatusCode.InternalServerError, "RemoveOperationsFromAutomationsFailed");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Paths.OperationsPath}/{operation}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Paths.WidgetsPath}/{widget}")).StatusCode);

        var readDashboard = JsonNode.Parse(await client.GetStringAsync($"{Paths.DashboardsPath}/{dashboard}"))!;
        Assert.Single(readDashboard["configuration"]!["positionedWidgets"]!.AsArray());

        var readDevice = JsonNode.Parse(await client.GetStringAsync($"{Paths.DevicesPath}/{device}"))!;
        Assert.Equal("Switch", readDevice["tile"]!["type"]!.GetValue<string>());
        Assert.Equal("BooleanOperation", readDevice["presence"]!["type"]!.GetValue<string>());
    }
}
