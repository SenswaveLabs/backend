using Microsoft.Extensions.DependencyInjection;
using Moq;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.EndTests.Automations;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Homes.Homes;

// The hosts share one database: a failing host gets the first delete, and the host of the class gets the second.
[Trait("Collection", "EndTest")]
public class DeleteHomeFailedTests(
    BaseTestEnvironment factory,
    FailingHomeAutomationsEnvironment failingAutomations,
    FailingHomeDevicesEnvironment failingDevices)
    : BaseFeatureTest(factory), IClassFixture<FailingHomeAutomationsEnvironment>, IClassFixture<FailingHomeDevicesEnvironment>
{
    [Fact]
    public async Task NothingChangesWhenTheAutomationsStepFailsAndTheSameDeleteFinishesLater()
    {
        // Arrange
        var client = await AuthorizedUser();
        var failingClient = failingAutomations.CreateClient();
        await AuthorizeClientAsUser(failingClient);
        var home = await PostHomeWithBroker();
        var room = await PostRoom(home);
        var device = await PostDevice(home, room);
        var operation = await PostBooleanOperation(device);
        var automation = await PostAutomation(home, [CreateCondition(operation)], [CreateResult(operation)]);
        var automationBefore = await AutomationAssertions.GetAutomation(client, automation);
        string[] paths =
        [
            $"{Paths.HomesPath}/{home}",
            Paths.RoomPath(home, room),
            $"{Paths.DevicesPath}/{device}",
            $"{Paths.OperationsPath}/{operation}",
            $"{Paths.AutomationPath}/{automation}"
        ];

        // Act
        var failed = await failingClient.DeleteAsync($"{Paths.HomesPath}/{home}");

        // Assert
        await AutomationAssertions.AssertError(failed, HttpStatusCode.InternalServerError, FailingHomeAutomationsEnvironment.ErrorCode);
        await AssertStatus(client, HttpStatusCode.OK, paths);
        Assert.True(JsonNode.DeepEquals(automationBefore, await AutomationAssertions.GetAutomation(client, automation)));

        // Act
        var repeated = await client.DeleteAsync($"{Paths.HomesPath}/{home}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, repeated.StatusCode);
        await AssertStatus(client, HttpStatusCode.NotFound, paths);
    }

    [Fact]
    public async Task HomeAndTheRestOfItStayWhenTheDevicesStepFailsAndTheSameDeleteFinishesLater()
    {
        // Arrange
        var client = await AuthorizedUser();
        var failingClient = failingDevices.CreateClient();
        await AuthorizeClientAsUser(failingClient);
        var home = await PostHomeWithBroker();
        var room = await PostRoom(home);
        Guid[] devices = [await PostDevice(home, room), await PostDevice(home, room)];
        var operation = await PostBooleanOperation(devices[0]);
        var automation = await PostAutomation(home, [CreateCondition(operation)], [CreateResult(operation)]);
        string[] homePaths = [$"{Paths.HomesPath}/{home}", Paths.RoomPath(home, room)];

        using var scope = Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IDeviceCommandRepository>();
        var deletedDevice = Guid.Empty;
        failingDevices.Repository
            .Setup(x => x.DeleteDevice(It.IsIn(devices), It.IsAny<CancellationToken>()))
            .Returns((Guid id, CancellationToken cancellationToken) =>
            {
                if (deletedDevice != Guid.Empty)
                    return Task.FromResult(Result.Failure(Error.ServerError(FailingHomeDevicesEnvironment.ErrorCode, "Device can not be deleted.")));

                deletedDevice = id;
                return repository.DeleteDevice(id, cancellationToken);
            });

        // Act
        var failed = await failingClient.DeleteAsync($"{Paths.HomesPath}/{home}");

        // Assert
        await AutomationAssertions.AssertError(failed, HttpStatusCode.InternalServerError, FailingHomeDevicesEnvironment.ErrorCode);
        var keptDevice = Assert.Single(devices, x => x != deletedDevice);
        await AssertStatus(client, HttpStatusCode.OK, [.. homePaths, $"{Paths.DevicesPath}/{keptDevice}"]);
        await AssertStatus(client, HttpStatusCode.NotFound,
            [$"{Paths.DevicesPath}/{deletedDevice}", $"{Paths.AutomationPath}/{automation}"]);

        // Act
        var repeated = await client.DeleteAsync($"{Paths.HomesPath}/{home}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, repeated.StatusCode);
        await AssertStatus(client, HttpStatusCode.NotFound, [.. homePaths, $"{Paths.DevicesPath}/{keptDevice}"]);
    }

    private static async Task AssertStatus(HttpClient client, HttpStatusCode expected, string[] paths)
    {
        foreach (var path in paths)
            Assert.Equal((path, expected), (path, (await client.GetAsync(path)).StatusCode));
    }
}
