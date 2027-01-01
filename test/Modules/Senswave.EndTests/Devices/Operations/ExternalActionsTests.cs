using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Services;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Operations;

[Trait("Collection", "EndTest")]
public class ExternalActionsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task NumberOfQueriesDoesNotGrowWithTheNumberOfActions()
    {
        // Arrange
        var home = await PostHomeWithBroker();
        var operationIds = new List<Guid>();

        for (var i = 0; i < 3; i++)
        {
            var deviceId = await PostDevice(home);
            var presenceId = await PostBooleanOperation(deviceId);
            await PatchDeviceWithBooleanPresence(deviceId, presenceId);
            await SetPresenceOperationValue(presenceId, false);
            operationIds.Add(await PostBooleanOperation(deviceId));
        }

        // Act
        var queriesForOne = await CountQueries(operationIds.Take(1));
        var queriesForAll = await CountQueries(operationIds);

        // Assert
        Assert.NotEqual(0, queriesForOne);
        Assert.Equal(queriesForOne, queriesForAll);
    }

    private async Task<int> CountQueries(IEnumerable<Guid> operationIds)
    {
        using var scope = Factory.Services.CreateScope();
        var actionService = scope.ServiceProvider.GetRequiredService<IActionService>();
        using var counter = new SqlCommandCounter();

        await actionService.ExternalActions(
            [.. operationIds.Select(id => new ExternalActionModel { OperationId = id, Value = JsonValue.Create(true) })],
            CancellationToken.None);

        return counter.Count;
    }
}
