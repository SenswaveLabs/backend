using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Infrastructure;
using Senswave.Integration.Homes.HomeAccessLevel;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class AutomationOperationAccessTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task StrangerCannotUseForeignOperationsInTheirOwnHome()
    {
        // Arrange
        var stranger = await CreateAdmin();
        var strangerHomeId = await PostAdminHome();
        var foreign = await SetUpTestEntities();

        // Act
        var foreignResponse = await stranger.PostAsync(
            Paths.AutomationPath,
            NewAutomation(strangerHomeId, foreign.OperationId1, foreign.OperationId1, foreign.OperationId2).Serialize());
        var missingResponse = await stranger.PostAsync(
            Paths.AutomationPath,
            NewAutomation(strangerHomeId, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()).Serialize());

        // Assert
        await NoAccessAssertions.AssertSameNotFound(missingResponse, foreignResponse);
        Assert.Equal(0, await CountAutomations(strangerHomeId));
    }

    [Theory]
    [InlineData("trigger")]
    [InlineData("condition")]
    [InlineData("result")]
    public async Task ManagerCannotPostAutomationWithOneForeignOperation(string foreignPart)
    {
        // Arrange
        var manager = await CreateAdmin();
        var shared = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(shared.HomeId, ManagePrivilege);
        var foreign = await SetUpTestEntities();

        CreateAutomationRequest WithPart(Guid booleanOperationId, Guid numberOperationId) => NewAutomation(
            shared.HomeId,
            foreignPart == "trigger" ? booleanOperationId : shared.OperationId1,
            foreignPart == "condition" ? booleanOperationId : shared.OperationId1,
            foreignPart == "result" ? numberOperationId : shared.OperationId2);

        // Act
        var foreignResponse = await manager.PostAsync(
            Paths.AutomationPath, WithPart(foreign.OperationId1, foreign.OperationId2).Serialize());
        var missingResponse = await manager.PostAsync(
            Paths.AutomationPath, WithPart(Guid.NewGuid(), Guid.NewGuid()).Serialize());

        // Assert
        await NoAccessAssertions.AssertSameNotFound(missingResponse, foreignResponse);
        Assert.Equal(1, await CountAutomations(shared.HomeId));
    }

    [Fact]
    public async Task ManagerCannotAddForeignOperationsToAnAutomation()
    {
        // Arrange
        var manager = await CreateAdmin();
        var shared = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(shared.HomeId, ManagePrivilege);
        var foreign = await SetUpTestEntities();

        foreach (var (put, operationId) in PutRequests(manager, shared.AutomationId, foreign))
        {
            // Act
            var foreignResponse = await put(operationId);
            var missingResponse = await put(Guid.NewGuid());

            // Assert
            await NoAccessAssertions.AssertSameNotFound(missingResponse, foreignResponse);
        }
    }

    [Fact]
    public async Task OwnerCanAddOperationsOfTheHomeOfTheAutomation()
    {
        // Arrange
        var owner = await CreateUser();
        var home = await SetUpTestEntities();
        var secondDeviceId = await PostDevice(home.HomeId);
        var secondDevice = home with
        {
            OperationId1 = await PostBooleanOperation(secondDeviceId),
            OperationId2 = await PostNumberOperation(secondDeviceId)
        };

        foreach (var (put, operationId) in PutRequests(owner, home.AutomationId, secondDevice))
        {
            // Act
            var response = await put(operationId);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }

    [Fact]
    public async Task OwnerCannotAddOperationsOfTheirOtherHome()
    {
        // Arrange
        var owner = await CreateUser();
        var home = await SetUpTestEntities();
        var otherHome = await SetUpTestEntities();

        foreach (var (put, operationId) in PutRequests(owner, home.AutomationId, otherHome))
        {
            // Act
            var otherHomeResponse = await put(operationId);
            var missingResponse = await put(Guid.NewGuid());

            // Assert
            await NoAccessAssertions.AssertSameNotFound(missingResponse, otherHomeResponse);
        }
    }

    [Fact]
    public async Task OwnerCannotPostAutomationWithOperationsOfTheirOtherHome()
    {
        // Arrange
        var owner = await CreateUser();
        var home = await SetUpTestEntities();
        var otherHome = await SetUpTestEntities();

        // Act
        var response = await owner.PostAsync(
            Paths.AutomationPath,
            NewAutomation(home.HomeId, home.OperationId1, home.OperationId1, otherHome.OperationId2).Serialize());

        // Assert
        await AutomationAssertions.AssertError(response, HttpStatusCode.NotFound, "OperationNotFound");
        Assert.Equal(1, await CountAutomations(home.HomeId));
    }

    [Fact]
    public async Task ManagerWithoutDeviceSharingCanUseOperationsOfTheHome()
    {
        // Arrange
        var manager = await CreateAdmin();
        var shared = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(shared.HomeId, ManagePrivilege);

        // Act
        var response = await manager.PostAsync(
            Paths.AutomationPath,
            NewAutomation(shared.HomeId, shared.OperationId1, shared.OperationId1, shared.OperationId2).Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task AccessToTheHomeIsReadOnceForOperationsOfManyDevices()
    {
        // Arrange
        var manager = await CreateAdmin();
        var shared = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(shared.HomeId, ManagePrivilege);
        var triggerId = await PostBooleanOperation(await PostDevice(shared.HomeId));
        var conditionId = await PostBooleanOperation(await PostDevice(shared.HomeId));
        var readBefore = CountHomeAccessRequests(shared.HomeId);

        // Act
        var response = await manager.PostAsync(
            Paths.AutomationPath,
            NewAutomation(shared.HomeId, triggerId, conditionId, shared.OperationId2).Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(readBefore + 1, CountHomeAccessRequests(shared.HomeId));
    }

    [Fact]
    public async Task OneDeviceWithoutTheRightToActRejectsTheWholeAutomation()
    {
        // Arrange
        var manager = await CreateAdmin();
        var shared = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(shared.HomeId, ManagePrivilege);
        var displayedDeviceId = await PostDevice(shared.HomeId);
        var displayedOperationId = await PostBooleanOperation(displayedDeviceId);
        await PrepareDeviceSharing(DisplayPrivilege, displayedDeviceId);

        // Act
        var response = await manager.PostAsync(
            Paths.AutomationPath,
            NewAutomation(shared.HomeId, shared.OperationId1, displayedOperationId, shared.OperationId2).Serialize());

        // Assert
        await AutomationAssertions.AssertError(response, HttpStatusCode.Forbidden, "AccessDenied");
        Assert.Equal(1, await CountAutomations(shared.HomeId));
    }

    [Fact]
    public async Task ManagerWhoCanOnlyDisplayTheDeviceCannotAddItsOperations()
    {
        // Arrange
        var manager = await CreateAdmin();
        var shared = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(shared.HomeId, ManagePrivilege);
        await PrepareDeviceSharing(DisplayPrivilege, shared.DeviceId);

        // Act
        var trigger = await manager.PutAsync(
            $"{Paths.AutomationTriggersPath}/{shared.AutomationId}", CreateTrigger(shared.OperationId2).Serialize());
        var condition = await manager.PutAsync(
            $"{Paths.AutomationConditionsPath}/{shared.AutomationId}", CreateCondition(shared.OperationId1).Serialize());
        var result = await manager.PutAsync(
            $"{Paths.AutomationResultsPath}/{shared.AutomationId}", CreateResult(shared.OperationId2, JsonValue.Create(1)).Serialize());

        // Assert
        await AutomationAssertions.AssertError(trigger, HttpStatusCode.Forbidden, "AccessDenied");
        await AutomationAssertions.AssertError(condition, HttpStatusCode.Forbidden, "AccessDenied");
        await AutomationAssertions.AssertError(result, HttpStatusCode.Forbidden, "AccessDenied");
    }

    private static (Func<Guid, Task<HttpResponseMessage>> Put, Guid OperationId)[] PutRequests(
        HttpClient client,
        Guid automationId,
        BaseUserEntities operations) =>
    [
        (id => client.PutAsync($"{Paths.AutomationTriggersPath}/{automationId}", CreateTrigger(id).Serialize()),
            operations.OperationId1),
        (id => client.PutAsync($"{Paths.AutomationConditionsPath}/{automationId}", CreateCondition(id).Serialize()),
            operations.OperationId1),
        (id => client.PutAsync($"{Paths.AutomationResultsPath}/{automationId}", CreateResult(id, JsonValue.Create(1)).Serialize()),
            operations.OperationId2)
    ];

    private int CountHomeAccessRequests(Guid homeId) => Factory.Services.GetRequiredService<ITestHarness>()
        .Consumed.Select<HomeAccessLevelRequest>()
        .Count(x => x.Context.Message.HomeId == homeId);

    private async Task<int> CountAutomations(Guid homeId)
    {
        using var scope = Factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AutomationsContext>().Automations
            .CountAsync(automation => automation.HomesReference.HomeId == homeId);
    }

    private static CreateAutomationRequest NewAutomation(
        Guid homeId,
        Guid triggerOperationId,
        Guid conditionOperationId,
        Guid resultOperationId) => new()
        {
            HomeId = homeId,
            Name = Guid.NewGuid().ToString()[1..30],
            Icon = "gear",
            Triggers = [CreateTrigger(triggerOperationId)],
            Conditions = [CreateCondition(conditionOperationId)],
            Results = [CreateResult(resultOperationId, JsonValue.Create(1))]
        };
}
